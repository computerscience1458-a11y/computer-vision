# نظام المرور الإلكتروني — الموقع الإلكتروني

موقع ويب عربي (RTL) مبني بـ **Node.js + Express.js + EJS + Bootstrap 5**،
يعمل محلياً على `http://localhost:3000` ومتصل بقاعدة البيانات `TheTrafficDataBase`
على SQL Server 2019.

---

## 1. المتطلبات

| المتطلب | الإصدار | ملاحظات |
|----------|---------|----------|
| Node.js | 22.x | مُثبّت على الجهاز |
| SQL Server | 2019 (نسخة `SQL2019`) | المنفذ **1435** |
| قاعدة البيانات | `TheTrafficDataBase` | موجودة مسبقاً |

---

## 2. التشغيل

```powershell
cd D:\My_Graduation_Project\TrafficWebsite
npm install
npm start
```

ثم افتح المتصفح على: **http://localhost:3000**

للتشغيل مع إعادة التحميل التلقائي أثناء التطوير:

```powershell
npm run dev
```

---

## 3. إعدادات الاتصال

تُقرأ الإعدادات من ملف `.env` (لا تصل إلى المتصفح إطلاقاً):

```
DB_SERVER=localhost
DB_PORT=1435
DB_DATABASE=TheTrafficDataBase
DB_USER=Asalah
DB_PASSWORD=******
PORT=3000
SESSION_SECRET=******
SESSION_MAX_AGE_MINUTES=30
```

---

## 4. تسجيل الدخول

يقبل الموقع حسابات `AspNetUsers` الموجودة في قاعدة البيانات، ويدعم
صيغتي التخزين التاليتين لكلمات المرور:

| الصيغة | الخوارزمية | التكرارات | الملح | المفتاح |
|---------|-------------|-----------|-------|---------|
| **V2** | PBKDF2 HMAC-SHA1 | 1,000 | 16 بايت | 32 بايت |
| **V3** | PBKDF2 HMAC-SHA512 | 100,000 | 16 بايت | 32 بايت |

يتم اكتشاف الصيغة تلقائياً من بايت العلامة (`0x00` = V2، `0x01` = V3)،
وتُجرى المقارنة باستخدام `crypto.timingSafeEqual` لمنع هجمات التوقيت.

### حساب جاهز للتجربة

| الحقل | القيمة |
|-------|--------|
| اسم المستخدم | `fatmaqurmoss@gmail.com` |
| كلمة المرور | `Traffic@2026` |
| الدور | `admin` (كل الصلاحيات) |

الحسابات الأخرى (`asalah@gmail.com`, `fatma@gmail.com`, `abc@gmail.com`)
موجودة لكن كلمات مرورها غير معروفة. لتفعيل أي منها:

```powershell
node scripts/set-password.js <username> <newPassword>
```

### أدوات سطر الأوامر

فحص حساب دون تشغيل الموقع (قراءة فقط):

```powershell
node scripts/check-login.js <username> <password>
```

تعيين كلمة مرور جديدة لحساب موجود (اختياري — يعدّل `PasswordHash` فقط):

```powershell
node scripts/set-password.js <username> <newPassword>
```

---

## 5. الأدوار والصلاحيات

الأدوار مقروءة من `AspNetRoles` عبر `AspNetUserRoles`:

| الدور | ما يستطيعه |
|-------|-------------|
| `admin` | كل الصفحات |
| `المستخدمين` / `مدير الاستقبال` | المركبات، المخالفات، الحوادث، الرخص، الشكاوى |
| `شرطي` | المركبات، المخالفات، الحوادث، الرخص |
| `المستخدمين` (كصاحب مركبة) | لوحة التحكم + مركباته فقط |

**ملاحظة:** جدول `RolesActions` فارغ في قاعدة البيانات، لذا لم يتم
استخدامه أو تعبئته. الصلاحيات مطبّقة في الخادم عبر `middleware/auth.js`.

### التحقق على الخادم

```javascript
router.get('/', requireAuth, requireRole('admin', 'المستخدمين'), handler);
```

كل استعلام值得一提 يرشّح البيانات حسب هوية المستخدم:

```sql
WHERE v.User_ID = @userId
```

---

## 6. البنية

```
TrafficWebsite/
├── server.js              نقطة الدخول + إعداد Express
├── appsettings.json       (غير مستخدم)
├── .env                   إعدادات الاتصال والجلسات
├── config/
│   ├── db.js              اتصال SQL Server (mssql) + Parameterized Queries
│   └── passwordHasher.js  التحقق من V2/V3
├── middleware/
│   └── auth.js            requireAuth / requireRole
├── routes/
│   ├── home.js            الصفحة الرئيسية
│   ├── auth.js            دخول / خروج
│   ├── dashboard.js       لوحة التحكم
│   ├── vehicles.js        المركبات
│   ├── violations.js      المخالفات
│   ├── accidents.js       الحوادث
│   ├── complaints.js      الشكاوى
│   └── drivers.js         رخص القيادة
├── views/                 قوالب EJS
│   ├── partials/          head / topbar / sidebar / footer
│   ├── auth/              login
│   ├── dashboard/
│   ├── vehicles/
│   ├── violations/
│   ├── accidents/
│   ├── complaints/
│   ├── drivers/
│   └── errors/            403 / 404 / 500
├── public/
│   ├── css/               bootstrap.rtl.min.css + custom.css
│   └── js/                bootstrap.bundle.min.js + main.js
└── scripts/
    ├── check-login.js         فحص حساب
    ├── set-password.js        تعيين كلمة مرور
    ├── render-test.js         فحص القوالب
    └── integration-test.js    اختبار تكاملي
```

---

## 7. الاختبارات

```powershell
npm test              # 43 اختبار تكاملي (مصادقة، صلاحيات، صفحات، ملفات ثابتة)
npm run test:templates # فحص جميع قوالب EJS
```

الاختبارات تستبدل طبقة قاعدة البيانات ببيانات وهمية، ولا تلمس
قاعدة البيانات الحقيقية.

---

## 8. الأمان

| الخطر | المعالجة |
|-------|----------|
| SQL Injection | `request.input()` في كل استعلام — لا دمج نصوص |
| كلمات المرور | PBKDF2 + `timingSafeEqual`، لا تُخزَّن أو تُطبع |
| جلسات | `httpOnly` + `sameSite=lax` + `secure` في الإنتاج |
|timeout | انتهاء الجلسة بعد 30 دقيقة خمولاً |
| XSS | EJS يفلت المخرجات تلقائياً (`<%= %>`) |
| الصلاحيات | على الخادم قبل تنفيذ أي عملية |
| بيانات الاتصال | في `.env` فقط، لا تصل للمتصفح |

---

## 9. ملاحظات

- الموقع لا يعدّل بنية قاعدة البيانات إطلاقاً (قراءة فقط، عدا أداة `set-password.js`).
- لم يتم حذف أو تعديل أي ملف من `WebPortal` (ASP.NET Core) أو مشروع Android.
- Bootstrap 5.3.3 محلي بالكامل — لا يوجد اعتماد على CDN.