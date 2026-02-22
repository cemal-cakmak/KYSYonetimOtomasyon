# GitHub + Azure ile Yayınlama

## 1. Projeyi GitHub'a atma

Proje klasörü **KYSYonetimOtomasyon** (içinde .sln ve .gitignore olan klasör) olmalı.

### İlk kez (repo yoksa)

```bash
cd KYSYonetimOtomasyon
git init
git add .
git commit -m "Initial commit - KYS Yönetim"
git branch -M main
git remote add origin https://github.com/KULLANICI_ADIN/KYSYonetimOtomasyon.git
git push -u origin main
```

- `KULLANICI_ADIN` yerine kendi GitHub kullanıcı adını yaz.
- Önce GitHub.com'da **New repository** ile boş bir repo oluştur (örn. `KYSYonetimOtomasyon`), README ekleme.

### Zaten repo varsa

```bash
cd KYSYonetimOtomasyon
git add .
git commit -m "Azure deploy workflow eklendi"
git push origin main
```

---

## 2. Azure'da Web App oluşturma

1. https://portal.azure.com → **Create a resource** → **Web App**
2. Resource group, ad (örn. `kys-web-xxx`), Runtime: **.NET 8**, Region: **West Europe**, Plan: **Basic B1** veya **Free F1**
3. **Review + create** → **Create**
4. (Veritabanı için ayrıca **Azure SQL Database** oluşturup connection string'i aşağıda Web App ayarına ekleyeceksin.)

---

## 3. Publish Profile indirme

1. Azure Portal → Oluşturduğun **Web App**'e gir
2. Üst menüden **Download publish profile** tıkla (XML dosyası iner)
3. Bu dosyanın **içeriğini** kopyala (tüm XML metni) — GitHub secret olarak yapıştıracağız

---

## 4. GitHub'da secret ekleme

1. GitHub repo sayfanda **Settings** → **Secrets and variables** → **Actions**
2. **New repository secret**
   - Name: `AZURE_WEBAPP_PUBLISH_PROFILE`
   - Value: İndirdiğin publish profile dosyasının **tüm içeriği** (Ctrl+A, Ctrl+C ile kopyala)
3. **Add secret** ile kaydet

---

## 5. Workflow'da uygulama adını yazma

1. Repoda **.github/workflows/azure-webapp-deploy.yml** dosyasını aç
2. Şu satırı bul:
   ```yaml
   AZURE_WEBAPP_NAME: ''   # Azure Portal'da oluşturduğun Web App adı
   ```
3. Tırnakların arasına Azure’daki Web App adını yaz (örn. `kys-web-xxx`):
   ```yaml
   AZURE_WEBAPP_NAME: 'kys-web-xxx'
   ```
4. Değişikliği commit edip `main`’e pushla:
   ```bash
   git add .github/workflows/azure-webapp-deploy.yml
   git commit -m "Azure Web App adı eklendi"
   git push origin main
   ```

---

## 6. Connection string (Azure’da)

1. Azure Portal → Web App → **Configuration** → **Application settings**
2. **+ New application setting**
   - Name: `ConnectionStrings__DefaultConnection`
   - Value: Azure SQL (veya kullandığın MSSQL) connection string
3. **Save** → **Continue**

Böylece production’da şifre repo’da olmaz; Azure’dan okunur.

---

## 7. Deploy’un tetiklenmesi

- `main` branch’e her **push** yaptığında workflow çalışır ve Azure’a deploy edilir.
- Durumu: Repo → **Actions** sekmesinden izleyebilirsin.
- Site: `https://AZURE_WEBAPP_NAME.azurewebsites.net`

---

## Özet checklist

- [ ] GitHub’da repo oluşturuldu
- [ ] Proje `KYSYonetimOtomasyon` klasöründen pushlandı
- [ ] Azure’da Web App (ve istersen Azure SQL) oluşturuldu
- [ ] Publish profile indirilip GitHub secret `AZURE_WEBAPP_PUBLISH_PROFILE` olarak eklendi
- [ ] `.github/workflows/azure-webapp-deploy.yml` içinde `AZURE_WEBAPP_NAME` dolduruldu
- [ ] Web App Configuration’da `ConnectionStrings__DefaultConnection` tanımlandı
