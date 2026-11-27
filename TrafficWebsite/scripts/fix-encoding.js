/**
 * إصلاح تلف ترميز UTF-8 الناتج عن قراءة الملفات كـ windows-1256.
 * يطبّق التحويل العكسي فقط على الملفات التي بها تلف فعلي.
 *
 * الاستخدام: node scripts/fix-encoding.js [--dry]
 */

const fs = require('fs');
const path = require('path');

const ROOT = path.join(__dirname, '..');
const TARGETS = [
    'routes/accidents.js', 'routes/auth.js', 'routes/complaints.js',
    'routes/dashboard.js', 'routes/drivers.js', 'routes/home.js',
    'routes/vehicles.js', 'routes/violations.js'
];

/**
 * كشف التلف: وجود أحرف في نطاق Latin-1 (U+0080–U+00FF)
 * لا تظهر في نص عربي سليم، وتنتج حصراً عن قراءة UTF-8 كـ windows-1256.
 */
function countMojibakeChars(text) {
    let n = 0;
    for (const ch of text) {
        const cp = ch.codePointAt(0);
        if (cp >= 0x80 && cp <= 0xff) n++;
    }
    return n;
}

function reverseMojibake(text) {
    const cp1256 = new TextDecoder('windows-1256');
    const bytes = [];
    for (const ch of text) {
        const code = ch.codePointAt(0);
        if (code < 256) {
            bytes.push(code);
        } else {
            // يُعاد ترميز الحرف عبر round-trip لبايت واحد
            const b = Buffer.from(ch, 'utf8');
            const dec = new TextDecoder('utf-8', { fatal: false });
            const asChar = dec.decode(Buffer.from([b[0]]));
            const c2 = asChar.codePointAt(0);
            bytes.push(c2 < 256 ? c2 : 0x3f);
        }
    }
    return cp1256.decode(Buffer.from(bytes));
}

const dry = process.argv.includes('--dry');
let changed = 0, skipped = 0;

for (const rel of TARGETS) {
    const full = path.join(ROOT, rel);
    if (!fs.existsSync(full)) { console.log(`!! مفقود: ${rel}`); continue; }

    const current = fs.readFileSync(full, 'utf8');
    const badBefore = countMojibakeChars(current);
    const recovered = reverseMojibake(current);
    const badAfter = countMojibakeChars(recovered);

    const isCorrupt = badBefore > 0 && badAfter < badBefore;

    if (isCorrupt) {
        console.log(`\n[${dry ? 'DRY' : 'FIX'}] ${rel}`);
        console.log(`   أحرف التلف: ${badBefore}  →  ${badAfter}`);
        const sample = recovered.split('\n').find(l => /[\u0600-\u06FF]/.test(l));
        console.log(`   عيّنة: ${sample ? sample.trim().slice(0, 70) : '—'}`);
        if (!dry) {
            fs.writeFileSync(full, recovered, 'utf8');
        }
        changed++;
    } else {
        console.log(`[--] ${rel} سليم (${badBefore} حرف تلف)`);
        skipped++;
    }
}

console.log(`\nالنتيجة: ${changed} مُصلَح، ${skipped} سليم${dry ? ' (تشغيل تجريبي)' : ''}`);