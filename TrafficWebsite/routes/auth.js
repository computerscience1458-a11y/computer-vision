const express = require('express');
const router = express.Router();
const { query } = require('../config/db');
const { verifyIdentityPassword } = require('../config/passwordHasher');
const { loginRateLimit, clearLoginAttempts } = require('../middleware/auth');

router.get('/login', (req, res) => {
    if (req.session && req.session.user) {
        return res.redirect('/dashboard');
    }
    const returnTo = req.session.returnTo || '';
    res.render('auth/login', {
        title: 'تسجيل الدخول',
        error: null,
        returnTo,
        oldUsername: ''
    });
});

router.post('/login', loginRateLimit, async (req, res) => {
    const { username, password, returnTo } = req.body;
    const user = (username || '').trim();

    if (!user || !password) {
        return res.status(400).render('auth/login', {
            title: 'تسجيل الدخول',
            error: 'يرجى إدخال اسم المستخدم وكلمة المرور',
            returnTo: returnTo || '',
            oldUsername: user
        });
    }

    try {
        const result = await query(
            `SELECT u.Id, u.UserName, u.Email, u.PasswordHash, u.PhoneNumber,
                    u.TwoFactorEnabled, u.LockoutEnabled, u.AccessFailedCount,
                    u.LockoutEndDateUtc, u.IsActive
             FROM AspNetUsers u
             WHERE u.UserName = @username`,
            { username: user }
        );

        const record = result.recordset[0];

        if (!record) {
            return res.status(401).render('auth/login', {
                title: 'تسجيل الدخول',
                error: 'اسم المستخدم أو كلمة المرور غير صحيحة',
                returnTo: returnTo || '',
                oldUsername: user
            });
        }

        // الحساب المعطّل لا يُقبل منه الدخول
        if (record.IsActive === false) {
            return res.status(403).render('auth/login', {
                title: 'تسجيل الدخول',
                error: 'هذا الحساب معطّل. راجع إدارة المرور',
                returnTo: returnTo || '',
                oldUsername: user
            });
        }

        // التحقق من القفل (LockoutEndDateUtc تخزَّن بتوقيت UTC)
        if (record.LockoutEnabled && record.LockoutEndDateUtc) {
            const lockEnd = new Date(record.LockoutEndDateUtc);
            if (!isNaN(lockEnd.getTime()) && lockEnd > new Date()) {
                return res.status(423).render('auth/login', {
                    title: 'تسجيل الدخول',
                    error: 'تم قفل الحساب مؤقتاً. حاول لاحقاً',
                    returnTo: returnTo || '',
                    oldUsername: user
                });
            }
        }

        const valid = verifyIdentityPassword(password, record.PasswordHash);

        if (!valid) {
            return res.status(401).render('auth/login', {
                title: 'تسجيل الدخول',
                error: 'اسم المستخدم أو كلمة المرور غير صحيحة',
                returnTo: returnTo || '',
                oldUsername: user
            });
        }

        // جلب أدوار المستخدم
        const rolesResult = await query(
            `SELECT r.Name FROM AspNetUserRoles ur
             JOIN AspNetRoles r ON ur.RoleId = r.Id
             WHERE ur.UserId = @userId`,
            { userId: record.Id }
        );
        const roles = rolesResult.recordset.map(r => r.Name);

        // تجديد معرّف الجلسة لمنع Session Fixation، مع الحفاظ على بيانات المستخدم
        const userIdToStore = record.Id;
        const rolesToStore = roles;
        const emailToStore = record.Email;

        req.session.regenerate(err => {
            if (err) {
                console.error('[AUTH] Session regenerate failed:', err.message);
            }

            req.session.user = {
                id: userIdToStore,
                username: user,
                email: emailToStore,
                roles: rolesToStore
            };

            clearLoginAttempts(user, req.ip);

            // وجهة آمنة فقط: مسار داخلي يبدأ بـ "/" وليس "//" أو "/\"
            const safeReturn = (returnTo && returnTo.startsWith('/') &&
                                !returnTo.startsWith('//') && !returnTo.startsWith('/\\'))
                ? returnTo
                : '/dashboard';

            return res.redirect(safeReturn);
        });

    } catch (err) {
        console.error('[AUTH] Login error:', err.message);
        return res.status(500).render('auth/login', {
            title: 'تسجيل الدخول',
            error: 'حدث خطأ في النظام. حاول لاحقاً',
            returnTo: returnTo || '',
            oldUsername: user
        });
    }
});

router.post('/logout', (req, res) => {
    req.session.destroy(() => {
        res.clearCookie('traffic.sid');
        res.redirect('/login');
    });
});

router.get('/logout', (req, res) => {
    req.session.destroy(() => {
        res.clearCookie('traffic.sid');
        res.redirect('/login');
    });
});

module.exports = router;