// Gelişmiş Tablo Yönetimi
class TableManager {
    constructor(tableId, options = {}) {
        this.tableId = tableId;
        this.table = document.getElementById(tableId);
        if (!this.table) return;
        
        this.options = {
            savePreferences: true,
            storageKey: `table_prefs_${tableId}`,
            ...options
        };
        
        this.preferences = this.loadPreferences();
        this.init();
    }
    
    init() {
        this.addTableControls();
        this.applyPreferences();
        this.setupSorting();
        this.setupColumnResize();
    }
    
    addTableControls() {
        const tableContainer = this.table.closest('.table-responsive') || this.table.parentElement;
        const controlsDiv = document.createElement('div');
        controlsDiv.className = 'table-controls mb-3 d-flex justify-content-between align-items-center';
        controlsDiv.innerHTML = `
            <div class="d-flex gap-2 align-items-center">
                <button class="btn btn-sm btn-outline-secondary" onclick="tableManager_${this.tableId}.toggleColumnMenu()" title="Kolon Ayarları">
                    <i class="bi bi-columns-gap"></i> Kolonlar
                </button>
                <button class="btn btn-sm btn-outline-secondary" onclick="tableManager_${this.tableId}.resetPreferences()" title="Varsayılanlara Dön">
                    <i class="bi bi-arrow-clockwise"></i> Sıfırla
                </button>
            </div>
            <div class="d-flex gap-2 align-items-center">
                <input type="text" class="form-control form-control-sm" id="search_${this.tableId}" placeholder="Ara..." style="width: 200px;" onkeyup="tableManager_${this.tableId}.filterTable(this.value)">
            </div>
        `;
        tableContainer.parentElement.insertBefore(controlsDiv, tableContainer);
        
        // Kolon menüsü modal
        this.createColumnMenu();
    }
    
    createColumnMenu() {
        const modal = document.createElement('div');
        modal.className = 'modal fade';
        modal.id = `columnMenu_${this.tableId}`;
        modal.innerHTML = `
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">Kolon Ayarları</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>
                    <div class="modal-body">
                        <div class="mb-3">
                            <button class="btn btn-sm btn-outline-primary" onclick="tableManager_${this.tableId}.selectAllColumns()">Tümünü Seç</button>
                            <button class="btn btn-sm btn-outline-secondary" onclick="tableManager_${this.tableId}.deselectAllColumns()">Tümünü Kaldır</button>
                        </div>
                        <div id="columnList_${this.tableId}"></div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">İptal</button>
                        <button type="button" class="btn btn-primary" onclick="tableManager_${this.tableId}.applyColumnSettings()">Uygula</button>
                    </div>
                </div>
            </div>
        `;
        document.body.appendChild(modal);
    }
    
    toggleColumnMenu() {
        const modal = document.getElementById(`columnMenu_${this.tableId}`);
        const columnList = document.getElementById(`columnList_${this.tableId}`);
        
        // Kolon listesini oluştur
        columnList.innerHTML = '';
        const headers = this.table.querySelectorAll('thead th');
        headers.forEach((th, index) => {
            if (th.textContent.trim() === 'İşlemler') return; // İşlemler kolonu her zaman görünür
            
            const columnName = th.textContent.trim();
            const isVisible = !th.classList.contains('d-none');
            const width = this.preferences.columnWidths?.[index] || '';
            
            const div = document.createElement('div');
            div.className = 'mb-2';
            div.innerHTML = `
                <div class="form-check">
                    <input class="form-check-input" type="checkbox" id="col_${this.tableId}_${index}" ${isVisible ? 'checked' : ''}>
                    <label class="form-check-label" for="col_${this.tableId}_${index}">
                        ${columnName}
                    </label>
                </div>
                ${isVisible ? `
                    <div class="ms-4 mt-1">
                        <label class="form-label small">Genişlik:</label>
                        <input type="number" class="form-control form-control-sm" id="width_${this.tableId}_${index}" 
                               value="${width}" placeholder="Otomatik" style="width: 100px;" min="50" max="500">
                    </div>
                ` : ''}
            `;
            columnList.appendChild(div);
        });
        
        const bsModal = new bootstrap.Modal(modal);
        bsModal.show();
    }
    
    selectAllColumns() {
        document.querySelectorAll(`#columnList_${this.tableId} input[type="checkbox"]`).forEach(cb => cb.checked = true);
    }
    
