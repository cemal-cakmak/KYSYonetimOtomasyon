// Dashboard Widget Yönetimi
class DashboardManager {
    constructor() {
        this.storageKey = 'dashboard_layout';
        this.widgets = [];
        this.init();
    }
    
    init() {
        this.loadLayout();
        this.setupDragAndDrop();
        this.setupWidgetControls();
        this.startRealTimeUpdates();
    }
    
    setupDragAndDrop() {
        // SortableJS kullanarak drag & drop
        if (typeof Sortable !== 'undefined') {
            const dashboardContainers = document.querySelectorAll('.dashboard-widgets');
            dashboardContainers.forEach(container => {
                new Sortable(container, {
                    animation: 150,
                    handle: '.card-header',
                    ghostClass: 'widget-ghost',
                    chosenClass: 'widget-chosen',
                    dragClass: 'widget-drag',
                    onEnd: (evt) => {
                        this.saveLayout();
                        this.showToast('Widget pozisyonu kaydedildi', 'success');
                    }
                });
            });
        } else {
            // HTML5 Drag & Drop API fallback
            this.setupNativeDragAndDrop();
        }
    }
    
    setupNativeDragAndDrop() {
        const widgets = document.querySelectorAll('.dashboard-widget');
        widgets.forEach(widget => {
            widget.draggable = true;
            widget.addEventListener('dragstart', (e) => {
                e.dataTransfer.effectAllowed = 'move';
                e.dataTransfer.setData('text/html', widget.outerHTML);
                widget.classList.add('dragging');
            });
            
            widget.addEventListener('dragend', () => {
                widget.classList.remove('dragging');
            });
        });
        
        const container = document.querySelector('.dashboard-widgets');
        if (container) {
            container.addEventListener('dragover', (e) => {
                e.preventDefault();
                e.dataTransfer.dropEffect = 'move';
            });
            
            container.addEventListener('drop', (e) => {
                e.preventDefault();
                const draggedElement = document.querySelector('.dragging');
                if (draggedElement) {
                    container.insertBefore(draggedElement, e.target.closest('.dashboard-widget') || null);
                    this.saveLayout();
                }
            });
        }
    }
    
    setupWidgetControls() {
        // Widget göster/gizle butonları
        document.querySelectorAll('.widget-toggle').forEach(btn => {
            btn.addEventListener('click', (e) => {
                const widgetId = e.target.closest('.dashboard-widget').dataset.widgetId;
                this.toggleWidget(widgetId);
            });
        });
        
        // Widget yenile butonları
        document.querySelectorAll('.widget-refresh').forEach(btn => {
            btn.addEventListener('click', (e) => {
                const widgetId = e.target.closest('.dashboard-widget').dataset.widgetId;
                this.refreshWidget(widgetId);
            });
        });
    }
    
    toggleWidget(widgetId) {
        const widget = document.querySelector(`[data-widget-id="${widgetId}"]`);
        if (widget) {
            widget.classList.toggle('d-none');
            this.saveLayout();
        }
    }
    
    refreshWidget(widgetId) {
        const widget = document.querySelector(`[data-widget-id="${widgetId}"]`);
        if (!widget) return;
        
        // Widget içeriğini yenile
        const refreshUrl = widget.dataset.refreshUrl;
        if (refreshUrl) {
            fetch(refreshUrl)
                .then(response => response.text())
                .then(html => {
                    widget.querySelector('.widget-content').innerHTML = html;
                    this.showToast('Widget yenilendi', 'success');
                })
                .catch(error => {
                    console.error('Widget yenileme hatası:', error);
                    this.showToast('Widget yenilenirken hata oluştu', 'error');
                });
        } else {
            // Sayfa yenileme
            location.reload();
        }
    }
    
    loadLayout() {
        const saved = localStorage.getItem(this.storageKey);
        if (!saved) return;
        
        try {
            const layout = JSON.parse(saved);
            const container = document.querySelector('.dashboard-widgets');
            if (!container) return;
            
            // Widget'ları kaydedilen sıraya göre yeniden düzenle
            layout.widgets.forEach((widgetId, index) => {
                const widget = document.querySelector(`[data-widget-id="${widgetId}"]`);
                if (widget) {
                    container.appendChild(widget);
                }
            });
            
            // Gizli widget'ları gizle
            layout.hiddenWidgets?.forEach(widgetId => {
                const widget = document.querySelector(`[data-widget-id="${widgetId}"]`);
                if (widget) {
                    widget.classList.add('d-none');
                }
            });
        } catch (error) {
            console.error('Layout yükleme hatası:', error);
        }
    }
    
