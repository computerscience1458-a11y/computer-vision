const express = require('express');
const router = express.Router();
const { query } = require('../config/db');
const { requireAuth } = require('../middleware/auth');

router.get('/', requireAuth, async (req, res) => {
    const user = req.session.user;
    const roles = user.roles || [];
    const isAdmin = roles.includes('admin');
    const isEmployee = roles.includes('المستخدمين') || roles.includes('مدير الاستقبال') || isAdmin;
    const isOfficer = roles.includes('شرطي');

    try {
        let stats = {
            vehicles: 0,
            violations: 0,
            accidents: 0,
            complaints: 0,
            drivers: 0,
            provinces: 0,
            fines: 0
        };

        const provResult = await query('SELECT COUNT(*) AS c FROM Province');
        stats.provinces = provResult.recordset[0].c;

        if (isAdmin || isEmployee || isOfficer) {
            const v = await query('SELECT COUNT(*) AS c FROM Vehicle WHERE Vehicle_Stop = 0');
            stats.vehicles = v.recordset[0].c;

            const vio = await query('SELECT COUNT(*) AS c FROM VehicleViolation');
            stats.violations = vio.recordset[0].c;

            const acc = await query('SELECT COUNT(*) AS c FROM Accident');
            stats.accidents = acc.recordset[0].c;

            const comp = await query('SELECT COUNT(*) AS c FROM Complaint');
            stats.complaints = comp.recordset[0].c;

            const drv = await query('SELECT COUNT(*) AS c FROM DriverLicenses1');
            stats.drivers = drv.recordset[0].c;

            // Remaining مخزَّن كـ nvarchar في قاعدة البيانات — يجب CAST قبل SUM
            const fines = await query(
                `SELECT ISNULL(SUM(CASE WHEN ISNUMERIC(Remaining) = 1
                                          THEN CAST(Remaining AS DECIMAL(18,2)) ELSE 0 END), 0) AS total
                 FROM VehicleViolation`
            );
            stats.fines = fines.recordset[0].total;
        }

        // آخر المخالفات
        const recent = await query(
            `SELECT TOP 8 vv.VehicleViolation_Id, v.Violation, vv.ViolationDateTime, vv.ViolationPlace, vv.Remaining
             FROM VehicleViolation vv
             LEFT JOIN Violation v ON vv.Violation_Id = v.Violation_Id
             ORDER BY vv.VehicleViolation_Id DESC`
        );

        res.render('dashboard/index', {
            title: 'لوحة التحكم',
            user,
            stats,
            recent: recent.recordset,
            isAdmin,
            isEmployee,
            isOfficer
        });

    } catch (err) {
        console.error('[DASHBOARD] Error:', err.message);
        res.status(500).render('errors/500', { title: 'خطأ', user, message: '��� ��� ��� �����' });
    }
});

module.exports = router;