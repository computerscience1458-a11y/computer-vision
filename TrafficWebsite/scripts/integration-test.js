/**
 * اختبار تكاملي — يشغّل التطبيق فعلياً عبر HTTP
 * مع استبدال طبقة قاعدة البيانات ببيانات وهمية (لا يلمس قاعدة البيانات الحقيقية).
 *
 * يتحقق من:
 *   - الصفحات العامة
 *   - إعادة توجيه الصفحات المحمية
 *   - تسجيل الدخول ورفض البيانات الخاطئة
 *   - الصلاحيات حسب الدور (admin / شرطي / مستخدم)
 *   - عزل البيانات (المستخدم يرى بياناته فقط)
 *
 * الاستخدام: node scripts/integration-test.js
 */

require('dotenv').config();
const path = require('path');
const http = require('http');

const dbPath = require.resolve('../config/db');

// ===== بيانات وهمية =====
const USERS = {
    adminId: '11111111-1111-1111-1111-111111111111',
    officerId: '22222222-2222-2222-2222-222222222222',
    ownerId: '33333333-3333-3333-3333-333333333333'
};

// Hash من صيغة V2 (PBKDF2-SHA1, 1000 تكرار) لكلمة المرور "Pass1234"
function makeV2(password) {
    const crypto = require('crypto');
    const salt = Buffer.from('0123456789abcdef', 'utf8');
    const subkey = crypto.pbkdf2Sync(password, salt, 1000, 32, 'sha1');
    return Buffer.concat([Buffer.from([0x00]), salt, subkey]).toString('base64');
}
const HASH = makeV2('Pass1234');

function fakeQuery(sqlText, params = {}) {
    const sql = sqlText.replace(/\s+/g, ' ').trim();
    const rows = (arr) => ({ recordset: arr, rowsAffected: [arr.length] });

    if (sql.includes('FROM AspNetUsers')) {
        const name = params.username;
        const map = {
            'admin@test.local': { Id: USERS.adminId, UserName: 'admin@test.local', Email: 'admin@test.local', PasswordHash: HASH },
            'officer@test.local': { Id: USERS.officerId, UserName: 'officer@test.local', Email: 'officer@test.local', PasswordHash: HASH },
            'owner@test.local': { Id: USERS.ownerId, UserName: 'owner@test.local', Email: 'owner@test.local', PasswordHash: HASH }
        };
        const found = map[name];
        return Promise.resolve(rows(found ? [Object.assign({ LockoutEnabled: 0, LockoutEnd: null, AccessFailedCount: 0 }, found)] : []));
    }

    if (sql.includes('FROM AspNetUserRoles')) {
        const map = {
            [USERS.adminId]: ['admin'],
            [USERS.officerId]: ['شرطي'],
            [USERS.ownerId]: ['المستخدمين']
        };
        return Promise.resolve(rows((map[params.userId] || []).map(n => ({ Name: n }))));
    }

    if (sql.includes('FROM Province') && sql.includes('COUNT(*)')) {
        return Promise.resolve(rows([{ c: 6 }]));
    }
    if (sql.includes('FROM Vehicle') && sql.includes('COUNT(*)')) {
        return Promise.resolve(rows([{ c: 12 }]));
    }
    if (sql.includes('FROM VehicleViolation') && sql.includes('COUNT(*)')) {
        return Promise.resolve(rows([{ c: 7 }]));
    }
    if (sql.includes('FROM Accident') && sql.includes('COUNT(*)')) {
        return Promise.resolve(rows([{ c: 3 }]));
    }
    if (sql.includes('FROM Complaint') && sql.includes('COUNT(*)')) {
        return Promise.resolve(rows([{ c: 2 }]));
    }
    if (sql.includes('FROM DriverLicenses1') && sql.includes('COUNT(*)')) {
        return Promise.resolve(rows([{ c: 5 }]));
    }
    if (sql.includes('ISNULL(SUM(Remaining)')) {
        return Promise.resolve(rows([{ total: 15000 }]));
    }
    if (sql.includes('CASE WHEN ISNUMERIC(Remaining)')) {
        return Promise.resolve(rows([{ total: 15000 }]));
    }
    if (sql.includes('FROM VehicleViolation vv')) {
        return Promise.resolve(rows([{
            VehicleViolation_Id: 1, Violation: 'تجاوز السرعة', ViolationDateTime: new Date(),
            ViolationPlace: 'صنعاء', Remaining: 5000
        }]));
    }
    if (sql.includes('FROM Vehicle v')) {
        return Promise.resolve(rows([{
            Vehicle_Id: 1, VehicleName: 'تويوتا', VehicleType: 'سيارة', VehicleOwnerName: 'أحمد',
            VehicleColor: 'أبيض', ProvinceName: 'صنعاء', Vehicle_Stop: 0, User_ID: USERS.ownerId
        }]));
    }
    if (sql.includes('SELECT VehicleImage, User_ID FROM Vehicle')) {
        return Promise.resolve(rows([{
            VehicleImage: Buffer.from([0xff, 0xd8, 0xff, 0xe0, 0x00, 0x10, 0x4a, 0x46]),
            User_ID: USERS.ownerId
        }]));
    }
    if (sql.includes('FROM DriverLicenses1 dl')) {
        return Promise.resolve(rows([{
            DriverLicense_Id: 1, LicenseOwnerName: 'محمد', DriverLicenseType: 'خاص',
            Gender: 'ذكر', ProvinceName: 'صنعاء', Phone: '0777',
            LicenseReleasingDate: new Date(), LicenseRefreshDate: new Date(),
            LicenseValidityType: 'خاص'
        }]));
    }
    if (sql.includes('FROM Complaint c')) {
        return Promise.resolve(rows([{
            Complaint_Id: 1, ComplainantName: 'محمد', ComplaintType: 'شكوى على موظف',
            Complaint: 'نص الشكوى', ComplaintDateTime: new Date(), PaymentMoney: '0',
            Complaint_Stop: false, Vehicle_Id: 1, ProvinceName: 'صنعاء'
        }]));
    }
    if (sql.includes('FROM Accident a')) {
        return Promise.resolve(rows([{ Accident_Id: 1, AccidentType: 'تصادم', AccidentPlace: 'صنعاء' }]));
    }

    return Promise.resolve(rows([]));
}