    saveLayout() {
        const container = document.querySelector('.dashboard-widgets');
        if (!container) return;
        
        const widgets = Array.from(container.querySelectorAll('.dashboard-widget:not(.d-none)'))
            .map(w => w.dataset.widgetId)
            .filter(id => id);
        
        const hiddenWidgets = Array.from(document.querySelectorAll('.dashboard-widget.d-none'))
            .map(w => w.dataset.widgetId)
            .filter(id => id);
        
        const layout = {
            widgets,
            hiddenWidgets,
            timestamp: Date.now()
        };
        
        localStorage.setItem(this.storageKey, JSON.stringify(layout));
    }
    
    startRealTimeUpdates() {
        // SignalR bağlantısı varsa kullan
        if (window.signalRConnection) {
            window.signalRConnection.on('DashboardUpdate', (data) => {
                this.updateDashboard(data);
            });
        } else {
            // Polling fallback (her 30 saniyede bir)
            setInterval(() => {
                this.fetchDashboardData();
            }, 30000);
        }
    }
    
    fetchDashboardData() {
        fetch('/Home/GetDashboardData')
            .then(response => response.json())
            .then(data => {
                this.updateDashboard(data);
            })
            .catch(error => {
                console.error('Dashboard veri güncelleme hatası:', error);
            });
    }
    
    updateDashboard(data) {
        // İstatistik widget'larını güncelle
        if (data.stats) {
            Object.keys(data.stats).forEach(key => {
                const element = document.querySelector(`[data-stat="${key}"]`);
                if (element) {
                    const oldValue = element.textContent;
                    const newValue = data.stats[key];
                    if (oldValue !== newValue.toString()) {
                        element.textContent = newValue;
                        // Animasyon efekti
                        element.style.transform = 'scale(1.1)';
                        setTimeout(() => {
                            element.style.transform = 'scale(1)';
                        }, 300);
                    }
                }
            });
        }
        
        // Grafikleri yenile
        if (data.charts && window.chartInstances) {
            Object.keys(window.chartInstances).forEach(chartId => {
                const chart = window.chartInstances[chartId];
                if (chart && data.charts[chartId]) {
                    chart.data = data.charts[chartId].data;
                    chart.update('none'); // Animasyon olmadan güncelle
                }
            });
        }
    }
    
    showToast(message, type = 'info') {
        if (window.showToast) {
            window.showToast(message, type);
        } else {
            console.log(`[${type.toUpperCase()}] ${message}`);
        }
    }
}

// Dashboard widget'larını özelleştirilebilir yap
function initDashboardWidgets() {
    const container = document.querySelector('.dashboard-widgets');
    if (!container) return;
    
    // Her widget'a kontrol butonları ekle
    container.querySelectorAll('.card').forEach((card, index) => {
        if (!card.dataset.widgetId) {
            card.dataset.widgetId = `widget_${index}`;
        }
        
        const header = card.querySelector('.card-header');
        if (header && !header.querySelector('.widget-controls')) {
            const controls = document.createElement('div');
            controls.className = 'widget-controls ms-auto d-flex gap-1';
            controls.innerHTML = `
                <button class="btn btn-sm btn-link text-muted widget-refresh" title="Yenile">
                    <i class="bi bi-arrow-clockwise"></i>
                </button>
                <button class="btn btn-sm btn-link text-muted widget-toggle" title="Gizle">
                    <i class="bi bi-dash-square"></i>
                </button>
            `;
            header.classList.add('d-flex', 'align-items-center');
            header.appendChild(controls);
        }
        
        card.classList.add('dashboard-widget');
    });
}

// Sayfa yüklendiğinde başlat
document.addEventListener('DOMContentLoaded', function() {
    if (document.querySelector('.dashboard-widgets')) {
        initDashboardWidgets();
        window.dashboardManager = new DashboardManager();
    }
});

