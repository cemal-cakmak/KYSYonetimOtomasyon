# Doküman Şablon Sistemi - Checkpoint
**Tarih:** 2025-01-27
**Durum:** Completed ✅

## Yapılacak Değişiklikler

### 1. DokumanSablonService'e Yeni Metod
- `GetActiveByDokumanTipiId(int dokumanTipiId)` metodu eklenecek
- DokumanTipiId'ye göre aktif şablon getirecek

### 2. DokumanController - Create Action
- Şablon kontrolü yapılacak ama otomatik yüklenmeyecek
- ViewBag'e şablon bilgisi eklenecek (varsa)

### 3. DokumanController - Yeni Action
- `GetSablonIcerik(int dokumanTipiId)` action'ı eklenecek
- AJAX endpoint olarak çalışacak
- Placeholder'ları doldurup JSON dönecek

### 4. Create.cshtml
- İçerik editörünün sağ üst köşesine "Örnek Şablonu Getir" butonu eklenecek
- Buton sadece şablon varsa görünecek
- JavaScript ile AJAX entegrasyonu yapılacak

### 5. JavaScript/AJAX
- Butona tıklandığında AJAX isteği gönderilecek
- İçerik Summernote editörüne yüklenecek
- Loading state ve toast mesajları eklenecek

## Geri Alma Notu
Eğer bu değişiklikler beğenilmezse veya sorun çıkarsa, bu checkpoint'e geri dönülebilir.

