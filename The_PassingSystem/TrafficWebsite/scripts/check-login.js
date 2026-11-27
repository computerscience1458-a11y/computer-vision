/**
 * أداة تشخيص تسجيل الدخول — تفحص حساباً في AspNetUsers
 *
 * الاستخدام:
 *   node scripts/check-login.js <username> <password>
 *
 * لا تعدّل قاعدة البيانات إطلاقاً — قراءة فقط.
 */

require('dotenv').config();
const { getPool } = require('../config/db');
const { verifyIdentityPassword, detectVersion } = require('../config/passwordHasher');

async function main() {
    const username = process.argv[2];
    const password = process.argv[3];

    if (!username || password === undefined) {
        console.log('الاستخدام: node scripts/check-login.js <username> <password>');
        process.exit(1);
    }

    const pool = await getPool();
    const result = await pool.request()
        .input('username', username)
        .query('SELECT Id, UserName, Email, PasswordHash FROM AspNetUsers WHERE UserName = @username');

    const user = result.recordset[0];

    if (!user) {
        console.log(`النتيجة: المستخدم "${username}" غير موجود في AspNetUsers`);
        process.exit(0);
    }

    const version = detectVersion(user.PasswordHash);
    const ok = verifyIdentityPassword(password, user.PasswordHash);

    console.log('--- نتيجة الفحص ---');
    console.log('اسم المستخدم :', user.UserName);
    console.log('البريد       :', user.Email || '—');
    console.log('صيغة الـHash :', version);
    console.log('كلمة المرور صحيحة؟', ok ? 'نعم ✅' : 'لا ❌');

    if (ok) {
        const roles = await pool.request()
            .input('userId', user.Id)
            .query(`SELECT r.Name FROM AspNetUserRoles ur
                    JOIN AspNetRoles r ON ur.RoleId = r.Id
                    WHERE ur.UserId = @userId`);
        console.log('الأدوار      :', roles.recordset.map(r => r.Name).join('، ') || 'لا يوجد');
    }

    process.exit(0);
}

main().catch(e => {
    console.error('خطأ:', e.message);
    process.exit(1);
});