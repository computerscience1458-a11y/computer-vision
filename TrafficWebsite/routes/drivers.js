const express = require('express');
const router = express.Router();
const { query } = require('../config/db');
const { requireAuth, requireRole } = require('../middleware/auth');

const DRIVER_ROLES = ['admin', 'المستخدمين', 'شرطي', 'مدير الاستقبال'];

router.get('/', requireAuth, requireRole(...DRIVER_ROLES), async (req, res) => {
    const user = req.session.user;
    const search = (req.query.search || '').trim();

    try {
        // ملاحظة: LicenseValidityType عمود نصي داخل DriverLicense وليس جدولاً مستقلاً
        const r = await query(
            `SELECT dl.DriverLicense_Id, dl.LicenseOwnerName, dl.Address, dl.Phone,
                    dl.LicenseOwnerBirthDate, dl.LicenseReleasingDate, dl.LicenseRefreshDate,
                    g.Gender, prov.ProvinceName,
                    lic.DriverLicenseType, lic.LicenseValidityType
             FROM DriverLicenses1 dl
             LEFT JOIN Gender g ON dl.Gender_Id = g.Gender_Id
             LEFT JOIN Province prov ON dl.Province_Id = prov.Province_Id
             LEFT JOIN DriverLicense lic ON dl.License_Id = lic.DriverLicense_Id
             WHERE (@search = '' OR dl.LicenseOwnerName LIKE '%' + @search + '%'
                    OR CAST(dl.DriverLicense_Id AS NVARCHAR) LIKE '%' + @search + '%')
             ORDER BY dl.DriverLicense_Id DESC`,
            { search }
        );

        res.render('drivers/index', {
            title: 'رخص القيادة',
            user,
            drivers: r.recordset,
            search,
            canView: true
        });

    } catch (err) {
        console.error('[DRIVERS] List error:', err.message);
        res.status(500).render('errors/500', { title: 'خطأ', user, message: 'حدث خطأ غير متوقع' });
    }
});

module.exports = router;