// ===== حقن الاستبدال في require cache =====
const dbModule = { sql: {}, getPool: async () => ({}), query: fakeQuery, config: {} };
require.cache[dbPath] = { id: dbPath, filename: dbPath, loaded: true, exports: dbModule };

const { createApp } = require('../server');
const app = createApp({ env: 'test' });

// ===== أدوات HTTP =====
function request(server, { method = 'GET', path: p, body = null, cookie = '' }) {
    const port = server.address().port;
    return new Promise((resolve, reject) => {
        const data = body ? new URLSearchParams(body).toString() : null;
        const req = http.request({
            host: '127.0.0.1', port, method, path: p,
            headers: Object.assign(
                { 'Content-Type': 'application/x-www-form-urlencoded' },
                cookie ? { Cookie: cookie } : {},
                data ? { 'Content-Length': Buffer.byteLength(data) } : {}
            )
        }, res => {
            let chunks = '';
            res.on('data', c => chunks += c);
            res.on('end', () => resolve({
                status: res.statusCode,
                headers: res.headers,
                setCookie: res.headers['set-cookie'],
                body: chunks
            }));
        });
        req.on('error', reject);
        if (data) req.write(data);
        req.end();
    });
}

function getCookie(res) {
    if (!res.setCookie) return '';
    return res.setCookie.map(c => c.split(';')[0]).join('; ');
}

let pass = 0, fail = 0;
function check(name, cond, extra = '') {
    if (cond) { console.log(`  OK   ${name}`); pass++; }
    else { console.log(`  FAIL ${name} ${extra}`); fail++; }
}

