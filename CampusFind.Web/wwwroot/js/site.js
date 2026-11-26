/* ============================================================
   CampusFind site behaviors
   Toasts · confirm modals · image preview · notifications · forms
   (Persian messages, Persian digits)
   ============================================================ */
(function () {
    'use strict';

    var csrfToken = document.querySelector('meta[name="csrf-token"]')?.content;

    // Persian digits for numbers rendered by JavaScript.
    function faDigits(value) {
        return String(value).replace(/\d/g, function (d) { return '۰۱۲۳۴۵۶۷۸۹'[d]; });
    }

    // Persian messages for the jQuery Validation plugin.
    if (window.jQuery && window.jQuery.validator) {
        // The Jalali date picker stores its value in a hidden input; include
        // hidden fields in validation so the required rule is checked client-side.
        jQuery.validator.setDefaults({ ignore: [] });
        jQuery.extend(jQuery.validator.messages, {
            required: 'این فیلد الزامی است.',
            email: 'لطفاً یک نشانی رایانامه معتبر وارد کنید.',
            url: 'لطفاً یک نشانی اینترنتی معتبر وارد کنید.',
            date: 'لطفاً یک تاریخ معتبر وارد کنید.',
            number: 'لطفاً یک عدد معتبر وارد کنید.',
            digits: 'لطفاً فقط رقم وارد کنید.',
            creditcard: 'لطفاً یک شماره کارت معتبر وارد کنید.',
            equalTo: 'مقدار این فیلد با فیلد قبلی یکسان نیست.',
            maxlength: jQuery.validator.format('تعداد کاراکترها نباید بیشتر از {0} باشد.'),
            minlength: jQuery.validator.format('تعداد کاراکترها نباید کمتر از {0} باشد.'),
            rangelength: jQuery.validator.format('مقدار این فیلد باید بین {0} تا {1} کاراکتر باشد.'),
            range: jQuery.validator.format('مقدار این فیلد باید بین {0} و {1} باشد.'),
            max: jQuery.validator.format('مقدار این فیلد باید کوچک‌تر یا مساوی {0} باشد.'),
            min: jQuery.validator.format('مقدار این فیلد باید بزرگ‌تر یا مساوی {0} باشد.')
        });
    }

    // ------------------------------------------------------------------
    // Toasts
    // ------------------------------------------------------------------
    document.querySelectorAll('.toast').forEach(function (toastEl) {
        try { new bootstrap.Toast(toastEl).show(); } catch (e) { /* noop */ }
    });

    // ------------------------------------------------------------------
    // Confirmation modal for forms marked with data-confirm
    // ------------------------------------------------------------------
    var pendingConfirmForm = null;
    var confirmModalEl = document.getElementById('confirmModal');

    document.addEventListener('submit', function (event) {
        var form = event.target;
        if (!(form instanceof HTMLFormElement) || !form.hasAttribute('data-confirm')) {
            return;
        }

        if (form.dataset.confirmed === 'true') {
            form.dataset.confirmed = '';
            return;
        }

        event.preventDefault();
        pendingConfirmForm = form;

        if (confirmModalEl) {
            document.getElementById('confirmModalMessage').textContent =
                form.getAttribute('data-confirm') || 'این عملیات قابل بازگشت نیست.';
            new bootstrap.Modal(confirmModalEl).show();
        } else {
            if (window.confirm(form.getAttribute('data-confirm'))) {
                form.dataset.confirmed = 'true';
                form.submit();
            }
        }
    });

    var confirmAccept = document.getElementById('confirmModalAccept');
    if (confirmAccept) {
        confirmAccept.addEventListener('click', function () {
            if (pendingConfirmForm) {
                pendingConfirmForm.dataset.confirmed = 'true';
                pendingConfirmForm.submit();
                pendingConfirmForm = null;
            }
            bootstrap.Modal.getInstance(confirmModalEl)?.hide();
        });
    }

    // ------------------------------------------------------------------
    // Loading state for forms marked with data-loading
    // ------------------------------------------------------------------
    document.addEventListener('submit', function (event) {
        var form = event.target;
        if (!(form instanceof HTMLFormElement) || !form.hasAttribute('data-loading')) {
            return;
        }
        var button = form.querySelector('button[type="submit"]:not(:disabled)');
        if (button) {
            setTimeout(function () {
                button.disabled = true;
                button.dataset.originalHtml = button.innerHTML;
                button.innerHTML = '<span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>در حال پردازش...';
            }, 10);
        }
    });

    // ------------------------------------------------------------------
    // Image upload preview + client-side validation
    // ------------------------------------------------------------------
    var uploadZone = document.getElementById('uploadZone');
    if (uploadZone) {
        var fileInput = uploadZone.querySelector('input[type="file"]');
        var preview = document.getElementById('imagePreview');
        var prompt = document.getElementById('uploadPrompt');

        uploadZone.addEventListener('click', function () { fileInput?.click(); });

        ['dragover', 'dragenter'].forEach(function (type) {
            uploadZone.addEventListener(type, function (event) {
                event.preventDefault();
                uploadZone.classList.add('dragover');
            });
        });

        ['dragleave', 'drop'].forEach(function (type) {
            uploadZone.addEventListener(type, function (event) {
                event.preventDefault();
                uploadZone.classList.remove('dragover');
            });
        });

        uploadZone.addEventListener('drop', function (event) {
            if (event.dataTransfer?.files?.length && fileInput) {
                fileInput.files = event.dataTransfer.files;
                showPreview(fileInput.files[0]);
            }
        });

        if (fileInput) {
            fileInput.addEventListener('change', function () {
                if (fileInput.files?.length) {
                    showPreview(fileInput.files[0]);
                }
            });
        }

        function showPreview(file) {
            var errorSpan = document.querySelector('[data-valmsg-for="ImageFile"]');
            var allowed = ['image/jpeg', 'image/png', 'image/webp'];
            var maxSize = 5 * 1024 * 1024;

            if (allowed.indexOf(file.type) === -1) {
                fileInput.value = '';
                if (preview) { preview.classList.add('d-none'); }
                if (prompt) { prompt.classList.remove('d-none'); }
                if (errorSpan) { errorSpan.textContent = 'فقط تصاویر JPG، JPEG، PNG و WEBP قابل قبول هستند.'; }
                return;
            }

            if (file.size > maxSize) {
                fileInput.value = '';
                if (preview) { preview.classList.add('d-none'); }
                if (prompt) { prompt.classList.remove('d-none'); }
                if (errorSpan) { errorSpan.textContent = 'حجم تصویر نباید از ۵ مگابایت بیشتر باشد.'; }
                return;
            }

            if (errorSpan) { errorSpan.textContent = ''; }

            var reader = new FileReader();
            reader.onload = function (e) {
                if (preview) {
                    preview.src = e.target.result;
                    preview.classList.remove('d-none');
                }
                if (prompt) { prompt.classList.add('d-none'); }
            };
            reader.readAsDataURL(file);
        }
    }

    // ------------------------------------------------------------------
    // Jalali (Shamsi) date picker: three selects synced to a hidden input.
    // The hidden input keeps an ISO Gregorian date (yyyy-MM-dd) so server-side
    // model binding and validation stay unchanged.
    // ------------------------------------------------------------------
    var jalaliMonths = ['فروردین', 'اردیبهشت', 'خرداد', 'تیر', 'مرداد', 'شهریور',
        'مهر', 'آبان', 'آذر', 'دی', 'بهمن', 'اسفند'];

    function jDiv(a, b) { return Math.trunc(a / b); }
    function jMod(a, b) { return a - Math.trunc(a / b) * b; }

    var jalaliBreaks = [-61, 9, 38, 199, 426, 686, 756, 818, 1111, 1181, 1210, 1635, 2060, 2097, 2192, 2262, 2324, 2394, 2456, 3178];

    function jalCal(jy) {
        var bl = jalaliBreaks.length;
        var gy = jy + 621;
        var leapJ = -14;
        var jp = jalaliBreaks[0];
        var jm, jump = 0, leap, leapG, march, n, i;

        for (i = 1; i < bl; i += 1) {
            jm = jalaliBreaks[i];
            jump = jm - jp;
            if (jy < jm) { break; }
            leapJ = leapJ + jDiv(jump, 33) * 8 + jDiv(jMod(jump, 33), 4);
            jp = jm;
        }
        n = jy - jp;

        leapJ = leapJ + jDiv(n, 33) * 8 + jDiv(jMod(n, 33) + 3, 4);
        if (jMod(jump, 33) === 4 && jump - n === 4) { leapJ += 1; }

        leapG = jDiv(gy, 4) - jDiv((jDiv(gy, 100) + 1) * 3, 4) - 150;
        march = 20 + leapJ - leapG;

        if (jump - n < 6) { n = n - jump + jDiv(jump + 4, 33) * 33; }
        leap = jMod(jMod(n + 1, 33) - 1, 4);
        if (leap === -1) { leap = 4; }

        return { leap: leap, gy: gy, march: march };
    }

    function g2d(gy, gm, gd) {
        var d = jDiv((gy + jDiv(gm - 8, 6) + 100100) * 1461, 4)
            + jDiv(153 * jMod(gm + 9, 12) + 2, 5)
            + gd - 34840408;
        return d - jDiv(jDiv(gy + 100100 + jDiv(gm - 8, 6), 100) * 3, 4) + 752;
    }

    function d2g(jdn) {
        var j = 4 * jdn + 139361631;
        j = j + jDiv(jDiv(4 * jdn + 183187720, 146097) * 3, 4) * 4 - 3908;
        var i = jDiv(jMod(j, 1461), 4) * 5 + 308;
        var gd = jDiv(jMod(i, 153), 5) + 1;
        var gm = jMod(jDiv(i, 153), 12) + 1;
        var gy = jDiv(j, 1461) - 100100 + jDiv(8 - gm, 6);
        return { gy: gy, gm: gm, gd: gd };
    }

    function j2d(jy, jm, jd) {
        var r = jalCal(jy);
        return g2d(r.gy, 3, r.march) + (jm - 1) * 31 - jDiv(jm, 7) * (jm - 7) + jd - 1;
    }

    function d2j(jdn) {
        var gy = d2g(jdn).gy;
        var jy = gy - 621;
        var r = jalCal(jy);
        var jdn1f = g2d(gy, 3, r.march);
        var k;

        k = jdn - jdn1f;
        if (k >= 0) {
            if (k <= 185) {
                return { jy: jy, jm: 1 + jDiv(k, 31), jd: jMod(k, 31) + 1 };
            }
            k -= 186;
        } else {
            jy -= 1;
            k += 179;
            if (r.leap === 1) { k += 1; }
        }
        return { jy: jy, jm: 7 + jDiv(k, 30), jd: jMod(k, 30) + 1 };
    }

    function jalaliMonthLength(jy, jm) {
        if (jm <= 6) { return 31; }
        if (jm <= 11) { return 30; }
        return jalCal(jy).leap === 0 ? 30 : 29;
    }

    function initJalaliPicker(root) {
        var hidden = document.querySelector('input[name="' + root.getAttribute('data-jalali-for') + '"]');
        if (!hidden) { return; }

        var daySel = root.querySelector('[data-jalali="day"]');
        var monthSel = root.querySelector('[data-jalali="month"]');
        var yearSel = root.querySelector('[data-jalali="year"]');
        if (!daySel || !monthSel || !yearSel) { return; }

        function addOption(select, value, text) {
            var option = document.createElement('option');
            option.value = String(value);
            option.textContent = text;
            select.appendChild(option);
        }

        // Initial value: the hidden input (edit/postback) or today.
        var initial;
        var match = (hidden.value || '').trim().match(/^(\d{4})-(\d{2})-(\d{2})/);
        if (match) {
            initial = d2j(g2d(+match[1], +match[2], +match[3]));
        } else {
            var today = new Date();
            initial = d2j(g2d(today.getFullYear(), today.getMonth() + 1, today.getDate()));
        }

        var nowJ = d2j(g2d(new Date().getFullYear(), new Date().getMonth() + 1, new Date().getDate()));
        var minYear = Math.min(nowJ.jy - 6, initial.jy);
        var maxYear = Math.max(nowJ.jy + 1, initial.jy);

        function fillYears() {
            yearSel.innerHTML = '';
            for (var y = maxYear; y >= minYear; y--) {
                addOption(yearSel, y, faDigits(y));
            }
        }

        function fillMonths() {
            monthSel.innerHTML = '';
            for (var m = 1; m <= 12; m++) {
                addOption(monthSel, m, jalaliMonths[m - 1]);
            }
        }

        function fillDays() {
            var previous = parseInt(daySel.value, 10) || initial.jd;
            var length = jalaliMonthLength(parseInt(yearSel.value, 10), parseInt(monthSel.value, 10));
            daySel.innerHTML = '';
            for (var d = 1; d <= length; d++) {
                addOption(daySel, d, faDigits(d));
            }
            daySel.value = String(Math.min(previous, length));
        }

        function sync() {
            var g = d2g(j2d(parseInt(yearSel.value, 10), parseInt(monthSel.value, 10), parseInt(daySel.value, 10)));
            hidden.value = g.gy + '-' + ('0' + g.gm).slice(-2) + '-' + ('0' + g.gd).slice(-2);
            // Re-run client validation so the required error clears immediately.
            if (window.jQuery && hidden.form) {
                try { jQuery(hidden).valid(); } catch (e) { /* noop */ }
            }
        }

        fillYears();
        yearSel.value = String(initial.jy);
        fillMonths();
        monthSel.value = String(initial.jm);
        fillDays();
        daySel.value = String(Math.min(initial.jd, daySel.options.length));
        sync();

        yearSel.addEventListener('change', function () { fillDays(); sync(); });
        monthSel.addEventListener('change', function () { fillDays(); sync(); });
        daySel.addEventListener('change', sync);
    }

    document.querySelectorAll('[data-jalali-for]').forEach(initJalaliPicker);

    // ------------------------------------------------------------------
    // Bootstrap tooltips for icon-only action buttons
    // ------------------------------------------------------------------
    document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(function (el) {
        try { new bootstrap.Tooltip(el); } catch (e) { /* noop */ }
    });

    // ------------------------------------------------------------------
    // Notifications: polling, mark read, mark all read
    // ------------------------------------------------------------------
    var badge = document.getElementById('notificationBadge');
    var isAuthed = document.body.getAttribute('data-auth') === 'true';

    function updateBadge(count) {
        if (!badge) { return; }
        badge.textContent = count > 99 ? '+۹۹' : faDigits(count);
        badge.classList.toggle('d-none', count === 0);
    }

    if (isAuthed && badge) {
        var poll = function () {
            fetch('/Notifications/Count', { headers: { 'X-Requested-With': 'XMLHttpRequest' } })
                .then(function (response) { return response.ok ? response.json() : null; })
                .then(function (data) { if (data && typeof data.count === 'number') { updateBadge(data.count); } })
                .catch(function () { /* offline is fine */ });
        };
        setInterval(poll, 45000);
    }

    function post(url) {
        return fetch(url, {
            method: 'POST',
            headers: {
                'X-Requested-With': 'XMLHttpRequest',
                'RequestVerificationToken': csrfToken || ''
            }
        }).then(function (response) {
            if (!response.ok) { throw new Error('Request failed'); }
            return response.json();
        });
    }

    document.querySelectorAll('.mark-read-btn').forEach(function (button) {
        button.addEventListener('click', function () {
            var id = button.getAttribute('data-notification-id');
            post('/Notifications/MarkRead?id=' + encodeURIComponent(id))
                .then(function () {
                    var row = button.closest('.notification-item, .notification-row');
                    if (row) { row.classList.remove('unread'); }
                    button.remove();
                    var current = parseInt((badge?.textContent || '0').replace(/[۰-۹]/g, function (d) { return '۰۱۲۳۴۵۶۷۸۹'.indexOf(d); }), 10) || 0;
                    updateBadge(Math.max(0, current - 1));
                })
                .catch(function () { window.location.href = '/Notifications'; });
        });
    });

    var markAllBtn = document.getElementById('markAllReadBtn');
    if (markAllBtn) {
        markAllBtn.addEventListener('click', function () {
            post('/Notifications/MarkAllRead')
                .then(function () {
                    document.querySelectorAll('.notification-item.unread, .notification-row.unread')
                        .forEach(function (row) { row.classList.remove('unread'); });
                    document.querySelectorAll('.mark-read-btn').forEach(function (button) { button.remove(); });
                    markAllBtn.remove();
                    updateBadge(0);
                })
                .catch(function () { window.location.href = '/Notifications'; });
        });
    }

    // ------------------------------------------------------------------
    // Misc: auto-dismiss alerts, close mobile nav after navigation
    // ------------------------------------------------------------------
    document.querySelectorAll('.alert:not(.alert-permanent)').forEach(function (alertEl) {
        setTimeout(function () {
            alertEl.classList.add('fade');
            setTimeout(function () { alertEl.remove(); }, 400);
        }, 6000);
    });

    document.querySelectorAll('#mainNav .nav-link').forEach(function (link) {
        link.addEventListener('click', function () {
            var collapse = document.getElementById('mainNav');
            if (collapse?.classList.contains('show')) {
                bootstrap.Collapse.getOrCreateInstance(collapse).hide();
            }
        });
    });

    // Active nav highlighting based on the current path.
    var currentPath = window.location.pathname.toLowerCase();
    document.querySelectorAll('.navbar .nav-link').forEach(function (link) {
        var href = link.getAttribute('href') || '';
        if (href === '/' && (currentPath === '/' || currentPath === '/home/index')) {
            link.classList.add('active');
        } else if (href !== '/' && href.length > 1 && currentPath.indexOf(href.toLowerCase()) === 0) {
            link.classList.add('active');
        }
    });
})();
