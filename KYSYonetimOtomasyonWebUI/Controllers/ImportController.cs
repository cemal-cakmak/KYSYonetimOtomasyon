using KYSYonetim.EntityLayer.Constants;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using Microsoft.AspNetCore.Mvc;
using ClosedXML.Excel;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class ImportController : BaseController
    {
        private readonly IOkulService _okulService;
        private readonly IBasvuruService _basvuruService;
        private readonly IIlceService _ilceService;

        public ImportController(
            IOkulService okulService,
            IBasvuruService basvuruService,
            IIlceService ilceService)
        {
            _okulService = okulService;
            _basvuruService = basvuruService;
            _ilceService = ilceService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            // Sadece Admin erişebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public IActionResult ImportOkullar(IFormFile file)
        {
            // Sadece Admin erişebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }

            if (file == null || file.Length == 0)
            {
                TempData["ErrorMessage"] = "Lütfen bir dosya seçiniz.";
                return RedirectToAction(nameof(Index));
            }

            if (!file.FileName.EndsWith(".xlsx") && !file.FileName.EndsWith(".xls"))
            {
                TempData["ErrorMessage"] = "Sadece Excel dosyaları (.xlsx, .xls) yüklenebilir.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                int successCount = 0;
                int errorCount = 0;
                var errors = new List<string>();

                using (var stream = new MemoryStream())
                {
                    file.CopyTo(stream);
                    using (var workbook = new XLWorkbook(stream))
                    {
                        var worksheet = workbook.Worksheet(1);
                        var rows = worksheet.RowsUsed().Skip(1); // İlk satırı atla (başlık)

                        foreach (var row in rows)
                        {
                            var rowErrors = new List<string>();
                            var rowNumber = row.RowNumber();

                            // Okul Adı kontrolü (zorunlu)
                            var okulAdi = row.Cell(2).GetString()?.Trim();
                            if (string.IsNullOrEmpty(okulAdi))
                            {
                                rowErrors.Add("Okul Adı boş olamaz");
                            }

                            // Email format kontrolü
                            var email = row.Cell(7).GetString()?.Trim();
                            if (!string.IsNullOrEmpty(email) && !email.Contains("@"))
                            {
                                rowErrors.Add("Email formatı geçersiz");
                            }

                            // Telefon kontrolü
                            var telefon = row.Cell(6).GetString()?.Trim();
                            if (!string.IsNullOrEmpty(telefon) && telefon.Length < 10)
                            {
                                rowErrors.Add("Telefon numarası çok kısa");
                            }

                            // İlçe kontrolü
                            var ilceAdi = row.Cell(4).GetString()?.Trim();
                            int? ilceId = null;
                            if (!string.IsNullOrEmpty(ilceAdi))
                            {
                                var ilce = _ilceService.GetAll()
                                    .FirstOrDefault(i => i.IlceAdi == ilceAdi);
                                if (ilce == null)
                                {
                                    rowErrors.Add($"İlçe '{ilceAdi}' bulunamadı");
                                }
                                else
                                {
                                    ilceId = ilce.IlceId;
                                }
                            }

                            // Durum kontrolü
                            var durumStr = row.Cell(11).GetString()?.Trim().ToLower();
                            bool? durum = null;
                            if (!string.IsNullOrEmpty(durumStr))
                            {
                                if (durumStr != "aktif" && durumStr != "pasif")
                                {
                                    rowErrors.Add("Durum 'Aktif' veya 'Pasif' olmalıdır");
                                }
                                else
                                {
                                    durum = durumStr == "aktif";
                                }
                            }

                            // Çalışan sayısı kontrolü
                            int? calisanSayisi = null;
                            if (row.Cell(8).TryGetValue<int>(out int cs))
                            {
                                if (cs < 0)
                                {
                                    rowErrors.Add("Çalışan sayısı negatif olamaz");
                                }
                                else
                                {
                                    calisanSayisi = cs;
                                }
                            }
                            else if (!row.Cell(8).IsEmpty())
                            {
                                rowErrors.Add("Çalışan sayısı geçersiz format");
                            }

                            // Hata varsa ekle
                            if (rowErrors.Any())
                            {
                                errorCount++;
                                errors.Add($"Satır {rowNumber}: {string.Join(", ", rowErrors)}");
                                continue;
                            }

                            // Okul ekle
                            try
                            {
                                var okul = new Okul
                                {
                                    OkulAdi = okulAdi!,
                                    KurumKodu = row.Cell(3).GetString()?.Trim(),
                                    IlceId = ilceId,
                                    Adres = row.Cell(5).GetString()?.Trim(),
                                    Telefon = telefon,
                                    Email = email,
                                    CalisanSayisi = calisanSayisi,
                                    MudurAdi = row.Cell(9).GetString()?.Trim(),
                                    MudurSoyadi = row.Cell(10).GetString()?.Trim(),
                                    Durum = durum ?? true,
                                    OlusturmaTarihi = DateTime.Now
                                };

                                _okulService.Add(okul);
                                successCount++;
                            }
                            catch (Exception ex)
                            {
                                errorCount++;
                                errors.Add($"Satır {rowNumber}: Kayıt eklenirken hata - {ex.Message}");
                            }
                        }
                    }
                }

                if (errorCount > 0)
                {
                    TempData["WarningMessage"] = $"{successCount} okul başarıyla eklendi. {errorCount} hata oluştu.";
                }
                else
                {
                    TempData["SuccessMessage"] = $"{successCount} okul başarıyla eklendi.";
                }

                if (errors.Any())
                {
                    TempData["ImportErrors"] = string.Join("<br/>", errors);
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Dosya işlenirken hata oluştu: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult DownloadOkulTemplate()
        {
            // Sadece Admin erişebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Okullar");
                
                // Başlıklar
                worksheet.Cell(1, 1).Value = "ID";
                worksheet.Cell(1, 2).Value = "Okul Adı";
                worksheet.Cell(1, 3).Value = "Kurum Kodu";
                worksheet.Cell(1, 4).Value = "İlçe";
                worksheet.Cell(1, 5).Value = "Adres";
                worksheet.Cell(1, 6).Value = "Telefon";
                worksheet.Cell(1, 7).Value = "Email";
                worksheet.Cell(1, 8).Value = "Çalışan Sayısı";
                worksheet.Cell(1, 9).Value = "Müdür Adı";
                worksheet.Cell(1, 10).Value = "Müdür Soyadı";
                worksheet.Cell(1, 11).Value = "Durum";

                // Başlık stilleri
                var headerRange = worksheet.Range(1, 1, 1, 11);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // Örnek satır
                worksheet.Cell(2, 2).Value = "Örnek Okul Adı";
                worksheet.Cell(2, 3).Value = "123456";
                worksheet.Cell(2, 4).Value = "Altınordu";
                worksheet.Cell(2, 5).Value = "Örnek Adres";
                worksheet.Cell(2, 6).Value = "0452 123 45 67";
                worksheet.Cell(2, 7).Value = "ornek@okul.edu.tr";
                worksheet.Cell(2, 8).Value = 50;
                worksheet.Cell(2, 9).Value = "Ahmet";
                worksheet.Cell(2, 10).Value = "Yılmaz";
                worksheet.Cell(2, 11).Value = "Aktif";

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
                        "Okul_Import_Template.xlsx");
                }
            }
        }
    }
}

