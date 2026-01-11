# İç Tetkik Görevlisi Sistemi - Kullanım Akışı

## 📋 Genel Bakış

İç Tetkik Görevlisi sistemi, okullara iç tetkik yapacak görevlileri atamak ve yönetmek için kullanılır. Sistem iki ana bölümden oluşur:

1. **İç Tetkik Görevlisi Yönetimi** - Görevlileri ekleme, düzenleme, belge yönetimi
2. **Okul Atama Sistemi** - Okullara görevli atama

---

## 🔄 Kullanım Akışı

### ADIM 1: İç Tetkik Görevlisi Ekleme (Admin)

**Yol:** Sol Menü → **İç Tetkik Görevlisi** → **Yeni İç Tetkik Görevlisi Ekle**

1. **Kullanıcı Seçimi**
   - Dropdown'dan mevcut kullanıcılardan birini seçin
   - Sadece henüz iç tetkik görevlisi olmayan kullanıcılar listelenir

2. **Kişisel Bilgiler**
   - Unvan (opsiyonel)
   - Telefon (opsiyonel)
   - Email (opsiyonel)
   - Adres (opsiyonel)
   - Notlar (opsiyonel)
   - Aktif/Pasif durumu

3. **Belge Ekleme**
   - 6 farklı belge tipinden seçim yapılabilir:
     - TS EN ISO 9001 Kalite Yönetim Sistemi
     - TS EN ISO 9001 Kalite Yönetim Sistemi Tetkik-Baş Tetkik Eğitimi
     - TS EN ISO 45001 İş Sağlığı ve Güvenliği Kalite Yönetim Sistemi İç Tetkik Eğitimi
     - TS EN ISO 45001 İş Sağlığı ve Güvenliği Kalite Yönetim Sistemi Eğitimi Tetkik-Baş Tetkik Görevlisi
     - TS EN ISO 14001 Çevre Yönetim Sistemi İç Tetkik Görevlisi
     - TS EN ISO 14001 Çevre Yönetim Sistemi Tetkik-Baş Tetkik Görevlisi
   - Her belge için:
     - Belge No (opsiyonel)
     - Belge Tarihi (opsiyonel)
     - Belgeyi Veren Kurum (opsiyonel)
     - Notlar (opsiyonel)
   - **Bir kişi birden fazla belgeye sahip olabilir**

4. **Kaydet**
   - Tüm bilgiler kaydedilir
   - Sistem loguna kaydedilir

---

### ADIM 2: İç Tetkik Görevlisi Listeleme (Admin)

**Yol:** Sol Menü → **İç Tetkik Görevlisi**

- Tüm iç tetkik görevlileri listelenir
- Her görevli için:
  - Ad Soyad
  - Email
  - Telefon
  - Unvan
  - Belge Sayısı (badge ile gösterilir)
  - Durum (Aktif/Pasif)
- İşlemler:
  - **Detaylar** - Görevli detaylarını görüntüle
  - **Düzenle** - Görevli bilgilerini güncelle
  - **Sil** - Görevliyi sil (onay ile)

---

### ADIM 3: İç Tetkik Görevlisi Düzenleme (Admin)

**Yol:** İç Tetkik Görevlisi Listesi → **Düzenle** butonu

1. Kullanıcı bilgisi değiştirilemez (sadece görüntülenir)
2. Diğer bilgiler düzenlenebilir:
   - Unvan
   - Telefon
   - Email
   - Adres
   - Notlar
   - Aktif/Pasif durumu
3. Belgeler güncellenebilir:
   - Yeni belge eklenebilir
   - Mevcut belgeler kaldırılabilir
   - Belge detayları güncellenebilir

---

### ADIM 4: Okula İç Tetkik Görevlisi Atama (Admin)

**Yol:** Sol Menü → **Kurum İşlemleri** → **Okullar** → Okul Detay → **İç Tetkik Görevlisi Atama** butonu

#### 4.1. Atama Sayfası

1. **Görevli Seçimi**
   - Dropdown'dan aktif iç tetkik görevlilerinden birini seçin
   - Her görevlinin belge sayısı gösterilir
   - Mevcut atama varsa, o görevli otomatik seçilir

2. **Bitiş Tarihi** (Opsiyonel)
   - Atamanın bitiş tarihini belirleyebilirsiniz
   - Boş bırakılırsa süresiz atama olur

3. **Açıklama** (Opsiyonel)
   - Atama ile ilgili notlar ekleyebilirsiniz

4. **Kaydet**
   - Yeni atama oluşturulur
   - Eğer mevcut aktif atama varsa:
     - Aynı görevli seçildiyse → Sadece bilgiler güncellenir
     - Farklı görevli seçildiyse → Eski atama "Tamamlandi" olur, yeni atama oluşturulur

---

### ADIM 5: Okul Detay Sayfasında Atama Görüntüleme

**Yol:** Sol Menü → **Kurum İşlemleri** → **Okullar** → Okul Detay

**İç Tetkik Görevlisi Atama** bölümünde:

