const express = require('express');
const router = express.Router();
const { query } = require('../config/db');

router.get('/', async (req, res) => {
    const user = (req.session && req.session.user) ? req.session.user : null;
    try {
        const stats = await query(`
            SELECT
              (SELECT COUNT(*) FROM Vehicle WHERE Vehicle_Stop = 0) AS vehicles,
              (SELECT COUNT(*) FROM VehicleViolation) AS violations,
              (SELECT COUNT(*) FROM Accident) AS accidents,
              (SELECT COUNT(*) FROM Complaint) AS complaints
        `);
        res.render('home/index', {
            title: 'الرئيسية',
            user,
            stats: stats.recordset[0]
        });
    } catch (err) {
        res.render('home/index', {
            title: 'الرئيسية', user,
            stats: { vehicles: 0, violations: 0, accidents: 0, complaints: 0 }
        });
    }
});

module.exports = router;