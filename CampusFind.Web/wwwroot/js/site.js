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