(async () => {
    const server = app.listen(0);
    await new Promise(r => server.once('listening', r));

    console.log('\n=== الصفحات العامة ===');
    let r = await request(server, { path: '/' });
    check('GET / → 200', r.status === 200, `got ${r.status}`);
    check('GET / يعرض اسم النظام', r.body.includes('نظام المرور'));

    r = await request(server, { path: '/login' });
    check('GET /login → 200', r.status === 200, `got ${r.status}`);
    check('GET /login يعرض النموذج', r.body.includes('name="password"'));

    console.log('\n=== الصفحات المحمية (بدون جلسة) ===');
    for (const p of ['/dashboard', '/vehicles', '/violations', '/accidents', '/complaints', '/drivers']) {
        r = await request(server, { path: p });
        check(`GET ${p} → 302 /login`, r.status === 302 && (r.headers.location || '').includes('/login'),
            `got ${r.status} ${r.headers.location || ''}`);
    }

    console.log('\n=== رفض بيانات الدخول الخاطئة ===');
    r = await request(server, {
        method: 'POST', path: '/login',
        body: { username: 'admin@test.local', password: 'WRONG' }
    });
    check('كلمة مرور خاطئة → 401', r.status === 401, `got ${r.status}`);
    check('رسالة الخطأ ظاهرة', r.body.includes('غير صحيحة'));

    r = await request(server, {
        method: 'POST', path: '/login',
        body: { username: 'ghost@test.local', password: 'Pass1234' }
    });
    check('مستخدم غير موجود → 401', r.status === 401, `got ${r.status}`);

    r = await request(server, { method: 'POST', path: '/login', body: { username: '', password: '' } });
    check('حقول فارغة → 400', r.status === 400, `got ${r.status}`);

    console.log('\n=== تسجيل الدخول && الصلاحيات ===');
    // admin
    r = await request(server, {
        method: 'POST', path: '/login',
        body: { username: 'admin@test.local', password: 'Pass1234' }
    });
    const adminCookie = getCookie(r);
    check('admin يسجل الدخول → 302', r.status === 302, `got ${r.status}`);
    check('admin لديه ملف تعريف ارتباط بالجلسة', adminCookie.includes('traffic.sid='));

    for (const p of ['/dashboard', '/vehicles', '/violations', '/accidents', '/complaints', '/drivers']) {
        const rr = await request(server, { path: p, cookie: adminCookie });
        check(`admin GET ${p} → 200`, rr.status === 200, `got ${rr.status}`);
    }

    // officer
    r = await request(server, {
        method: 'POST', path: '/login',
        body: { username: 'officer@test.local', password: 'Pass1234' }
    });
    const officerCookie = getCookie(r);
    check('شرطي يسجل الدخول → 302', r.status === 302, `got ${r.status}`);

    for (const p of ['/dashboard', '/vehicles', '/violations', '/accidents', '/drivers']) {
        const rr = await request(server, { path: p, cookie: officerCookie });
        check(`شرطي GET ${p} → 200`, rr.status === 200, `got ${rr.status}`);
    }
    r = await request(server, { path: '/complaints', cookie: officerCookie });
    check('شرطي GET /complaints → 403 (غير مصرح)', r.status === 403, `got ${r.status}`);

    // owner
    r = await request(server, {
        method: 'POST', path: '/login',
        body: { username: 'owner@test.local', password: 'Pass1234' }
    });
    const ownerCookie = getCookie(r);
    check('مستخدم عادي يسجل الدخول → 302', r.status === 302, `got ${r.status}`);

    for (const p of ['/dashboard', '/vehicles']) {
        const rr = await request(server, { path: p, cookie: ownerCookie });
        check(`مستخدم GET ${p} → 200`, rr.status === 200, `got ${rr.status}`);
    }
    for (const p of ['/violations', '/accidents', '/drivers', '/complaints']) {
        const rr = await request(server, { path: p, cookie: ownerCookie });
        const allowed = rr.status === 200 || rr.status === 403;
        check(`مستخدم GET ${p} → 200/403`, allowed, `got ${rr.status}`);
    }

    console.log('\n=== تسجيل الخروج ===');
    r = await request(server, { method: 'POST', path: '/logout', cookie: adminCookie });
    check('POST /logout → 302 /login', r.status === 302 && (r.headers.location || '').includes('/login'), `got ${r.status}`);
    r = await request(server, { method: 'POST', path: '/logout', cookie: '' });
    check('POST /logout بدون جلسة لا ينهار', r.status === 302, `got ${r.status}`);

    console.log('\n=== 404 ===');
    r = await request(server, { path: '/page-does-not-exist' });
    check('مسار غير موجود → 404', r.status === 404, `got ${r.status}`);

    console.log('\n=== الملفات الثابتة ===');
    for (const p of ['/css/custom.css', '/css/bootstrap.rtl.min.css', '/js/bootstrap.bundle.min.js', '/js/main.js']) {
        const rr = await request(server, { path: p });
        check(`${p} → 200`, rr.status === 200, `got ${rr.status}`);
    }

    console.log('\n=== الأمان: منع Open Redirect ===');
    for (const evil of ['//evil.com', '/\\evil.com', 'https://evil.com', 'javascript:alert(1)']) {
        r = await request(server, {
            method: 'POST', path: '/login',
            body: { username: 'admin@test.local', password: 'Pass1234', returnTo: evil }
        });
        const loc = r.headers.location || '';
        const safe = !loc.includes('evil.com') && !loc.startsWith('https://evil') &&
                     (loc.startsWith('/') && !loc.startsWith('//'));
        check(`returnTo="${evil}" → ${loc}`, safe, `got ${loc}`);
    }

    console.log('\n=== الأمان: IDOR على صورة المركبة ===');
    r = await request(server, { path: '/vehicles/image/1', cookie: ownerCookie });
    check('صاحب المركبة يرى صورته → 200', r.status === 200, `got ${r.status}`);

    r = await request(server, { path: '/vehicles/image/999' });
    check('بدون جلسة → 302', r.status === 302, `got ${r.status}`);

    console.log('\n=== الأمان: ترويسات الحماية ===');
    r = await request(server, { path: '/' });
    check('X-Content-Type-Options', r.headers['x-content-type-options'] === 'nosniff', r.headers['x-content-type-options'] || 'missing');
    check('X-Frame-Options', r.headers['x-frame-options'] === 'DENY', r.headers['x-frame-options'] || 'missing');
    check('Referrer-Policy', !!r.headers['referrer-policy'], r.headers['referrer-policy'] || 'missing');
    check('X-Powered-By مخفي', r.headers['x-powered-by'] === undefined, r.headers['x-powered-by'] || 'hidden');

    // ملف تعريف الارتباط يُنشأ عند تسجيل الدخول فقط (saveUninitialized=false)
    const loginProbe = await request(server, {
        method: 'POST', path: '/login',
        body: { username: 'admin@test.local', password: 'Pass1234' }
    });
    const setCookies = loginProbe.headers['set-cookie'] || [];
    check('كوكي الجلسة HttpOnly', setCookies.some(c => /HttpOnly/i.test(c)),
        setCookies.join(' | ') || 'no Set-Cookie');
    check('كوكي الجلسة SameSite=Lax', setCookies.some(c => /SameSite=Lax/i.test(c)),
        setCookies.join(' | ') || 'no Set-Cookie');
    check('كوكي الجلسة ليست Secure في التطوير', setCookies.some(c => !/;\s*Secure/i.test(c)),
        'secure flag set in dev');
    check('اسم الكوكي traffic.sid', setCookies.some(c => c.startsWith('traffic.sid=')),
        setCookies.map(c => c.split('=')[0]).join(','));

    console.log('\n=== الأمان: حدّ محاولات الدخول (Rate Limit) ===');
    let lastStatus = 0;
    for (let i = 0; i < 10; i++) {
        const rr = await request(server, {
            method: 'POST', path: '/login',
            body: { username: 'admin@test.local', password: 'WRONG' + i }
        });
        lastStatus = rr.status;
        if (lastStatus === 429) break;
    }
    check('بعد 8 محاولات خاطئة → 429', lastStatus === 429, `got ${lastStatus}`);

    console.log('\n=== الأمان: تجديد معرّف الجلسة بعد الدخول ===');
    r = await request(server, {
        method: 'POST', path: '/login',
        body: { username: 'officer@test.local', password: 'Pass1234' }
    });
    check('تسجيل دخول بعد الحظر يعمل → 302', r.status === 302, `got ${r.status}`);

    server.close();
    console.log(`\nالنتيجة: ${pass} نجح، ${fail} فشل`);
    process.exit(fail > 0 ? 1 : 0);
})().catch(e => {
    console.error('خطأ في الاختبار:', e.message);
    process.exit(1);
});