    deselectAllColumns() {
        document.querySelectorAll(`#columnList_${this.tableId} input[type="checkbox"]`).forEach(cb => {
            if (!cb.id.includes('İşlemler')) cb.checked = false;
        });
    }
    
    applyColumnSettings() {
        const headers = this.table.querySelectorAll('thead th');
        const rows = this.table.querySelectorAll('tbody tr');
        
        if (!this.preferences.columnWidths) this.preferences.columnWidths = {};
        
        headers.forEach((th, index) => {
            const checkbox = document.getElementById(`col_${this.tableId}_${index}`);
            const widthInput = document.getElementById(`width_${this.tableId}_${index}`);
            
            if (!checkbox) return;
            
            const isVisible = checkbox.checked;
            const width = widthInput ? widthInput.value : '';
            
            // Kolonu göster/gizle
            if (isVisible) {
                th.classList.remove('d-none');
                rows.forEach(row => {
                    const cell = row.cells[index];
                    if (cell) cell.classList.remove('d-none');
                });
            } else {
                th.classList.add('d-none');
                rows.forEach(row => {
                    const cell = row.cells[index];
                    if (cell) cell.classList.add('d-none');
                });
            }
            
            // Genişlik ayarla
            if (width && isVisible) {
                th.style.width = width + 'px';
                th.style.minWidth = width + 'px';
                this.preferences.columnWidths[index] = width;
            } else if (isVisible) {
                th.style.width = '';
                th.style.minWidth = '';
                delete this.preferences.columnWidths[index];
            }
        });
        
        this.savePreferences();
        bootstrap.Modal.getInstance(document.getElementById(`columnMenu_${this.tableId}`)).hide();
    }
    
    setupSorting() {
        const headers = this.table.querySelectorAll('thead th');
        headers.forEach((th, index) => {
            if (th.textContent.trim() === 'İşlemler') return;
            
            th.style.cursor = 'pointer';
            th.classList.add('sortable');
            th.innerHTML = `<span>${th.textContent}</span> <i class="bi bi-arrow-down-up ms-1"></i>`;
            
            th.addEventListener('click', () => {
                this.sortTable(index);
            });
        });
    }
    
    sortTable(columnIndex) {
        const tbody = this.table.querySelector('tbody');
        const rows = Array.from(tbody.querySelectorAll('tr'));
        const header = this.table.querySelectorAll('thead th')[columnIndex];
        
        // Sıralama yönünü belirle
        const isAscending = header.classList.contains('sort-asc');
        
        // Tüm header'lardan sıralama işaretlerini kaldır
        this.table.querySelectorAll('thead th').forEach(th => {
            th.classList.remove('sort-asc', 'sort-desc');
            const icon = th.querySelector('i');
            if (icon) icon.className = 'bi bi-arrow-down-up ms-1';
        });
        
        // Yeni sıralama yönünü ayarla
        if (isAscending) {
            header.classList.add('sort-desc');
            header.querySelector('i').className = 'bi bi-arrow-down ms-1';
        } else {
            header.classList.add('sort-asc');
            header.querySelector('i').className = 'bi bi-arrow-up ms-1';
        }
        
        // Satırları sırala
        rows.sort((a, b) => {
            const aText = a.cells[columnIndex]?.textContent.trim() || '';
            const bText = b.cells[columnIndex]?.textContent.trim() || '';
            
            // Sayısal değer kontrolü
            const aNum = parseFloat(aText);
            const bNum = parseFloat(bText);
            
            if (!isNaN(aNum) && !isNaN(bNum)) {
                return isAscending ? bNum - aNum : aNum - bNum;
            }
            
            // Tarih kontrolü (dd.MM.yyyy formatı)
            const aDate = this.parseDate(aText);
            const bDate = this.parseDate(bText);
            if (aDate && bDate) {
                return isAscending ? bDate - aDate : aDate - bDate;
            }
            
            // Metin sıralama
            return isAscending 
                ? bText.localeCompare(aText, 'tr', { sensitivity: 'base' })
                : aText.localeCompare(bText, 'tr', { sensitivity: 'base' });
        });
        
        // Sıralanmış satırları tekrar ekle
        rows.forEach(row => tbody.appendChild(row));
        
        // Tercihleri kaydet
        this.preferences.sortColumn = columnIndex;
        this.preferences.sortDirection = isAscending ? 'desc' : 'asc';
        this.savePreferences();
    }
    
