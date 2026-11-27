const express = require('express');
const router = express.Router();
const { query } = require('../config/db');
const { requireAuth } = require('../middleware/auth');

const SELECT_VEHICLES = `
    SELECT v.Vehicle_Id, v.VehicleName, v.VehicleType, v.VehicleManufactureType,
           v.VehicleColor, v.VehicleImage, v.Vehicle_Stop, v.User_ID,
           vp.VehiclePaintingType,
           plt.PassableLicenseType,
           own.VehicleOwnerName,
           prov.ProvinceName,
           dl.DriverLicenseType
    FROM Vehicle v
    LEFT JOIN VehiclePainting vp ON v.VehiclePainting_Id = vp.VehiclePainting_Id
    LEFT JOIN PassableLicenseType plt ON v.PassableLicenseType_Id = plt.PassableLicenseType_Id
    LEFT JOIN VehicleOwner own ON v.VehicleOwner_Id = own.VehicleOwner_Id
    LEFT JOIN Province prov ON own.Province_Id = prov.Province_Id
    LEFT JOIN DriverLicense dl ON v.License_Id = dl.DriverLicense_Id
`;

router.get('/', requireAuth, async (req, res) => {
    const user = req.session.user;
    const roles = user.roles || [];
    const canManage = roles.includes('admin') || roles.includes('المستخدمين') ||
                      roles.includes('مدير الاستقبال');

    const search = (req.query.search || '').trim();

    try {
        let rows;
        if (canManage) {
            const r = await query(
                SELECT_VEHICLES + ` WHERE (v.Vehicle_Stop = 0)
                 AND (@search = '' OR v.VehicleName LIKE '%' + @search + '%' OR CAST(v.Vehicle_Id AS NVARCHAR) LIKE '%' + @search + '%')
                 ORDER BY v.Vehicle_Id DESC`,
                { search }
            );
            rows = r.recordset;
        } else {
            const r = await query(
                SELECT_VEHICLES + ` WHERE (v.User_ID = @userId AND v.Vehicle_Stop = 0)
                 AND (@search = '' OR v.VehicleName LIKE '%' + @search + '%' OR CAST(v.Vehicle_Id AS NVARCHAR) LIKE '%' + @search + '%')
                 ORDER BY v.Vehicle_Id DESC`,
                { userId: user.id, search }
            );
            rows = r.recordset;
        }

        res.render('vehicles/index', { title: 'المركبات', user, vehicles: rows, search, canManage });

    } catch (err) {
        console.error('[VEHICLES] List error:', err.message);
        res.status(500).render('errors/500', { title: 'خطأ', user, message: '��� ��� ��� �����' });
    }
});

router.get('/image/:id', requireAuth, async (req, res) => {
    const user = req.session.user;
    const id = parseInt(req.params.id, 10);
    if (isNaN(id)) return res.status(400).send('Bad request');

    try {
        const r = await query(
            'SELECT VehicleImage, User_ID FROM Vehicle WHERE Vehicle_Id = @id',
            { id }
        );
        const row = r.recordset[0];

        if (!row || !row.VehicleImage || row.VehicleImage.length === 0) {
            return res.status(404).send('No image');
        }

        // منع الوصول غير المصرح: أصحاب المركبات يرون صور مركباتهم فقط
        const roles = user.roles || [];
        const canViewAll = roles.includes('admin') || roles.includes('المستخدمين') ||
                           roles.includes('مدير الاستقبال') || roles.includes('شرطي');
        if (!canViewAll && String(row.User_ID) !== String(user.id)) {
            return res.status(403).send('Forbidden');
        }

        res.set('Content-Type', 'image/jpeg');
        res.set('Cache-Control', 'private, max-age=300');
        res.send(Buffer.from(row.VehicleImage));
    } catch (err) {
        console.error('[VEHICLES] Image error:', err.message);
        res.status(500).send('Error');
    }
});

router.get('/:id', requireAuth, async (req, res) => {
    const user = req.session.user;
    const id = parseInt(req.params.id, 10);
    if (isNaN(id)) return res.status(400).send('Bad request');

    try {
        const r = await query(
            SELECT_VEHICLES + ' WHERE v.Vehicle_Id = @id',
            { id }
        );
        const vehicle = r.recordset[0];

        if (!vehicle) {
            return res.status(404).render('errors/404', { title: 'غير موجود', user });
        }

        // التحقق من الملكية
        const roles = user.roles || [];
        const canManage = roles.includes('admin') || roles.includes('المستخدمين') ||
                          roles.includes('مدير الاستقبال');
        if (!canManage && String(vehicle.User_ID) !== String(user.id)) {
            return res.status(403).render('errors/403', {
                title: 'غير مصرح', user,
                message: 'لا يمكنك عرض بيانات مركبة لا تخصك'
            });
        }

        const vio = await query(
            `SELECT TOP 10 vv.VehicleViolation_Id, v.Violation, vv.ViolationDateTime,
                    vv.ViolationPlace, vv.Remaining, vv.Violation_Stop
             FROM VehicleViolation vv
             LEFT JOIN Violation v ON vv.Violation_Id = v.Violation_Id
             WHERE vv.Vehicle_Id = @id
             ORDER BY vv.VehicleViolation_Id DESC`,
            { id }
        );

        res.render('vehicles/details', {
            title: 'تفاصيل المركبة', user, vehicle,
            violations: vio.recordset, canManage
        });

    } catch (err) {
        console.error('[VEHICLES] Details error:', err.message);
        res.status(500).render('errors/500', { title: 'خطأ', user, message: '��� ��� ��� �����' });
    }
});

module.exports = router;