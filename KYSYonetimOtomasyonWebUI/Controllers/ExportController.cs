using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ClosedXML.Excel;
using KYSYonetim.EntityLayer.Constants;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class ExportController : BaseController
    {
        private readonly IBasvuruService _basvuruService;
        private readonly IOkulService _okulService;
        private readonly IKullaniciService _kullaniciService;

        public ExportController(
            IBasvuruService basvuruService,
            IOkulService okulService,
            IKullaniciService kullaniciService)
        {
            _basvuruService = basvuruService;
            _okulService = okulService;
            _kullaniciService = kullaniciService;
            
            // EPPlus lisans ayarı (non-commercial kullanım için)
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        [HttpGet]
        public IActionResult ExportBasvurularExcel(
            string? columns = null,
            DateTime? baslangicTarihi = null,
            DateTime? bitisTarihi = null,
            string? durum = null,
            int? okulId = null)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var basvurular = _basvuruService.GetAll().AsQueryable();

            // Okul yetkilisi için filtreleme
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out int kullaniciOkulId))
                {
                    basvurular = basvurular.Where(b => b.OkulId == kullaniciOkulId);
                }
            }

            // Filtreleme
            if (baslangicTarihi.HasValue)
                basvurular = basvurular.Where(b => b.BasvuruTarihi >= baslangicTarihi.Value);
            if (bitisTarihi.HasValue)
                basvurular = basvurular.Where(b => b.BasvuruTarihi <= bitisTarihi.Value.AddDays(1));
            if (!string.IsNullOrEmpty(durum))
                basvurular = basvurular.Where(b => b.Durum == durum);
            if (okulId.HasValue)
                basvurular = basvurular.Where(b => b.OkulId == okulId.Value);

            var basvuruList = basvurular.ToList();

            // Kolon seçimi
            var selectedColumns = string.IsNullOrEmpty(columns) 
                ? new[] { "Id", "BasvuruNo", "OkulAdi", "Tarih", "Durum", "Notlar" }
                : columns.Split(',');

            var columnMap = new Dictionary<string, (string Header, int Index, Func<KYSYonetim.EntityLayer.Entities.Basvuru, IOkulService, object> GetValue)>
            {
                { "Id", ("ID", 1, (b, s) => b.BasvuruId) },
                { "BasvuruNo", ("Başvuru No", 2, (b, s) => b.BasvuruNo ?? "") },
                { "OkulAdi", ("Okul Adı", 3, (b, s) => s.GetById(b.OkulId)?.OkulAdi ?? "") },
                { "Tarih", ("Başvuru Tarihi", 4, (b, s) => b.BasvuruTarihi.ToString("dd.MM.yyyy")) },
                { "Durum", ("Durum", 5, (b, s) => b.Durum) },
                { "Notlar", ("Notlar", 6, (b, s) => b.Notlar ?? "") }
            };

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Başvurular");
                
                // Seçili kolonları sırala
                var orderedColumns = selectedColumns
                    .Where(c => columnMap.ContainsKey(c))
                    .OrderBy(c => columnMap[c].Index)
                    .ToList();

                // Başlıklar
                int col = 1;
                foreach (var colKey in orderedColumns)
                {
                    worksheet.Cell(1, col).Value = columnMap[colKey].Header;
                    col++;
                }

                // Başlık stilleri
                var headerRange = worksheet.Range(1, 1, 1, orderedColumns.Count);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // Veriler
                int row = 2;
                foreach (var basvuru in basvuruList)
                {
                    col = 1;
                    foreach (var colKey in orderedColumns)
                    {
                        var value = columnMap[colKey].GetValue(basvuru, _okulService);
                        worksheet.Cell(row, col).Value = value?.ToString() ?? "";
                        col++;
                    }
                    row++;
                }

                // Kolon genişliklerini ayarla
                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
                        $"Basvurular_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
                }
            }
        }

        [HttpGet]
        public IActionResult ExportOkullarExcel(
            string? columns = null,
            string? ilce = null,
            bool? durum = null)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var okullar = _okulService.GetAllWithIlce().AsQueryable();

            // Okul yetkilisi için filtreleme
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out int kullaniciOkulId))
                {
                    okullar = okullar.Where(o => o.OkulId == kullaniciOkulId);
                }
            }

            // Filtreleme
            if (!string.IsNullOrEmpty(ilce))
                okullar = okullar.Where(o => o.Ilce != null && o.Ilce.IlceAdi == ilce);
            if (durum.HasValue)
                okullar = okullar.Where(o => o.Durum == durum.Value);

            var okulList = okullar.ToList();

            // Kolon seçimi
            var selectedColumns = string.IsNullOrEmpty(columns)
                ? new[] { "Id", "OkulAdi", "KurumKodu", "Ilce", "Adres", "Telefon", "Email", "CalisanSayisi", "Mudur", "Durum" }
                : columns.Split(',');

            var columnMap = new Dictionary<string, (string Header, int Index, Func<KYSYonetim.EntityLayer.Entities.Okul, object> GetValue)>
            {
                { "Id", ("ID", 1, o => o.OkulId) },
                { "OkulAdi", ("Okul Adı", 2, o => o.OkulAdi) },
                { "KurumKodu", ("Kurum Kodu", 3, o => o.KurumKodu ?? "") },
                { "Ilce", ("İlçe", 4, o => o.Ilce?.IlceAdi ?? "") },
                { "Adres", ("Adres", 5, o => o.Adres ?? "") },
                { "Telefon", ("Telefon", 6, o => o.Telefon ?? "") },
                { "Email", ("Email", 7, o => o.Email ?? "") },
                { "CalisanSayisi", ("Çalışan Sayısı", 8, o => o.CalisanSayisi ?? 0) },
                { "Mudur", ("Müdür", 9, o => $"{o.MudurAdi} {o.MudurSoyadi}".Trim()) },
                { "Durum", ("Durum", 10, o => o.Durum ? "Aktif" : "Pasif") }
            };

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Okullar");
                
                // Seçili kolonları sırala
                var orderedColumns = selectedColumns
                    .Where(c => columnMap.ContainsKey(c))
                    .OrderBy(c => columnMap[c].Index)
                    .ToList();

                // Başlıklar
                int col = 1;
                foreach (var colKey in orderedColumns)
                {
                    worksheet.Cell(1, col).Value = columnMap[colKey].Header;
                    col++;
                }

                // Başlık stilleri
                var headerRange = worksheet.Range(1, 1, 1, orderedColumns.Count);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // Veriler
                int row = 2;
                foreach (var okul in okulList)
                {
                    col = 1;
                    foreach (var colKey in orderedColumns)
                    {
                        var value = columnMap[colKey].GetValue(okul);
                        worksheet.Cell(row, col).Value = value?.ToString() ?? "";
                        col++;
                    }
                    row++;
                }

                // Kolon genişliklerini ayarla
                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
                        $"Okullar_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
                }
            }
        }

        [HttpGet]
        public IActionResult ExportBasvurularPdf()
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var basvurular = _basvuruService.GetAll().ToList();

            // Okul yetkilisi için filtreleme
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out int okulId))
                {
                    basvurular = basvurular.Where(b => b.OkulId == okulId).ToList();
                }
            }

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header()
                        .Text("Başvuru Listesi Raporu")
                        .SemiBold().FontSize(16).AlignCenter();

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(column =>
                        {
                            column.Spacing(5);

                            // Tablo başlıkları
                            column.Item().Row(row =>
                            {
                                row.ConstantItem(50).Text("ID").SemiBold();
                                row.ConstantItem(100).Text("Başvuru No").SemiBold();
                                row.RelativeItem().Text("Okul Adı").SemiBold();
                                row.ConstantItem(80).Text("Tarih").SemiBold();
                                row.ConstantItem(80).Text("Durum").SemiBold();
                            });

                            column.Item().LineHorizontal(1).LineColor(Colors.Grey.Medium);

                            // Veriler
                            foreach (var basvuru in basvurular)
                            {
                                var okul = _okulService.GetById(basvuru.OkulId);
                                column.Item().Row(row =>
                                {
                                    row.ConstantItem(50).Text(basvuru.BasvuruId.ToString());
                                    row.ConstantItem(100).Text(basvuru.BasvuruNo ?? "-");
                                    row.RelativeItem().Text(okul?.OkulAdi ?? "-");
                                    row.ConstantItem(80).Text(basvuru.BasvuruTarihi.ToString("dd.MM.yyyy"));
                                    row.ConstantItem(80).Text(basvuru.Durum);
                                });
                                column.Item().PaddingBottom(5);
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Sayfa ");
                            x.CurrentPageNumber();
                            x.Span(" / ");
                            x.TotalPages();
                        });
                });
            });

            var stream = new MemoryStream();
            document.GeneratePdf(stream);
            stream.Position = 0;

            return File(stream.ToArray(), "application/pdf", 
                $"Basvurular_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }

        [HttpGet]
        public IActionResult ExportOkullarPdf()
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var okullar = _okulService.GetAllWithIlce().ToList();

            // Okul yetkilisi için filtreleme
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out int okulId))
                {
                    okullar = okullar.Where(o => o.OkulId == okulId).ToList();
                }
            }

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header()
                        .Text("Okul Listesi Raporu")
                        .SemiBold().FontSize(16).AlignCenter();

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(column =>
                        {
                            column.Spacing(5);

                            // Tablo başlıkları
                            column.Item().Row(row =>
                            {
                                row.ConstantItem(40).Text("ID").SemiBold();
                                row.RelativeItem().Text("Okul Adı").SemiBold();
                                row.ConstantItem(80).Text("Kurum Kodu").SemiBold();
                                row.ConstantItem(80).Text("İlçe").SemiBold();
                                row.ConstantItem(60).Text("Durum").SemiBold();
                            });

                            column.Item().LineHorizontal(1).LineColor(Colors.Grey.Medium);

                            // Veriler
                            foreach (var okul in okullar)
                            {
                                column.Item().Row(row =>
                                {
                                    row.ConstantItem(40).Text(okul.OkulId.ToString());
                                    row.RelativeItem().Text(okul.OkulAdi);
                                    row.ConstantItem(80).Text(okul.KurumKodu ?? "-");
                                    row.ConstantItem(80).Text(okul.Ilce?.IlceAdi ?? "-");
                                    row.ConstantItem(60).Text(okul.Durum ? "Aktif" : "Pasif");
                                });
                                column.Item().PaddingBottom(3);
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Sayfa ");
                            x.CurrentPageNumber();
                            x.Span(" / ");
                            x.TotalPages();
                        });
                });
            });

            var stream = new MemoryStream();
            document.GeneratePdf(stream);
            stream.Position = 0;

            return File(stream.ToArray(), "application/pdf", 
                $"Okullar_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
    }
}