    parseDate(dateString) {
        const parts = dateString.match(/(\d{2})\.(\d{2})\.(\d{4})/);
        if (parts) {
            return new Date(parts[3], parts[2] - 1, parts[1]);
        }
        return null;
    }
    
    setupColumnResize() {
        const headers = this.table.querySelectorAll('thead th');
        headers.forEach((th, index) => {
            if (th.textContent.trim() === 'İşlemler') return;
            
            const resizeHandle = document.createElement('div');
            resizeHandle.className = 'resize-handle';
            resizeHandle.style.cssText = 'position: absolute; right: 0; top: 0; width: 5px; height: 100%; cursor: col-resize; background: transparent;';
            th.style.position = 'relative';
            th.appendChild(resizeHandle);
            
            let isResizing = false;
            let startX = 0;
            let startWidth = 0;
            
            resizeHandle.addEventListener('mousedown', (e) => {
                isResizing = true;
                startX = e.pageX;
                startWidth = th.offsetWidth;
                document.addEventListener('mousemove', handleResize);
                document.addEventListener('mouseup', stopResize);
                e.preventDefault();
            });
            
            const handleResize = (e) => {
                if (!isResizing) return;
                const diff = e.pageX - startX;
                const newWidth = startWidth + diff;
                if (newWidth >= 50) {
                    th.style.width = newWidth + 'px';
                    th.style.minWidth = newWidth + 'px';
                    if (!this.preferences.columnWidths) this.preferences.columnWidths = {};
                    this.preferences.columnWidths[index] = newWidth;
                }
            };
            
            const stopResize = () => {
                isResizing = false;
                document.removeEventListener('mousemove', handleResize);
                document.removeEventListener('mouseup', stopResize);
                this.savePreferences();
            };
        });
    }
    
    filterTable(searchText) {
        const rows = this.table.querySelectorAll('tbody tr');
        const searchLower = searchText.toLowerCase();
        
        rows.forEach(row => {
            const text = row.textContent.toLowerCase();
            row.style.display = text.includes(searchLower) ? '' : 'none';
        });
    }
    
    applyPreferences() {
        if (!this.preferences) return;
        
        // Kolon görünürlüğü
        if (this.preferences.visibleColumns) {
            const headers = this.table.querySelectorAll('thead th');
            const rows = this.table.querySelectorAll('tbody tr');
            
            headers.forEach((th, index) => {
                if (!this.preferences.visibleColumns.includes(index)) {
                    th.classList.add('d-none');
                    rows.forEach(row => {
                        const cell = row.cells[index];
                        if (cell) cell.classList.add('d-none');
                    });
                }
            });
        }
        
        // Kolon genişlikleri
        if (this.preferences.columnWidths) {
            const headers = this.table.querySelectorAll('thead th');
            Object.keys(this.preferences.columnWidths).forEach(index => {
                const width = this.preferences.columnWidths[index];
                const th = headers[index];
                if (th) {
                    th.style.width = width + 'px';
                    th.style.minWidth = width + 'px';
                }
            });
        }
        
        // Sıralama
        if (this.preferences.sortColumn !== undefined) {
            this.sortTable(this.preferences.sortColumn);
        }
    }
    
    loadPreferences() {
        if (!this.options.savePreferences) return {};
        const saved = localStorage.getItem(this.options.storageKey);
        return saved ? JSON.parse(saved) : {};
    }
    
    savePreferences() {
        if (!this.options.savePreferences) return;
        
        // Görünür kolonları kaydet
        const headers = this.table.querySelectorAll('thead th');
        this.preferences.visibleColumns = [];
        headers.forEach((th, index) => {
            if (!th.classList.contains('d-none')) {
                this.preferences.visibleColumns.push(index);
            }
        });
        
        localStorage.setItem(this.options.storageKey, JSON.stringify(this.preferences));
    }
    
    resetPreferences() {
        if (confirm('Tüm tablo ayarlarını sıfırlamak istediğinizden emin misiniz?')) {
            localStorage.removeItem(this.options.storageKey);
            this.preferences = {};
            location.reload();
        }
    }
}

// Global kullanım için
window.TableManager = TableManager;

