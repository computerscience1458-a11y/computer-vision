/**
 * فحص أعمدة SQL مقابل قاعدة البيانات الحقيقية.
 * يستخرج أسماء الجداول/الأعمدة من استعلامات التطبيق ويتحقق من وجودها.
 *
 * الاستخدام: node scripts/schema-check.js
 */

require('dotenv').config();
const fs = require('fs');
const path = require('path');
const { getPool } = require('../config/db');

const ROUTES_DIR = path.join(__dirname, '..', 'routes');

// أسماء الأعمدة التي يعرّفها التطبيق كـ aliases (لا تُفحص)
function extractTableRefs(sqlText) {
    const refs = new Set();
    // FROM <table>  /  JOIN <table>
    for (const m of sqlText.matchAll(/\b(?:FROM|JOIN|UPDATE|INSERT\s+INTO)\s+([A-Za-z_][A-Za-z0-9_]*)/gi)) {
        const t = m[1];
        if (!['SELECT', 'VALUES', 'WHERE'].includes(t.toUpperCase())) refs.add(t);
    }
    return [...refs];
}

async function main() {
    const pool = await getPool();

    const files = fs.readdirSync(ROUTES_DIR).filter(f => f.endsWith('.js'));
    let problems = 0;

    for (const file of files) {
        const content = fs.readFileSync(path.join(ROUTES_DIR, file), 'utf8');

        // استخراج كل استعلام SQL (نص بين backticks أو اقتباس مزدوج)
        const queries = [];
        for (const m of content.matchAll(/`([\s\S]*?)`/g)) {
            if (/\b(SELECT|INSERT|UPDATE|DELETE)\b/i.test(m[1])) queries.push(m[1].replace(/\s+/g, ' ').trim());
        }
        for (const m of content.matchAll(/'((?:SELECT|INSERT|UPDATE|DELETE)[\s\S]*?)'/gi)) {
            queries.push(m[1].replace(/\s+/g, ' ').trim());
        }

        if (queries.length === 0) continue;
        console.log(`\n--- ${file} (${queries.length} استعلام) ---`);

        for (const q of queries) {
            // استبدال المتغيرات (@param) بقيم اختبار آمنة
            let probe = q;
            const params = {};
            for (const m of q.matchAll(/@(\w+)/g)) {
                params[m[1]] = m[1] === 'search' ? '' : 1;
            }
            probe = probe.replace(/@(\w+)/g, (s, n) => `'${params[n]}'`);

            // SELECT COUNT wrapper للتحقق من الأعمدة.
            // نُزيل ORDER BY ... DESC/ASC الزائد لأنه غير مسموح داخل مشتق (derived table).
            const probeClean = probe
                .replace(/\bORDER\s+BY\s+[A-Za-z0-9_.]+(\s+(ASC|DESC))?/gi, '')
                .trim()
                .replace(/;+\s*$/, '');
            const checkSql = `SELECT COUNT(*) AS c FROM (${probeClean}) AS _chk`;
            try {
                await pool.request().query(checkSql);
                console.log('  OK   ' + q.slice(0, 72).replace(/\s+/g, ' ') + (q.length > 72 ? '…' : ''));
            } catch (e) {
                console.log('  FAIL ' + q.slice(0, 72).replace(/\s+/g, ' ') + (q.length > 72 ? '…' : ''));
                console.log('       → ' + e.message);
                problems++;
            }
        }
    }

    console.log(`\nالنتيجة: ${problems === 0 ? 'كل الاستعلامات سليمة' : problems + ' استعلام فاشل'}`);
    process.exit(problems > 0 ? 1 : 0);
}

main().catch(e => { console.error('خطأ:', e.message); process.exit(1); });