$(document).ready(function () {
    $('#sidebarCollapse').on('click', function () {
        $('#sidebar').toggleClass('collapsed');
        $('#content').toggleClass('sidebar-collapsed');
    });

    // Set active menu item
    var currentPath = window.location.pathname;
    $('.sidebar .nav-link').each(function () {
        var linkPath = $(this).attr('href');
        if (linkPath && (currentPath === linkPath || currentPath.startsWith(linkPath + '/'))) {
            $(this).addClass('active');
            // If it's in a dropdown, expand the dropdown
            var parentDropdown = $(this).closest('.collapse');
            if (parentDropdown.length) {
                parentDropdown.addClass('show');
                parentDropdown.prev('.dropdown-toggle').attr('aria-expanded', 'true');
            }
        }
    });

    // Bootstrap collapse için event delegation
    $(document).on('click', '.dropdown-toggle', function(e) {
        var target = $(this).attr('href');
        if (target && target.startsWith('#')) {
            // Bootstrap collapse zaten çalışıyor, sadece aria-expanded'ı güncelle
            var isExpanded = $(this).attr('aria-expanded') === 'true';
            $(this).attr('aria-expanded', !isExpanded);
        }
    });

    // Dark Mode Toggle
    const darkModeToggle = document.getElementById('darkModeToggle');
    if (darkModeToggle) {
        const darkModeIcon = document.getElementById('darkModeIcon');
        const html = document.documentElement;

        // LocalStorage'dan tema tercihini yükle
        const savedTheme = localStorage.getItem('theme') || 'light';
        if (savedTheme === 'dark') {
            html.setAttribute('data-theme', 'dark');
            if (darkModeIcon) {
                darkModeIcon.classList.remove('bi-moon-stars');
                darkModeIcon.classList.add('bi-sun');
            }
        } else {
            html.setAttribute('data-theme', 'light');
            if (darkModeIcon) {
                darkModeIcon.classList.remove('bi-sun');
                darkModeIcon.classList.add('bi-moon-stars');
            }
        }

        // Tema değiştirme
        darkModeToggle.addEventListener('click', function () {
            const currentTheme = html.getAttribute('data-theme');
            const newTheme = currentTheme === 'dark' ? 'light' : 'dark';
            
            html.setAttribute('data-theme', newTheme);
            localStorage.setItem('theme', newTheme);

            // İkon değiştir
            if (darkModeIcon) {
                if (newTheme === 'dark') {
                    darkModeIcon.classList.remove('bi-moon-stars');
                    darkModeIcon.classList.add('bi-sun');
                } else {
                    darkModeIcon.classList.remove('bi-sun');
                    darkModeIcon.classList.add('bi-moon-stars');
                }
            }

            // Chart.js grafiklerini yeniden çiz (dark mode için)
            if (typeof Chart !== 'undefined') {
                Chart.defaults.color = newTheme === 'dark' ? '#e0e0e0' : '#666';
                Chart.defaults.borderColor = newTheme === 'dark' ? '#444' : '#dee2e6';
                // Tüm chart instance'larını güncelle
                Chart.helpers.each(Chart.instances, function(instance) {
                    instance.update('none');
                });
            }
        });
    }

    // Toast Notification System
    function showToast(message, type = 'success') {
        const toastContainer = document.getElementById('toastContainer');
        if (!toastContainer) return;

        const toastId = 'toast-' + Date.now();
        const icons = {
            success: 'bi-check-circle-fill',
            error: 'bi-exclamation-triangle-fill',
            warning: 'bi-exclamation-circle-fill',
            info: 'bi-info-circle-fill'
        };

        const toastHtml = `
            <div id="${toastId}" class="toast toast-${type}" role="alert" aria-live="assertive" aria-atomic="true" data-bs-autohide="true" data-bs-delay="5000">
                <div class="toast-header">
                    <i class="bi ${icons[type] || icons.success} me-2"></i>
                    <strong class="me-auto">${type === 'success' ? 'Başarılı' : type === 'error' ? 'Hata' : type === 'warning' ? 'Uyarı' : 'Bilgi'}</strong>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="toast" aria-label="Close"></button>
                </div>
                <div class="toast-body">
                    ${message}
                </div>
            </div>
        `;

        toastContainer.insertAdjacentHTML('beforeend', toastHtml);
        const toastElement = document.getElementById(toastId);
        const toast = new bootstrap.Toast(toastElement);
        toast.show();

        // Toast kapandığında DOM'dan kaldır
        toastElement.addEventListener('hidden.bs.toast', function() {
            toastElement.remove();
        });
    }

    // Modal göster (ekranın ortasında)
    function showModal(message, title = 'Bilgilendirme', type = 'info') {
        const modal = document.getElementById('infoModal');
        const modalBody = document.getElementById('infoModalBody');
        const modalLabel = document.getElementById('infoModalLabel');
        
        if (!modal || !modalBody || !modalLabel) return;

        // İkon ve renk ayarları
        const icons = {
            info: { icon: 'bi-info-circle-fill', color: 'text-primary' },
            warning: { icon: 'bi-exclamation-triangle-fill', color: 'text-warning' },
            error: { icon: 'bi-exclamation-circle-fill', color: 'text-danger' },
            success: { icon: 'bi-check-circle-fill', color: 'text-success' }
        };

        const iconConfig = icons[type] || icons.info;

        // Modal başlığını güncelle
        modalLabel.innerHTML = `<i class="bi ${iconConfig.icon} ${iconConfig.color} me-2"></i>${title}`;
        
        // Modal içeriğini güncelle
        modalBody.innerHTML = `<p class="mb-0">${message}</p>`;

        // Bootstrap modal'ı göster
        const bsModal = new bootstrap.Modal(modal);
        bsModal.show();
    }

    // TempData mesajlarını toast veya modal'a dönüştür
    if (window.tempDataMessages) {
        if (window.tempDataMessages.success) {
            showToast(window.tempDataMessages.success, 'success');
        }
        if (window.tempDataMessages.error) {
            // Hata mesajlarını modal olarak göster (daha dikkat çekici)
            showModal(window.tempDataMessages.error, 'Hata', 'error');
        }
        if (window.tempDataMessages.warning) {
            showToast(window.tempDataMessages.warning, 'warning');
        }
        if (window.tempDataMessages.info) {
            // Info mesajlarını (özellikle okul seçimi gibi önemli olanlar) modal olarak göster
            const infoMessage = window.tempDataMessages.info;
            if (infoMessage.includes('okul seç') || infoMessage.includes('Okul seç') || infoMessage.includes('okul seçin') || infoMessage.includes('Okul seçin')) {
                showModal(infoMessage, 'Okul Seçimi Gerekli', 'warning');
            } else {
                showModal(infoMessage, 'Bilgilendirme', 'info');
            }
        }
    }

    // Loading Spinner Functions
    function showLoading(message = 'Yükleniyor...') {
        const spinner = document.getElementById('loadingSpinner');
        if (spinner) {
            const messageElement = spinner.querySelector('p');
            if (messageElement) {
                messageElement.textContent = message;
            }
            spinner.style.display = 'flex';
        }
    }

    function hideLoading() {
        const spinner = document.getElementById('loadingSpinner');
        if (spinner) {
            spinner.style.display = 'none';
        }
    }

    // Sayfa yüklendiğinde spinner'ı gizle (eğer açıksa)
    window.addEventListener('load', function() {
        hideLoading();
    });

    // Form gönderiminde spinner göster
    document.addEventListener('submit', function(e) {
        const form = e.target;
        if (form.tagName === 'FORM' && !form.classList.contains('no-spinner')) {
            showLoading('İşlem yapılıyor...');
            
            // Form gönderiminden sonra spinner'ı gizle (timeout ile güvenlik)
            setTimeout(function() {
                hideLoading();
            }, 30000); // 30 saniye sonra otomatik gizle
        }
    });

    // AJAX isteklerinde spinner
    $(document).ajaxStart(function() {
        showLoading('İşlem yapılıyor...');
    }).ajaxStop(function() {
        hideLoading();
    });

    // Global fonksiyonlar
    window.showToast = showToast;
    window.showModal = showModal;
    window.showLoading = showLoading;
    window.hideLoading = hideLoading;

    // SignalR Bildirim Sistemi
    let notificationConnection = null;
    let notificationCount = 0;

    function initNotificationHub() {
        const kullaniciId = window.currentUserId;
        if (!kullaniciId) {
            console.warn("SignalR: Kullanıcı ID bulunamadı");
            return;
        }

        // SignalR bağlantısı oluştur
        notificationConnection = new signalR.HubConnectionBuilder()
            .withUrl("/notificationHub")
            .build();

        // Bağlantı kurulduğunda
        notificationConnection.start().then(function () {
            console.log("SignalR bağlantısı kuruldu");
            // Kullanıcı grubuna katıl
            if (kullaniciId && kullaniciId.toString().trim() !== '') {
                notificationConnection.invoke("JoinUserGroup", kullaniciId.toString()).catch(function (err) {
                    console.error("Grup katılımı hatası:", err);
                    // Hata olsa bile devam et, kritik değil
                });
            } else {
                console.warn("SignalR: Geçersiz kullanıcı ID");
            }
        }).catch(function (err) {
            console.error("SignalR bağlantı hatası:", err);
        });

        // Yeni bildirim geldiğinde
        notificationConnection.on("ReceiveNotification", function (notification) {
            notificationCount++;
            updateNotificationBadge();
            loadNotifications(5); // Son 5 bildirimi göster
            showToast(notification.mesaj, notification.tip || 'info');
        });

        // Bildirim sayısı güncellendiğinde
        notificationConnection.on("UpdateNotificationCount", function (count) {
            notificationCount = count;
            updateNotificationBadge();
        });
    }

    function updateNotificationBadge() {
        const badge = document.getElementById('notificationBadge');
        const countSpan = document.getElementById('notificationCount');
        const markAllReadBtn = document.getElementById('markAllReadBtn');

        if (notificationCount > 0) {
            badge.style.display = 'block';
            countSpan.textContent = notificationCount;
            if (markAllReadBtn) markAllReadBtn.style.display = 'block';
        } else {
            badge.style.display = 'none';
            if (markAllReadBtn) markAllReadBtn.style.display = 'none';
        }
    }

    function loadNotifications(count) {
        $.ajax({
            url: '/Bildirim/GetNotifications',
            method: 'GET',
            data: { count: count },
            success: function (notifications) {
                renderNotifications(notifications);
                // Okunmamış sayısını güncelle
                $.ajax({
                    url: '/Bildirim/GetUnreadCount',
                    method: 'GET',
                    success: function (data) {
                        notificationCount = data.count;
                        updateNotificationBadge();
                    }
                });
            }
        });
    }

    function renderNotifications(notifications) {
        const list = document.getElementById('notificationList');
        if (!list) return;

        if (!notifications || notifications.length === 0) {
            list.innerHTML = `
                <div class="text-center text-muted p-3">
                    <i class="bi bi-inbox fs-1 d-block mb-2"></i>
                    <small>Bildirim yok</small>
                </div>
            `;
            return;
        }

        const icons = {
            'Bilgi': 'bi-info-circle text-info',
            'Uyarı': 'bi-exclamation-triangle text-warning',
            'Başarı': 'bi-check-circle text-success',
            'Hata': 'bi-x-circle text-danger',
            'Başvuru': 'bi-file-earmark-text text-primary'
        };

        list.innerHTML = notifications.map(notif => `
            <li class="notification-item ${!notif.okunduMu ? 'bg-light' : ''}" data-id="${notif.id}">
                <a href="${notif.link || '#'}" class="dropdown-item ${!notif.okunduMu ? 'fw-semibold' : ''}" 
                   onclick="markNotificationAsRead(${notif.id}, event)">
                    <div class="d-flex align-items-start">
                        <i class="bi ${icons[notif.tip] || icons['Bilgi']} me-2 fs-5"></i>
                        <div class="flex-grow-1">
                            <div class="d-flex justify-content-between align-items-start mb-1">
                                <div class="fw-semibold">${notif.baslik}</div>
                                ${!notif.okunduMu ? '<span class="badge bg-primary rounded-pill">Yeni</span>' : ''}
                            </div>
                            <div class="small text-muted">${notif.mesaj}</div>
                            <div class="small text-muted mt-1">${notif.tarih}</div>
                        </div>
                    </div>
                </a>
            </li>
        `).join('');
    }

    window.markNotificationAsRead = function(id, event) {
        // Link varsa ve geçerli bir link ise (#'den farklı), sayfa yönlendirmesine izin ver
        const linkElement = event && event.target ? event.target.closest('a') : null;
        const href = linkElement ? linkElement.getAttribute('href') : null;
        
        // Sadece link yoksa veya # ise preventDefault yap
        if (!href || href === '#' || href === 'javascript:void(0)') {
            if (event) {
                event.preventDefault();
            }
        }
        
        // Bildirimi okundu işaretle (asenkron - sayfa yönlendirmesini engellemez)
        $.ajax({
            url: '/Bildirim/MarkAsRead',
            method: 'POST',
            data: { id: id },
            success: function () {
                notificationCount = Math.max(0, notificationCount - 1);
                updateNotificationBadge();
                // Dropdown açıksa bildirimleri yenile
                const dropdown = document.getElementById('notificationDropdown');
                if (dropdown && dropdown.classList.contains('show')) {
                    loadNotifications(10);
                }
            },
            error: function() {
                console.error('Bildirim okundu işaretlenirken hata oluştu');
            }
        });
    };

    // Bildirim dropdown açıldığında bildirimleri yükle
    $('#notificationDropdown').on('show.bs.dropdown', function () {
        loadNotifications(10);
    });

    // Tümünü okundu işaretle
    $('#markAllReadBtn').on('click', function (e) {
        e.preventDefault();
        e.stopPropagation();
        $.ajax({
            url: '/Bildirim/MarkAllAsRead',
            method: 'POST',
            success: function () {
                notificationCount = 0;
                updateNotificationBadge();
                loadNotifications(10);
                showToast('Tüm bildirimler okundu olarak işaretlendi', 'success');
            }
        });
    });

    // Sayfa yüklendiğinde bildirim sistemini başlat
    $(document).ready(function() {
        // İlk yüklemede okunmamış sayısını al (SignalR'dan bağımsız)
        function loadInitialNotificationCount() {
            $.ajax({
                url: '/Bildirim/GetUnreadCount',
                method: 'GET',
                success: function (data) {
                    if (data && typeof data.count !== 'undefined') {
                        notificationCount = data.count;
                        updateNotificationBadge();
                    }
                },
                error: function() {
                    console.error('Bildirim sayısı yüklenirken hata oluştu');
                }
            });
        }
        
        // İlk yüklemede bildirim sayısını çek
        loadInitialNotificationCount();
        
        // SignalR bağlantısını başlat
        if (typeof signalR !== 'undefined') {
            initNotificationHub();
        } else {
            console.warn('SignalR yüklenemedi, bildirimler gerçek zamanlı güncellenmeyecek');
            // SignalR yoksa periyodik olarak bildirim sayısını güncelle (her 30 saniyede bir)
            setInterval(function() {
                loadInitialNotificationCount();
            }, 30000);
        }
    });

    // Klavye Kısayolları
    document.addEventListener('keydown', function(e) {
        // Ctrl+K veya Cmd+K: Arama (genel arama modal'ı aç)
        if ((e.ctrlKey || e.metaKey) && e.key === 'k') {
            e.preventDefault();
            // Arama modal'ı varsa aç
            const searchModal = document.getElementById('searchModal');
            if (searchModal) {
                const bsModal = new bootstrap.Modal(searchModal);
                bsModal.show();
                const searchInput = searchModal.querySelector('input[type="search"]');
                if (searchInput) searchInput.focus();
            }
        }

        // Ctrl+S veya Cmd+S: Form kaydet (form içindeyse)
        if ((e.ctrlKey || e.metaKey) && e.key === 's') {
            const activeForm = document.querySelector('form:not([data-no-shortcut])');
            if (activeForm && !e.target.matches('input, textarea, select')) {
                e.preventDefault();
                const submitBtn = activeForm.querySelector('button[type="submit"]');
                if (submitBtn && !submitBtn.disabled) {
                    submitBtn.click();
                }
            }
        }

        // ESC: Modal kapat
        if (e.key === 'Escape') {
            const openModal = document.querySelector('.modal.show');
            if (openModal) {
                const bsModal = bootstrap.Modal.getInstance(openModal);
                if (bsModal) bsModal.hide();
            }
        }

        // Ctrl+P veya Cmd+P: Yazdır (print-friendly sayfa)
        if ((e.ctrlKey || e.metaKey) && e.key === 'p') {
            // Print CSS zaten eklendi, normal print davranışı çalışacak
        }

        // Ctrl+/ veya Cmd+/: Kısayolları göster
        if ((e.ctrlKey || e.metaKey) && e.key === '/') {
            e.preventDefault();
            showKeyboardShortcuts();
        }
    });

    // Kısayol yardımı göster
    function showKeyboardShortcuts() {
        const shortcuts = [
            { key: 'Ctrl+K / Cmd+K', desc: 'Arama' },
            { key: 'Ctrl+S / Cmd+S', desc: 'Formu Kaydet' },
            { key: 'ESC', desc: 'Modal Kapat' },
            { key: 'Ctrl+P / Cmd+P', desc: 'Yazdır' },
            { key: 'Ctrl+/ / Cmd+/', desc: 'Kısayolları Göster' }
        ];

        let html = '<div class="list-group">';
        shortcuts.forEach(s => {
            html += `<div class="list-group-item d-flex justify-content-between align-items-center">
                <span>${s.desc}</span>
                <kbd class="bg-dark text-white">${s.key}</kbd>
            </div>`;
        });
        html += '</div>';

        // Toast olarak göster
        showToast(html, 'info', 5000);
    }

    // Global arama fonksiyonu (isteğe bağlı - gelecekte eklenebilir)
    window.showSearch = function() {
        // Arama modal'ı oluştur ve göster
        if (!document.getElementById('searchModal')) {
            const modal = document.createElement('div');
            modal.id = 'searchModal';
            modal.className = 'modal fade';
            modal.innerHTML = `
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title">Arama</h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                        </div>
                        <div class="modal-body">
                            <input type="search" class="form-control" placeholder="Ara...">
                            <small class="text-muted">Arama özelliği yakında eklenecek</small>
                        </div>
                    </div>
                </div>
            `;
            document.body.appendChild(modal);
        }
        const bsModal = new bootstrap.Modal(document.getElementById('searchModal'));
        bsModal.show();
    };

    // ============================================
    // LOADING STATES & FEEDBACK FUNCTIONS
    // ============================================

    /**
     * Button'a loading state ekler
     * @param {HTMLElement} button - Loading state eklenecek buton
     * @param {string} text - Loading sırasında gösterilecek text (opsiyonel)
     */
    window.setButtonLoading = function(button, text) {
        if (!button) return;
        
        const originalText = button.innerHTML;
        button.setAttribute('data-original-html', originalText);
        button.disabled = true;
        button.classList.add('btn-loading');
        
        const spinner = '<span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>';
        const loadingText = text || button.textContent.trim() || 'Yükleniyor...';
        
        button.innerHTML = spinner + loadingText;
    };

    /**
     * Button'dan loading state'i kaldırır
     * @param {HTMLElement} button - Loading state kaldırılacak buton
     */
    window.removeButtonLoading = function(button) {
        if (!button) return;
        
        const originalHtml = button.getAttribute('data-original-html');
        if (originalHtml) {
            button.innerHTML = originalHtml;
            button.removeAttribute('data-original-html');
        }
        
        button.disabled = false;
        button.classList.remove('btn-loading');
    };

    /**
     * Form'a loading overlay ekler
     * @param {HTMLElement} form - Loading overlay eklenecek form
     */
    window.setFormLoading = function(form) {
        if (!form) return;
        
        if (form.querySelector('.form-loading-overlay')) return; // Zaten var
        
        const overlay = document.createElement('div');
        overlay.className = 'form-loading-overlay';
        overlay.innerHTML = `
            <div class="text-center">
                <div class="spinner-border text-primary" role="status">
                    <span class="visually-hidden">Yükleniyor...</span>
                </div>
                <p class="mt-2 mb-0">İşlem yapılıyor...</p>
            </div>
        `;
        
        form.style.position = 'relative';
        form.appendChild(overlay);
    };

    /**
     * Form'dan loading overlay'i kaldırır
     * @param {HTMLElement} form - Loading overlay kaldırılacak form
     */
    window.removeFormLoading = function(form) {
        if (!form) return;
        
        const overlay = form.querySelector('.form-loading-overlay');
        if (overlay) {
            overlay.remove();
        }
    };

    /**
     * AJAX progress bar gösterir
     */
    window.showAjaxProgress = function() {
        let container = document.getElementById('ajax-progress-container');
        if (!container) {
            container = document.createElement('div');
            container.id = 'ajax-progress-container';
            container.className = 'ajax-progress-container';
            container.innerHTML = '<div class="ajax-progress-bar"></div>';
            document.body.appendChild(container);
        }
        
        const bar = container.querySelector('.ajax-progress-bar');
        bar.style.width = '30%';
        bar.classList.remove('success', 'error');
    };

    /**
     * AJAX progress bar'ı tamamlar
     * @param {boolean} success - İşlem başarılı mı?
     */
    window.completeAjaxProgress = function(success = true) {
        const container = document.getElementById('ajax-progress-container');
        if (!container) return;
        
        const bar = container.querySelector('.ajax-progress-bar');
        bar.style.width = '100%';
        
        if (success) {
            bar.classList.add('success');
        } else {
            bar.classList.add('error');
        }
        
        setTimeout(() => {
            bar.style.width = '0%';
            setTimeout(() => {
                bar.classList.remove('success', 'error');
            }, 300);
        }, 500);
    };

    /**
     * Sayfa loading overlay gösterir
     * @param {string} message - Gösterilecek mesaj
     */
    window.showPageLoading = function(message = 'Yükleniyor...') {
        let overlay = document.getElementById('page-loading-overlay');
        if (!overlay) {
            overlay = document.createElement('div');
            overlay.id = 'page-loading-overlay';
            overlay.className = 'page-loading-overlay';
            document.body.appendChild(overlay);
        }
        
        overlay.innerHTML = `
            <div class="page-loading-spinner"></div>
            <div class="page-loading-text">${message}</div>
        `;
        overlay.style.display = 'flex';
    };

    /**
     * Sayfa loading overlay'i gizler
     */
    window.hidePageLoading = function() {
        const overlay = document.getElementById('page-loading-overlay');
        if (overlay) {
            overlay.style.display = 'none';
        }
    };

    /**
     * Skeleton loader oluşturur
     * @param {string} type - Skeleton tipi (text, title, avatar, button, table-row, card)
     * @param {object} options - Ek seçenekler
     */
    window.createSkeleton = function(type, options = {}) {
        const classes = {
            text: 'skeleton skeleton-text',
            title: 'skeleton skeleton-title',
            avatar: 'skeleton skeleton-avatar',
            button: 'skeleton skeleton-button',
            'table-row': 'skeleton skeleton-table-row',
            card: 'skeleton skeleton-card'
        };
        
        const element = document.createElement('div');
        element.className = classes[type] || classes.text;
        
        if (options.width) {
            element.style.width = options.width;
        }
        if (options.height) {
            element.style.height = options.height;
        }
        if (options.className) {
            element.className += ' ' + options.className;
        }
        
        return element;
    };

    /**
     * Tablo için skeleton loader oluşturur
     * @param {number} rowCount - Satır sayısı
     * @param {number} colCount - Sütun sayısı
     */
    window.createTableSkeleton = function(rowCount = 5, colCount = 5) {
        const table = document.createElement('table');
        table.className = 'table table-skeleton';
        
        // Header
        const thead = document.createElement('thead');
        const headerRow = document.createElement('tr');
        for (let i = 0; i < colCount; i++) {
            const th = document.createElement('th');
            th.className = 'skeleton skeleton-text';
            headerRow.appendChild(th);
        }
        thead.appendChild(headerRow);
        table.appendChild(thead);
        
        // Body
        const tbody = document.createElement('tbody');
        for (let i = 0; i < rowCount; i++) {
            const tr = document.createElement('tr');
            for (let j = 0; j < colCount; j++) {
                const td = document.createElement('td');
                td.className = 'skeleton skeleton-text';
                tr.appendChild(td);
            }
            tbody.appendChild(tr);
        }
        table.appendChild(tbody);
        
        return table;
    };

    // Tüm form submit'lerde otomatik loading state
    $(document).on('submit', 'form', function(e) {
        const form = this;
        const submitBtn = form.querySelector('button[type="submit"]');
        
        if (submitBtn && !submitBtn.hasAttribute('data-no-loading')) {
            setButtonLoading(submitBtn);
            setFormLoading(form);
        }
    });

    // AJAX istekleri için progress bar
    let activeAjaxRequests = 0;
    
    $(document).ajaxStart(function() {
        activeAjaxRequests++;
        if (activeAjaxRequests === 1) {
            showAjaxProgress();
        }
    });
    
    $(document).ajaxComplete(function(event, xhr) {
        activeAjaxRequests--;
        if (activeAjaxRequests <= 0) {
            activeAjaxRequests = 0;
            const isSuccess = xhr.status >= 200 && xhr.status < 300;
            completeAjaxProgress(isSuccess);
        }
    });
    
    $(document).ajaxError(function(event, xhr) {
        activeAjaxRequests--;
        if (activeAjaxRequests <= 0) {
            activeAjaxRequests = 0;
            completeAjaxProgress(false);
        }
    });

    // ============================================
    // CONFIRMATION DIALOG SYSTEM
    // ============================================

    /**
     * Genel onay modalı gösterir
     * @param {object} options - Modal seçenekleri
     * @param {string} options.title - Modal başlığı
     * @param {string} options.message - Modal mesajı
     * @param {string} options.type - Modal tipi (danger, warning, info, success)
     * @param {string} options.confirmText - Onay butonu metni
     * @param {string} options.cancelText - İptal butonu metni
     * @param {function} options.onConfirm - Onay callback'i
     * @param {function} options.onCancel - İptal callback'i
     * @param {string} options.icon - İkon class'ı (opsiyonel)
     * @param {boolean} options.showInput - Input göster (opsiyonel)
     * @param {string} options.inputLabel - Input label (opsiyonel)
     * @param {string} options.inputPlaceholder - Input placeholder (opsiyonel)
     * @param {boolean} options.inputRequired - Input zorunlu mu (opsiyonel)
     * @param {string} options.inputName - Input name (opsiyonel)
     */
    window.showConfirmDialog = function(options) {
        const defaultOptions = {
            title: 'Onay',
            message: 'Bu işlemi yapmak istediğinize emin misiniz?',
            type: 'warning',
            confirmText: 'Onayla',
            cancelText: 'İptal',
            onConfirm: null,
            onCancel: null,
            icon: 'bi-exclamation-triangle',
            showInput: false,
            inputLabel: '',
            inputPlaceholder: '',
            inputRequired: false,
            inputName: 'inputValue'
        };

        const config = { ...defaultOptions, ...options };

        // Mevcut modal'ı kaldır
        const existingModal = document.getElementById('globalConfirmModal');
        if (existingModal) {
            existingModal.remove();
        }

        // Modal HTML oluştur
        const modalHtml = `
            <div class="modal fade" id="globalConfirmModal" tabindex="-1" aria-labelledby="globalConfirmModalLabel" aria-hidden="true" style="z-index: 1150 !important;">
                <div class="modal-dialog modal-dialog-centered" style="z-index: 1151 !important; position: relative; pointer-events: auto !important;">
                    <div class="modal-content" style="z-index: 1152 !important; position: relative; pointer-events: auto !important;">
                        <div class="modal-header bg-${config.type === 'danger' ? 'danger' : config.type === 'warning' ? 'warning' : config.type === 'info' ? 'info' : 'primary'} text-white">
                            <h5 class="modal-title" id="globalConfirmModalLabel">
                                <i class="bi ${config.icon} me-2"></i>${config.title}
                            </h5>
                            <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <p>${config.message}</p>
                            ${config.showInput ? `
                                <div class="mb-3">
                                    <label for="confirmInput" class="form-label">${config.inputLabel} ${config.inputRequired ? '<span class="text-danger">*</span>' : ''}</label>
                                    <textarea name="${config.inputName}" id="confirmInput" class="form-control" rows="3" placeholder="${config.inputPlaceholder}" ${config.inputRequired ? 'required' : ''}></textarea>
                                    ${config.inputRequired ? '<small class="form-text text-muted">Bu alan zorunludur.</small>' : ''}
                                </div>
                            ` : ''}
                            ${config.type === 'danger' ? '<p class="text-danger mb-0"><small><i class="bi bi-info-circle me-1"></i>Bu işlem geri alınamaz!</small></p>' : ''}
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal" id="cancelConfirmBtn">
                                <i class="bi bi-x-circle me-2"></i>${config.cancelText}
                            </button>
                            <button type="button" class="btn btn-${config.type === 'danger' ? 'danger' : config.type === 'warning' ? 'warning' : config.type === 'info' ? 'info' : 'primary'}" id="confirmBtn">
                                <i class="bi bi-check-circle me-2"></i>${config.confirmText}
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        `;

        // Modal'ı DOM'a ekle
        document.body.insertAdjacentHTML('beforeend', modalHtml);

        // Modal instance oluştur
        const modalElement = document.getElementById('globalConfirmModal');
        
        // Modal gösterilmeden önce z-index ve pointer-events ayarlarını yap
        modalElement.style.zIndex = '1150';
        modalElement.style.pointerEvents = 'auto';
        
        const modalDialog = modalElement.querySelector('.modal-dialog');
        if (modalDialog) {
            // ÖNEMLİ: Bootstrap default olarak modal-dialog'a pointer-events: none veriyor, bunu override etmeliyiz
            modalDialog.style.zIndex = '1151';
            modalDialog.style.pointerEvents = 'auto'; // Bu çok önemli!
            modalDialog.style.position = 'relative';
        }
        
        const modalContent = modalElement.querySelector('.modal-content');
        if (modalContent) {
            modalContent.style.zIndex = '1152';
            modalContent.style.pointerEvents = 'auto';
            modalContent.style.position = 'relative';
        }
        
        const modal = new bootstrap.Modal(modalElement, {
            backdrop: true,
            keyboard: true,
            focus: true
        });
        
        // Onay butonu event listener - direkt buton üzerine ekle
        const confirmBtn = document.getElementById('confirmBtn');
        if (confirmBtn) {
            // Önceki event listener'ları temizle
            const newConfirmBtn = confirmBtn.cloneNode(true);
            confirmBtn.parentNode.replaceChild(newConfirmBtn, confirmBtn);
            
            newConfirmBtn.addEventListener('click', function(e) {
                e.preventDefault();
                e.stopPropagation();
                e.stopImmediatePropagation();
                
                // Input kontrolü
                if (config.showInput && config.inputRequired) {
                    const input = document.getElementById('confirmInput');
                    if (!input || !input.value.trim()) {
                        if (input) {
                            input.classList.add('is-invalid');
                            input.focus();
                        }
                        return;
                    }
                }

                // Loading state
                setButtonLoading(newConfirmBtn, 'İşleniyor...');
                newConfirmBtn.disabled = true;
                const cancelBtn = document.getElementById('cancelConfirmBtn');
                if (cancelBtn) {
                    cancelBtn.disabled = true;
                }

                // Callback çağır
                if (config.onConfirm) {
                    const inputValue = config.showInput ? (document.getElementById('confirmInput')?.value || null) : null;
                    config.onConfirm(inputValue);
                }

                // Modal'ı kapat
                modal.hide();
            });
        }

        // İptal butonu event listener - direkt buton üzerine ekle
        const cancelBtn = document.getElementById('cancelConfirmBtn');
        if (cancelBtn) {
            // Önceki event listener'ları temizle
            const newCancelBtn = cancelBtn.cloneNode(true);
            cancelBtn.parentNode.replaceChild(newCancelBtn, cancelBtn);
            
            newCancelBtn.addEventListener('click', function(e) {
                e.preventDefault();
                e.stopPropagation();
                e.stopImmediatePropagation();
                if (config.onCancel) {
                    config.onCancel();
                }
            });
        }
        
        // Modal backdrop z-index ayarla ve butonların tıklanabilir olduğundan emin ol
        modalElement.addEventListener('shown.bs.modal', function() {
            // Tüm backdrop'ları bul ve z-index ayarla (modal içeriğinin altında olmalı)
            const backdrops = document.querySelectorAll('.modal-backdrop');
            backdrops.forEach((backdrop, index) => {
                backdrop.style.zIndex = (1140 + index).toString();
                backdrop.style.pointerEvents = 'auto';
            });
            
            // Modal'ın z-index'ini ayarla (backdrop'un üstünde olmalı)
            modalElement.style.zIndex = '1150';
            modalElement.style.pointerEvents = 'auto';
            
            // Modal dialog'un z-index'ini ayarla - ÖNEMLİ: pointer-events: auto olmalı
            const modalDialog = modalElement.querySelector('.modal-dialog');
            if (modalDialog) {
                modalDialog.style.zIndex = '1151';
                modalDialog.style.pointerEvents = 'auto'; // Bootstrap default'u override et
                modalDialog.style.position = 'relative';
            }
            
            // Modal içeriğinin z-index'ini ayarla
            const modalContent = modalElement.querySelector('.modal-content');
            if (modalContent) {
                modalContent.style.zIndex = '1152';
                modalContent.style.pointerEvents = 'auto';
                modalContent.style.position = 'relative';
            }
            
            // Modal footer'ın z-index'ini ayarla
            const modalFooter = modalElement.querySelector('.modal-footer');
            if (modalFooter) {
                modalFooter.style.pointerEvents = 'auto';
                modalFooter.style.position = 'relative';
                modalFooter.style.zIndex = '1153';
            }
            
            // Butonları tekrar bul ve tıklanabilir olduğundan emin ol
            const confirmBtnFinal = document.getElementById('confirmBtn');
            if (confirmBtnFinal) {
                confirmBtnFinal.disabled = false;
                confirmBtnFinal.style.pointerEvents = 'auto';
                confirmBtnFinal.style.cursor = 'pointer';
                confirmBtnFinal.style.position = 'relative';
                confirmBtnFinal.style.zIndex = '1154';
            }
            
            const cancelBtnFinal = document.getElementById('cancelConfirmBtn');
            if (cancelBtnFinal) {
                cancelBtnFinal.disabled = false;
                cancelBtnFinal.style.pointerEvents = 'auto';
                cancelBtnFinal.style.cursor = 'pointer';
                cancelBtnFinal.style.position = 'relative';
                cancelBtnFinal.style.zIndex = '1154';
            }
            
            // Ekstra güvenlik: setTimeout ile bir kez daha kontrol et
            setTimeout(function() {
                const confirmBtnCheck = document.getElementById('confirmBtn');
                const cancelBtnCheck = document.getElementById('cancelConfirmBtn');
                
                if (confirmBtnCheck) {
                    confirmBtnCheck.style.pointerEvents = 'auto';
                    confirmBtnCheck.style.cursor = 'pointer';
                }
                if (cancelBtnCheck) {
                    cancelBtnCheck.style.pointerEvents = 'auto';
                    cancelBtnCheck.style.cursor = 'pointer';
                }
                
                // Modal dialog'un pointer-events'ini tekrar kontrol et
                const dialogCheck = modalElement.querySelector('.modal-dialog');
                if (dialogCheck) {
                    dialogCheck.style.pointerEvents = 'auto';
                }
            }, 100);
        });

        // Modal kapandığında temizle
        modalElement.addEventListener('hidden.bs.modal', function() {
            modalElement.remove();
        });

        // Modal'ı göster
        modal.show();
    };

    /**
     * Silme onay modalı gösterir
     * @param {string} itemName - Silinecek öğe adı
     * @param {function} onConfirm - Onay callback'i
     * @param {string} itemType - Öğe tipi (opsiyonel)
     */
    window.showDeleteConfirm = function(itemName, onConfirm, itemType = 'öğe') {
        showConfirmDialog({
            title: `${itemType.charAt(0).toUpperCase() + itemType.slice(1)} Sil`,
            message: `"${itemName}" ${itemType}ini silmek istediğinize emin misiniz?`,
            type: 'danger',
            confirmText: 'Sil',
            cancelText: 'İptal',
            icon: 'bi-trash',
            onConfirm: onConfirm
        });
    };

    /**
     * Kritik işlem onay modalı gösterir (reddet, arşivle vb.)
     * @param {object} options - Modal seçenekleri
     */
    window.showCriticalActionConfirm = function(options) {
        const defaultOptions = {
            title: 'Kritik İşlem Onayı',
            message: 'Bu işlemi yapmak istediğinize emin misiniz?',
            type: 'warning',
            confirmText: 'Onayla',
            inputLabel: 'Açıklama',
            inputPlaceholder: 'İşlem açıklaması...',
            inputRequired: false,
            onConfirm: null
        };

        const config = { ...defaultOptions, ...options };
        config.showInput = true;

        showConfirmDialog(config);
    };

    // ============================================
    // OKUL SEÇİCİ SİSTEMİ
    // ============================================
    
    // Okul listesini yükle
    function loadOkullar() {
        const okulListesi = $('#okulListesi');
        if (!okulListesi.length) return;

        $.ajax({
            url: '/Home/GetOkullar',
            method: 'GET',
            success: function(okullar) {
                if (!okullar || okullar.length === 0) {
                    okulListesi.html(`
                        <div class="text-center text-muted p-3">
                            <i class="bi bi-inbox me-2"></i>
                            <small>Okul bulunamadı</small>
                        </div>
                    `);
                    return;
                }

                let html = '';
                okullar.forEach(function(okul) {
                    html += `
                        <li>
                            <a class="dropdown-item okul-sec-item" href="#" data-okul-id="${okul.okulId}">
                                <i class="bi bi-building me-2"></i>${okul.okulAdi}
                            </a>
                        </li>
                    `;
                });
                okulListesi.html(html);
            },
            error: function() {
                okulListesi.html(`
                    <div class="text-center text-danger p-3">
                        <i class="bi bi-exclamation-triangle me-2"></i>
                        <small>Okullar yüklenirken hata oluştu</small>
                    </div>
                `);
            }
        });
    }

    // Okul seçici dropdown açıldığında okulları yükle
    $('#okulSeciciDropdown').on('show.bs.dropdown', function() {
        loadOkullar();
    });

    // Okul seçildiğinde
    $(document).on('click', '.okul-sec-item', function(e) {
        e.preventDefault();
        const okulId = $(this).data('okul-id');
        const okulAdi = okulId === 0 ? 'Tüm Okullar' : $(this).clone().children('i').remove().end().text().trim();

        $.ajax({
            url: '/Home/SeciliOkuluKaydet',
            method: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ OkulId: okulId }),
            success: function(response) {
                if (response.success) {
                    // Response'dan okul adını al, yoksa mevcut adı kullan
                    const displayAdi = response.okulAdi || okulAdi;
                    $('#seciliOkulAdi').text(displayAdi);
                    // Dropdown'u kapat
                    const dropdown = bootstrap.Dropdown.getInstance($('#okulSeciciDropdown')[0]);
                    if (dropdown) {
                        dropdown.hide();
                    }
                    // Sayfayı yenile
                    window.location.reload();
                } else {
                    showToast(response.message || 'Okul seçilirken hata oluştu', 'error');
                }
            },
            error: function() {
                showToast('Okul seçilirken hata oluştu', 'error');
            }
        });
    });

    // Sayfa yüklendiğinde seçili okul adını güncelle
    $(document).ready(function() {
        const seciliOkulAdi = $('#seciliOkulAdi').data('okul-adi');
        if (seciliOkulAdi) {
            $('#seciliOkulAdi').text(seciliOkulAdi);
        }
    });
});

