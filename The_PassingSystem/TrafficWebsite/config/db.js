require('dotenv').config();

const sql = require('mssql');

const config = {
    server: process.env.DB_SERVER || 'localhost',
    port: parseInt(process.env.DB_PORT || '1435', 10),
    database: process.env.DB_DATABASE || 'TheTrafficDataBase',
    user: process.env.DB_USER,
    password: process.env.DB_PASSWORD,
    options: {
        encrypt: process.env.DB_ENCRYPT === 'true',
        trustServerCertificate: process.env.DB_TRUST_CERT === 'true',
        enableArithAbort: true,
        appName: 'TrafficWebsite'
    },
    pool: {
        max: 10,
        min: 0,
        idleTimeoutMillis: 30000
    },
    connectionTimeout: 15000,
    requestTimeout: 30000
};

let poolPromise = null;

function getPool() {
    if (!poolPromise) {
        poolPromise = new sql.ConnectionPool(config)
            .connect()
            .then(pool => {
                console.log('[DB] Connected to SQL Server:', config.database);
                pool.on('error', err => {
                    console.error('[DB] Pool error:', err.message);
                });
                return pool;
            })
            .catch(err => {
                console.error('[DB] Connection failed:', err.message);
                poolPromise = null;
                throw err;
            });
    }
    return poolPromise;
}

async function query(sqlText, params = {}) {
    const pool = await getPool();
    const request = pool.request();
    for (const [key, value] of Object.entries(params)) {
        request.input(key, value);
    }
    return request.query(sqlText);
}

module.exports = { sql, getPool, query, config };