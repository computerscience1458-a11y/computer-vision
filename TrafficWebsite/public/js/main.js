document.addEventListener('DOMContentLoaded', function () {
    // تأكيد الحذف
    document.querySelectorAll('[data-confirm]').forEach(function (el) {
        el.addEventListener('click', function (e) {
            if (!confirm(el.getAttribute('data-confirm'))) {
                e.preventDefault();
            }
        });
    });

    // إظهار/إخفاء حقل البحث
    const toggle = document.getElementById('searchToggle');
    const row = document.getElementById('searchRow');
    if (toggle && row) {
        toggle.addEventListener('click', function () {
            row.style.display = (row.style.display === 'none') ? 'flex' : 'none';
        });
    }

    // إغلاق التنبيهات
    document.querySelectorAll('[data-dismiss]').forEach(function (el) {
        el.addEventListener('click', function () {
            el.parentElement.remove();
        });
    });
});