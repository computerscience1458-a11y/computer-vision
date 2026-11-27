require('dotenv').config();

const path = require('path');
const express = require('express');
const session = require('express-session');

/**
 * بناء تطبيق Express (بدون الاستماع).
 * يُفصل عن نقطة الدخول لتسهيل الاختبار.
 */
function createApp(options = {}) {
    const app = express();
    const env = options.env || process.env.NODE_ENV;
    const isProd = env === 'production';

    // في الإنتاج يجب توفير مفتاح جلسة قوي — وإلا نفشل بوضوح
    let sessionSecret = options.sessionSecret || process.env.SESSION_SECRET;
    if (!sessionSecret || sessionSecret.length < 32) {
        if (isProd) {
            throw new Error('SESSION_SECRET مطلوب ويجب أن يكون 32 حرفاً على الأقل في الإنتاج');
        }
        sessionSecret = sessionSecret || 'dev_only_insecure_secret_do_not_use_in_production_2026';
    }

    app.set('view engine', 'ejs');
    app.set('views', path.join(__dirname, 'views'));

    app.use(express.json());
    app.use(express.urlencoded({ extended: true }));

    // ترويسات الأمان
    app.use((req, res, next) => {
        res.set('X-Content-Type-Options', 'nosniff');
        res.set('X-Frame-Options', 'DENY');
        res.set('Referrer-Policy', 'same-origin');
        res.set('X-XSS-Protection', '1; mode=block');
        res.set('Permissions-Policy', 'geolocation=(), microphone=(), camera=()');
        if (isProd) {
            res.set('Strict-Transport-Security', 'max-age=31536000; includeSubDomains');
            res.set('Content-Security-Policy',
                "default-src 'self'; img-src 'self' data:; style-src 'self' 'unsafe-inline'; " +
                "script-src 'self'; font-src 'self'; frame-ancestors 'none'; base-uri 'self'");
        }
        next();
    });

    app.use(express.static(path.join(__dirname, 'public'), { maxAge: isProd ? '1d' : 0 }));

    // إخفاء كشف Express
    app.disable('x-powered-by');

    app.use(session({
        name: 'traffic.sid',
        secret: sessionSecret,
        resave: false,
        saveUninitialized: false,
        store: options.sessionStore || new session.MemoryStore(),
        cookie: {
            httpOnly: true,
            secure: isProd,
            sameSite: 'lax',
            maxAge: parseInt(process.env.SESSION_MAX_AGE_MINUTES || '30', 10) * 60 * 1000
        }
    }));

    app.use((req, res, next) => {
        res.locals.user = (req.session && req.session.user) ? req.session.user : null;
        res.locals.currentPath = req.path;
        res.locals.year = new Date().getFullYear();
        next();
    });

    app.use('/', require('./routes/home'));
    app.use('/', require('./routes/auth'));
    app.use('/dashboard', require('./routes/dashboard'));
    app.use('/vehicles', require('./routes/vehicles'));
    app.use('/violations', require('./routes/violations'));
    app.use('/accidents', require('./routes/accidents'));
    app.use('/complaints', require('./routes/complaints'));
    app.use('/drivers', require('./routes/drivers'));

    app.use((req, res) => {
        res.status(404).render('errors/404', { title: 'غير موجود', message: 'الصفحة غير موجودة' });
    });

    app.use((err, req, res, next) => {
        console.error('[SERVER] Unhandled error:', err.message);
        res.status(500).render('errors/500', { title: 'خطأ', message: 'حدث خطأ داخلي' });
    });

    return app;
}

module.exports = { createApp };

if (require.main === module) {
    const PORT = parseInt(process.env.PORT || '3000', 10);
    const app = createApp();
    const { getPool } = require('./config/db');

    getPool()
        .then(() => {
            app.listen(PORT, () => {
                console.log(`[SERVER] Traffic Website running on http://localhost:${PORT}`);
            });
        })
        .catch(() => {
            console.error('[SERVER] Starting without DB connection. Check .env settings.');
            app.listen(PORT, () => {
                console.log(`[SERVER] Traffic Website (no DB) on http://localhost:${PORT}`);
            });
        });
}