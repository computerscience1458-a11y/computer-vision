function requireAuth(req, res, next) {
    if (req.session && req.session.user) {
        return next();
    }
    if (req.accepts('html')) {
        req.session.returnTo = req.originalUrl;
        return res.redirect('/login');
    }
    return res.status(401).json({ error: 'غير مصرح' });
}

function requireRole(...roles) {
    return function (req, res, next) {
        if (!req.session || !req.session.user) {
            return res.status(401).json({ error: 'غير مصرح' });
        }
        const userRoles = req.session.user.roles || [];
        const allowed = roles.some(r => userRoles.includes(r));
        if (allowed) {
            return next();
        }
        return res.status(403).render('errors/403', {
            title: 'غير مصرح',
            user: req.session.user,
            message: 'ليس لديك صلاحية للوصول إلى هذه الصفحة'
        });
    };
}

function isAdmin(req) {
    return req.session && req.session.user &&
        (req.session.user.roles || []).includes('admin');
}

/**
 * حدّ محاولات الدخول — يحدّ من هجمات التخمين (Brute Force)
 * يُخزَّن العدّاد في ذاكرة العملية (يُعاد ضبطه عند إعادة التشغيل).
 */
const attempts = new Map();
const MAX_ATTEMPTS = 8;
const WINDOW_MS = 10 * 60 * 1000;

function loginRateLimit(req, res, next) {
    const key = (req.body && req.body.username ? String(req.body.username).trim().toLowerCase() : '') +
                '|' + req.ip;

    const now = Date.now();
    const entry = attempts.get(key);

    if (entry && now - entry.first < WINDOW_MS) {
        if (entry.count >= MAX_ATTEMPTS) {
            const waitMin = Math.ceil((WINDOW_MS - (now - entry.first)) / 60000);
            return res.status(429).render('auth/login', {
                title: 'تسجيل الدخول',
                error: `تم تجاوز عدد المحاولات المسموح. حاول بعد ${waitMin} دقيقة`,
                returnTo: '',
                oldUsername: ''
            });
        }
        entry.count++;
    } else {
        attempts.set(key, { count: 1, first: now });
    }

    // تنظيف الذاكرة دورياً
    if (attempts.size > 5000) {
        for (const [k, v] of attempts) {
            if (now - v.first > WINDOW_MS * 2) attempts.delete(k);
        }
    }

    next();
}

function clearLoginAttempts(username, ip) {
    if (username) attempts.delete(String(username).trim().toLowerCase() + '|' + ip);
}

module.exports = { requireAuth, requireRole, isAdmin, loginRateLimit, clearLoginAttempts };