1. **Aktif Atama** (varsa)
   - Görevli adı soyadı
   - Atama tarihi
   - Bitiş tarihi (varsa)
   - Açıklama (varsa)
   - **İptal Et** butonu

2. **Atama Geçmişi**
   - Tüm atamaların listesi
   - Görevli adı
   - Atama tarihi
   - Bitiş tarihi
   - Durum (Aktif/Tamamlandi/Iptal)

3. **Atama/Değiştir Butonu**
   - Atama yoksa → "Görevli Ata"
   - Atama varsa → "Atamayı Değiştir"

---

## 🔐 Yetki Yapısı

### Admin
- ✅ İç tetkik görevlisi ekleyebilir
- ✅ İç tetkik görevlisi düzenleyebilir
- ✅ İç tetkik görevlisi silebilir
- ✅ Okula görevli atayabilir
- ✅ Atamayı iptal edebilir
- ✅ Tüm görevlileri görebilir

### Okul Yetkilisi
- ❌ İç tetkik görevlisi yönetemez
- ❌ Atama yapamaz
- ✅ Kendi okulunun atanmış görevlisini görebilir (okul detay sayfasında)

---

## 📊 Veri Yapısı

### İç Tetkik Görevlisi (IcTetkikGorevlisi)
- Kullanıcı ID (hangi kullanıcı)
- Ad, Soyad, Email, Telefon
- Unvan, Adres, Notlar
- Aktif/Pasif durumu

### İç Tetkik Görevlisi Belge (IcTetkikGorevlisiBelge)
- Görevli ID
- Belge ID
- Belge No
- Belge Tarihi
- Belgeyi Veren Kurum
- Notlar

### İç Tetkik Görevlisi Atama (IcTetkikGorevlisiAtama)
- Okul ID
- Görevli ID
- Atama Tarihi
- Bitiş Tarihi (opsiyonel)
- Durum (Aktif/Tamamlandi/Iptal)
- Açıklama
- Atayan Kullanıcı ID (Admin)

---

## 🎯 Senaryo Örnekleri

### Senaryo 1: Yeni Görevli Ekleme ve Atama

1. Admin → İç Tetkik Görevlisi → Yeni Ekle
2. Kullanıcı seç: "Ahmet Yılmaz"
3. Belgeleri ekle:
   - ISO 9001 İç Tetkik Eğitimi (Belge No: ABC123, Tarih: 01.01.2024)
   - ISO 45001 Baş Tetkik Görevlisi (Belge No: XYZ789, Tarih: 15.02.2024)
4. Kaydet
5. Okullar → "Test Okulu" → Detay → Görevli Ata
6. "Ahmet Yılmaz" seç → Kaydet
7. Atama tamamlandı ✅

### Senaryo 2: Atama Değiştirme

1. Okullar → "Test Okulu" → Detay
2. Mevcut atama: "Ahmet Yılmaz" görünüyor
3. "Atamayı Değiştir" butonuna tıkla
4. "Mehmet Demir" seç
5. Kaydet
6. Eski atama (Ahmet Yılmaz) → "Tamamlandi"
7. Yeni atama (Mehmet Demir) → "Aktif" ✅

### Senaryo 3: Görevli Bilgilerini Güncelleme

1. İç Tetkik Görevlisi → Liste
2. "Ahmet Yılmaz" → Düzenle
3. Yeni belge ekle: ISO 14001 İç Tetkik Görevlisi
4. Telefon numarasını güncelle
5. Kaydet
6. Bilgiler güncellendi ✅

---

## 🔗 Menü Yapısı

### Admin Menüsü
```
📊 Dashboard
🏢 Kurum İşlemleri
   ├─ Okullar
   ├─ Sorular
   └─ Toplu İçe Aktar
👥 Kullanıcı Yönetimi
✅ İç Tetkik Görevlisi  ← YENİ EKLENEN
📄 Başvurular
📊 Raporlar
💬 Mesajlar
📜 Aktivite Geçmişi
📁 BAŞVURU EVRAKLARI
   └─ (Doküman kategorileri...)
```

---

## 📝 Önemli Notlar

1. **Bir okula sadece bir aktif görevli atanabilir**
2. **Bir kullanıcı sadece bir kez iç tetkik görevlisi olarak eklenebilir**
3. **Belgeler opsiyoneldir** - Görevli belge olmadan da eklenebilir
4. **Atama geçmişi saklanır** - Tüm atamalar kayıt altında
5. **Sistem logları tutulur** - Tüm işlemler loglanır

---

## 🚀 Sonraki Adımlar (Gelecek Geliştirmeler)

1. İç Tetkik Görevlisi Paneli (kendi dokümanları görüntüleme)
2. Doküman Değerlendirme Sistemi
3. Değerlendirme Raporları
4. Bildirim Sistemi (atama bildirimleri)

---

## 📞 Yardım

Herhangi bir sorunuz varsa veya ek özellik istiyorsanız, lütfen bildirin!

