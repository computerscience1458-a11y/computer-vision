/**
 * فحص قوالب EJS — يتحقق من سلامة القوالب وصحة صياغتها
 * باستخدام بيانات وهمية (بدون قاعدة البيانات).
 *
 * الاستخدام: node scripts/render-test.js
 */

require('dotenv').config();
const path = require('path');
const ejs = require('ejs');

const viewsDir = path.join(__dirname, '..', 'views');

const mockUser = {
    id: 'test-id',
    username: 'testuser',
    email: 'test@example.com',
    roles: ['admin']
};

const baseLocals = {
    user: mockUser,
    currentPath: '/dashboard',
    year: new Date().getFullYear()
};

const cases = [
    ['auth/login.ejs', { title: 'تسجيل الدخول', error: null, returnTo: '', oldUsername: '' }],
    ['home/index.ejs', { title: 'الرئيسية', user: null, stats: { vehicles: 10, violations: 5, accidents: 2, complaints: 1 } }],
    ['dashboard/index.ejs', {
        title: 'لوحة التحكم', user: mockUser,
        stats: { vehicles: 10, violations: 5, accidents: 2, complaints: 1, drivers: 8, provinces: 6, fines: 50000 },
        recent: [{ VehicleViolation_Id: 1, Violation: 'تجاوز السرعة', ViolationDateTime: new Date(), ViolationPlace: 'صنعاء', Remaining: 5000 }],
        isAdmin: true, isEmployee: true, isOfficer: false
    }],
    ['vehicles/index.ejs', {
        title: 'المركبات', user: mockUser, search: '', canManage: true,
        vehicles: [{ Vehicle_Id: 1, VehicleName: 'تويوتا', VehicleType: 'سيارة', VehicleOwnerName: 'أحمد', VehicleColor: 'أبيض', ProvinceName: 'صنعاء', Vehicle_Stop: 0 }]
    }],
    ['vehicles/details.ejs', {
        title: 'تفاصيل المركبة', user: mockUser, canManage: true,
        vehicle: {
            Vehicle_Id: 1, VehicleName: 'تويوتا', VehicleType: 'سيارة', VehicleManufactureType: 'ياباني',
            VehicleColor: 'أبيض', VehiclePaintingType: 'لوحة عادية', PassableLicenseType: 'رخصة خاصة',
            VehicleOwnerName: 'أحمد', ProvinceName: 'صنعاء', DriverLicenseType: 'خاص', Vehicle_Stop: 0, User_ID: 'test-id'
        },
        violations: [{ VehicleViolation_Id: 1, Violation: 'تجاوز السرعة', ViolationPlace: 'صنعاء', ViolationDateTime: new Date(), Remaining: 5000, Violation_Stop: 0 }]
    }],
    ['violations/index.ejs', {
        title: 'المخالفات', user: mockUser, search: '', status: 'all', canAdd: true,
        violations: [{ VehicleViolation_Id: 1, Vehicle_Id: 1, VehicleName: 'تويوتا', Violation: 'تجاوز السرعة', ViolationPlace: 'صنعاء', ProvinceName: 'صنعاء', ViolationDateTime: new Date(), Remaining: 5000, Violation_Stop: 0 }]
    }],
    ['violations/details.ejs', {
        title: 'تفاصيل المخالفة', user: mockUser,
        violation: {
            VehicleViolation_Id: 1, Vehicle_Id: 1, VehicleName: 'تويوتا', Violation: 'تجاوز السرعة',
            ViolationPoints: 2, ViolationMulct: 5000, ViolationPlace: 'صنعاء', ProvinceName: 'صنعاء',
            ViolationDateTime: new Date(), PaymentDateTime: null, Remaining: 5000, Violation_Stop: 0
        }
    }],
    ['accidents/index.ejs', {
        title: 'الحوادث', user: mockUser, search: '', canView: true,
        accidents: [{ Accident_Id: 1, AccidentType: 'حادث تصادم', AccidentPlace: 'شارع الستين', ProvinceName: 'صنعاء', AccidentDateTime: new Date(), DeviceUser: 'أحمد' }]
    }],
    ['accidents/details.ejs', {
        title: 'تفاصيل الحادث', user: mockUser,
        accident: { Accident_Id: 1, AccidentType: 'تصادم', AccidentPlace: 'شارع الستين', ProvinceName: 'صنعاء', AccidentDateTime: new Date(), Notices: 'ملاحظة' },
        damagedVehicles: [{ DamagedVehicle_Id: 1, DamagedSize: 'كبير', Notice: '—', Vehicle_Id: 1, VehicleName: 'تويوتا' }],
        damagedPeople: [{ Damaged_Id: 1, DamagedName: 'محمد', HealthyState: 'جيد', Phone: '0777777777', Address: 'صنعاء', Notice: '—' }]
    }],
    ['complaints/index.ejs', {
        title: 'الشكاوى', user: mockUser, search: '', canManage: true,
        complaints: [{ Complaint_Id: 1, ComplainantName: 'محمد', ComplaintType: 'شكوى على موظف', ComplaintAboutSomeone: 'موظف', ProvinceName: 'صنعاء', Phone: '0777777777', Vehicle_Id: 1 }]
    }],
    ['complaints/details.ejs', {
        title: 'تفاصيل الشكوى', user: mockUser,
        complaint: { Complaint_Id: 1, ComplainantName: 'محمد', ComplaintType: 'شكوى', ComplaintAboutSomeone: 'موظف', Vehicle_Id: 1, ProvinceName: 'صنعاء', Phone: '0777', Address: 'صنعاء', Notice: '—' }
    }],
    ['drivers/index.ejs', {
        title: 'رخص القيادة', user: mockUser, search: '', canView: true,
        drivers: [{ DriverLicense_Id: 1, LicenseOwnerName: 'محمد', DriverLicenseType: 'خاص', Gender: 'ذكر', ProvinceName: 'صنعاء', Phone: '0777', LicenseReleasingDate: new Date(), LicenseRefreshDate: new Date() }]
    }],
    ['errors/404.ejs', { title: 'غير موجود', message: 'الصفحة غير موجودة' }],
    ['errors/403.ejs', { title: 'غير مصرح', message: 'لا تملك صلاحية' }],
    ['errors/500.ejs', { title: 'خطأ', message: 'خطأ داخلي' }]
];

(async () => {
    let pass = 0, fail = 0;

    for (const [file, locals] of cases) {
        try {
            const html = await ejs.renderFile(path.join(viewsDir, file), { ...baseLocals, ...locals });
            if (!html || html.trim().length === 0) throw new Error('output empty');
            console.log(`  OK   ${file}  (${html.length} bytes)`);
            pass++;
        } catch (e) {
            console.log(`  FAIL ${file}  -> ${e.message}`);
            fail++;
        }
    }

    // فحص القوالب الجزئية
    for (const partial of ['partials/head.ejs', 'partials/topbar.ejs', 'partials/sidebar.ejs', 'partials/footer.ejs']) {
        try {
            // head.ejs يحتاج title من الصفحة الأب
            const html = await ejs.renderFile(path.join(viewsDir, partial),
                partial.includes('head') ? { ...baseLocals, title: 'اختبار' } : baseLocals);
            if (!html || html.trim().length === 0) throw new Error('output empty');
            console.log(`  OK   ${partial}  (${html.length} bytes)`);
            pass++;
        } catch (e) {
            console.log(`  FAIL ${partial}  -> ${e.message}`);
            fail++;
        }
    }

    console.log(`\nالنتيجة: ${pass} نجح، ${fail} فشل`);
    process.exit(fail > 0 ? 1 : 0);
})();