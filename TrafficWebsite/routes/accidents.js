const express = require('express');
const router = express.Router();
const { query } = require('../config/db');
const { requireAuth } = require('../middleware/auth');

router.get('/', requireAuth, async (req, res) => {
    const user = req.session.user;
    const roles = user.roles || [];
    const canView = roles.includes('admin') || roles.includes('المستخدمين') ||
                    roles.includes('شرطي') || roles.includes('مدير الاستقبال');
    const search = (req.query.search || '').trim();

    try {
        let rows = [];
        if (canView) {
            const r = await query(
                `SELECT a.Accident_Id, a.AccidentPlace, a.AccidentDateTime, a.Notices,
                        at.AccidentType, prov.ProvinceName
                 FROM Accident a
                 LEFT JOIN AccidentType at ON a.AccidentType_Id = at.AccidentType_Id
                 LEFT JOIN Province prov ON a.Province_Id = prov.Province_Id
                 WHERE (@search = '' OR a.AccidentPlace LIKE '%' + @search + '%')
                 ORDER BY a.Accident_Id DESC`,
                { search }
            );
            rows = r.recordset;
        }

        res.render('accidents/index', { title: 'الحوادث', user, accidents: rows, search, canView });

    } catch (err) {
        console.error('[ACCIDENTS] List error:', err.message);
        res.status(500).render('errors/500', { title: 'خطأ', user, message: '��� ��� ��� �����' });
    }
});

router.get('/:id', requireAuth, async (req, res) => {
    const user = req.session.user;
    const roles = user.roles || [];
    const canView = roles.includes('admin') || roles.includes('المستخدمين') ||
                    roles.includes('شرطي') || roles.includes('مدير الاستقبال');

    if (!canView) {
        return res.status(403).render('errors/403', {
            title: 'غير مصرح', user,
            message: 'ليس لديك صلاحية لعرض الحوادث'
        });
    }

    const id = parseInt(req.params.id, 10);
    if (isNaN(id)) return res.status(400).send('Bad request');

    try {
        const r = await query(
            `SELECT a.Accident_Id, a.AccidentPlace, a.AccidentDateTime, a.Notices,
                    at.AccidentType, prov.ProvinceName
             FROM Accident a
             LEFT JOIN AccidentType at ON a.AccidentType_Id = at.AccidentType_Id
             LEFT JOIN Province prov ON a.Province_Id = prov.Province_Id
             WHERE a.Accident_Id = @id`,
            { id }
        );
        const accident = r.recordset[0];

        if (!accident) {
            return res.status(404).render('errors/404', { title: 'غير موجود', user });
        }

        const damagedVehicles = await query(
            `SELECT dv.DamagedVehicle_Id, dv.DamagedSize, dv.Notice, dv.Vehicle_Id, v.VehicleName
             FROM DamagedVehicle dv
             LEFT JOIN Vehicle v ON dv.Vehicle_Id = v.Vehicle_Id
             WHERE dv.Accident_Id = @id`,
            { id }
        );

        const damagedPeople = await query(
            `SELECT dp.Damaged_Id, dp.DamagedName, dp.HealthyState, dp.Phone, dp.Address, dp.Notice
             FROM DamagedPeople dp
             WHERE dp.Accident_Id = @id`,
            { id }
        );

        res.render('accidents/details', {
            title: 'تفاصيل الحادث', user, accident,
            damagedVehicles: damagedVehicles.recordset,
            damagedPeople: damagedPeople.recordset
        });

    } catch (err) {
        console.error('[ACCIDENTS] Details error:', err.message);
        res.status(500).render('errors/500', { title: 'خطأ', user, message: '��� ��� ��� �����' });
    }
});

module.exports = router;