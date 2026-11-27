/**
 * التحقق من كلمات مرور ASP.NET Core Identity (V2 و V3)
 *
 * V2: { 0x00, salt(16), subkey(32) }  — PBKDF2 HMAC-SHA1, 1000 تكرار
 * V3: { 0x01, prf(4), iter(4), saltLen(4), salt, subkey }
 *     prf: 0=HMACSHA1, 1=HMACSHA256, 2=HMACSHA512 (big-endian)
 */

const crypto = require('crypto');

const PRF = { 0: 'sha1', 1: 'sha256', 2: 'sha512' };

const V2_ITERATIONS = 1000;
const V2_SALT_LEN = 16;
const V2_SUBKEY_LEN = 32;

function verifyV2(hashBuffer, password) {
    if (hashBuffer.length !== 1 + V2_SALT_LEN + V2_SUBKEY_LEN) return false;

    const salt = hashBuffer.subarray(1, 1 + V2_SALT_LEN);
    const expected = hashBuffer.subarray(1 + V2_SALT_LEN);

    const actual = crypto.pbkdf2Sync(password, salt, V2_ITERATIONS, V2_SUBKEY_LEN, 'sha1');
    if (actual.length !== expected.length) return false;

    return crypto.timingSafeEqual(actual, expected);
}

function verifyV3(hashBuffer, password) {
    if (hashBuffer.length < 13 + 16 + 16) return false;

    const prfValue = hashBuffer.readUInt32BE(1);
    const iterCount = hashBuffer.readUInt32BE(5);
    const saltLength = hashBuffer.readUInt32BE(9);

    const algorithm = PRF[prfValue];
    if (!algorithm) return false;
    if (iterCount < 1) return false;
    if (saltLength < 16) return false;
    if (13 + saltLength >= hashBuffer.length) return false;

    const salt = hashBuffer.subarray(13, 13 + saltLength);
    const expected = hashBuffer.subarray(13 + saltLength);
    if (expected.length < 16) return false;

    let actual;
    try {
        actual = crypto.pbkdf2Sync(password, salt, iterCount, expected.length, algorithm);
    } catch (e) {
        return false;
    }

    if (actual.length !== expected.length) return false;

    return crypto.timingSafeEqual(actual, expected);
}

/**
 * يتحقق من كلمة المرور مقابل أي Hash مخزّن (V2 أو V3).
 * لا يفك التشفير ولا يعدّل البيانات — مقارنة فقط.
 */
function verifyIdentityPassword(password, storedHash) {
    if (!storedHash || typeof storedHash !== 'string' || !password) return false;

    let hashBuffer;
    try {
        hashBuffer = Buffer.from(storedHash, 'base64');
    } catch (e) {
        return false;
    }

    if (hashBuffer.length === 0) return false;

    switch (hashBuffer[0]) {
        case 0x00:
            return verifyV2(hashBuffer, password);
        case 0x01:
            return verifyV3(hashBuffer, password);
        default:
            return false;
    }
}

/** يكشف إصدار الصيغة لأغراض التشخيص فقط */
function detectVersion(storedHash) {
    try {
        const b = Buffer.from(storedHash, 'base64');
        if (b.length === 0) return 'empty';
        if (b[0] === 0x00) return 'v2';
        if (b[0] === 0x01) return 'v3';
        return 'unknown';
    } catch (e) {
        return 'invalid';
    }
}

module.exports = { verifyIdentityPassword, detectVersion, PRF };