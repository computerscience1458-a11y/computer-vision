/**
 * أداة اختيارية لتعيين كلمة مرور لحساب موجود في AspNetUsers.
 *
 * تحذير: هذه الأداة تعدّل قاعدة البيانات (عمود PasswordHash فقط).
 *          لا تُشغّلها إلا بموافقتك الصريحة وعلى حسابك أنت.
 *
 * الاستخدام:
 *   node scripts/set-password.js <username> <newPassword>
 *
 * تُنتج Hash بنفس صيغة ASP.NET Identity V3 (PBKDF2-HMACSHA512، 100000 تكرار).
 */

require('dotenv').config();
const crypto = require('crypto');
const { getPool } = require('../config/db');

const PRF_HMAC_SHA512 = 2;

function hashPasswordV3(password) {
    const salt = crypto.randomBytes(16);
    const subkey = crypto.pbkdf2Sync(password, salt, 100000, 32, 'sha512');

    const out = Buffer.alloc(13 + salt.length + subkey.length);
    out[0] = 0x01;
    out.writeUInt32BE(PRF_HMAC_SHA512, 1);
    out.writeUInt32BE(100000, 5);
    out.writeUInt32BE(salt.length, 9);
    salt.copy(out, 13);
    subkey.copy(out, 13 + salt.length);

    return out.toString('base64');
}

async function main() {
    const username = process.argv[2];
    const newPassword = process.argv[3];

    if (!username || !newPassword || newPassword.length < 6) {
        console.log('الاستخدام: node scripts/set-password.js <username> <newPassword>');
        console.log('كلمة المرور يجب أن تكون 6 أحرف على الأقل.');
        process.exit(1);
    }

    const pool = await getPool();
    const check = await pool.request()
        .input('username', username)
        .query('SELECT Id, UserName FROM AspNetUsers WHERE UserName = @username');

    const user = check.recordset[0];
    if (!user) {
        console.log(`المستخدم "${username}" غير موجود.`);
        process.exit(1);
    }

    const hash = hashPasswordV3(newPassword);

    await pool.request()
        .input('id', user.Id)
        .input('hash', hash)
        .query('UPDATE AspNetUsers SET PasswordHash = @hash WHERE Id = @id');

    console.log('تم تعيين كلمة المرور بنجاح للحساب:', user.UserName);
    console.log('يمكنك الآن تسجيل الدخول إلى الموقع.');
    process.exit(0);
}

main().catch(e => {
    console.error('خطأ:', e.message);
    process.exit(1);
});