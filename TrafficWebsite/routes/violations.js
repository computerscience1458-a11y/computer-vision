const express = require('express');
const router = express.Router();
const { query } = require('../config/db');
const { requireAuth } = require('../middleware/auth');

const SELECT_VIOLATIONS = `
    SELECT vv.VehicleViolation_Id, vv.Vehicle_Id, vv.ViolationPlace,
           vv.ViolationDateTime, vv.PaymentDateTime, vv.Remaining,
           vv.Violation_Stop, v.Violation, v.ViolationPoints, v.ViolationMulct,
           veh.VehicleName, prov.ProvinceName
    FROM VehicleViolation vv
    LEFT JOIN Violation v ON vv.Violation_Id = v.Violation_Id
    LEFT JOIN Vehicle veh ON vv.Vehicle_Id = veh.Vehicle_Id
    LEFT JOIN Province prov ON vv.Province_Id = prov.Province_Id
`;

router.get('/', requireAuth, async (req, res) => {
    const user = req.session.user;
    const roles = user.roles || [];
    const canAdd = roles.includes('admin') || roles.includes('المستخدمين') ||
                   roles.includes('شرطي') || roles.includes('مدير الاستقبال');
    const search = (req.query.search || '').trim();
    const status = (req.query.status || 'all');

    try {
        let rows;
        const params = { search };

        if (canAdd) {
            let where = ' WHERE (1=1) ';
            if (status === 'active') where += ' AND vv.Violation_Stop = 0 ';
            if (status === 'stopped') where += ' AND vv.Violation_Stop = 1 ';
            if (search) where += " AND (CAST(vv.Vehicle_Id AS NVARCHAR) LIKE '%' + @search + '%' OR v.Violation LIKE '%' + @search + '%') ";

            const r = await query(SELECT_VIOLATIONS + where + ' ORDER BY vv.VehicleViolation_Id DESC', params);
            rows = r.recordset;
        } else {
            let where = ' WHERE veh.User_ID = @userId ';
            if (status === 'active') where += ' AND vv.Violation_Stop = 0 ';
            if (status === 'stopped') where += ' AND vv.Violation_Stop = 1 ';
            if (search) where += " AND (CAST(vv.Vehicle_Id AS NVARCHAR) LIKE '%' + @search + '%' OR v.Violation LIKE '%' + @search + '%') ";

            params.userId = user.id;
            const r = await query(SELECT_VIOLATIONS + where + ' ORDER BY vv.VehicleViolation_Id DESC', params);
            rows = r.recordset;
        }

        res.render('violations/index', { title: 'المخالفات', user, violations: rows, search, status, canAdd });

    } catch (err) {
        console.error('[VIOLATIONS] List error:', err.message);
        res.status(500).render('errors/500', { title: 'خطأ', user, message: '��� ��� ��� �����' });
    }
});

router.get('/:id', requireAuth, async (req, res) => {
    const user = req.session.user;
    const id = parseInt(req.params.id, 10);
    if (isNaN(id)) return res.status(400).send('Bad request');

    try {
        const r = await query(
            SELECT_VIOLATIONS + ' WHERE vv.VehicleViolation_Id = @id',
            { id }
        );
        const violation = r.recordset[0];

        if (!violation) {
            return res.status(404).render('errors/404', { title: 'غير موجود', user });
        }

        const roles = user.roles || [];
        const canViewAll = roles.includes('admin') || roles.includes('المستخدمين') ||
                           roles.includes('شرطي') || roles.includes('مدير الاستقبال');

        if (!canViewAll) {
            const own = await query(
                'SELECT User_ID FROM Vehicle WHERE Vehicle_Id = @id',
                { id: violation.Vehicle_Id }
            );
            const owner = own.recordset[0];
            if (!owner || String(owner.User_ID) !== String(user.id)) {
                return res.status(403).render('errors/403', {
                    title: 'غير مصرح', user,
                    message: 'لا يمكنك عرض مخالفة لا تخصك'
                });
            }
        }

        res.render('violations/details', { title: 'تفاصيل المخالفة', user, violation });

    } catch (err) {
        console.error('[VIOLATIONS] Details error:', err.message);
        res.status(500).render('errors/500', { title: 'خطأ', user, message: '��� ��� ��� �����' });
    }
});

module.exports = router;