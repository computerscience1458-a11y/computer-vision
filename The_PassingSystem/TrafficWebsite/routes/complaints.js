const express = require('express');
const router = express.Router();
const { query } = require('../config/db');
const { requireAuth, requireRole } = require('../middleware/auth');

// الأدوار التي يحق لها الاطلاع على الشكاوى
const COMPLAINT_ROLES = ['admin', 'المستخدمين', 'مدير الاستقبال'];

router.get('/', requireAuth, requireRole(...COMPLAINT_ROLES), async (req, res) => {
    const user = req.session.user;
    const search = (req.query.search || '').trim();

    try {
        const r = await query(
            `SELECT c.Complaint_Id, c.ComplainantName, c.Complaint, c.ComplaintDateTime,
                    c.PaymentMoney, c.Complaint_Stop, c.Vehicle_Id,
                    ct.ComplaintType, prov.ProvinceName
             FROM Complaint c
             LEFT JOIN ComplaintType ct ON c.ComplaintType_Id = ct.ComplaintType_Id
             LEFT JOIN Province prov ON c.Province_Id = prov.Province_Id
             WHERE (@search = '' OR c.ComplainantName LIKE '%' + @search + '%'
                    OR CAST(c.Complaint_Id AS NVARCHAR) LIKE '%' + @search + '%')
             ORDER BY c.Complaint_Id DESC`,
            { search }
        );

        res.render('complaints/index', {
            title: 'الشكاوى',
            user,
            complaints: r.recordset,
            search,
            canManage: true
        });

    } catch (err) {
        console.error('[COMPLAINTS] List error:', err.message);
        res.status(500).render('errors/500', { title: 'خطأ', user, message: 'حدث خطأ غير متوقع' });
    }
});

router.get('/:id', requireAuth, requireRole(...COMPLAINT_ROLES), async (req, res) => {
    const user = req.session.user;
    const id = parseInt(req.params.id, 10);
    if (isNaN(id)) return res.status(400).send('Bad request');

    try {
        const r = await query(
            `SELECT c.Complaint_Id, c.ComplainantName, c.Complaint, c.ComplaintDateTime,
                    c.PaymentMoney, c.Complaint_Stop, c.Complaint_StopDate, c.Vehicle_Id,
                    ct.ComplaintType, prov.ProvinceName
             FROM Complaint c
             LEFT JOIN ComplaintType ct ON c.ComplaintType_Id = ct.ComplaintType_Id
             LEFT JOIN Province prov ON c.Province_Id = prov.Province_Id
             WHERE c.Complaint_Id = @id`,
            { id }
        );
        const complaint = r.recordset[0];

        if (!complaint) {
            return res.status(404).render('errors/404', { title: 'غير موجود', user });
        }

        res.render('complaints/details', { title: 'تفاصيل الشكوى', user, complaint });

    } catch (err) {
        console.error('[COMPLAINTS] Details error:', err.message);
        res.status(500).render('errors/500', { title: 'خطأ', user, message: 'حدث خطأ غير متوقع' });
    }
});

module.exports = router;