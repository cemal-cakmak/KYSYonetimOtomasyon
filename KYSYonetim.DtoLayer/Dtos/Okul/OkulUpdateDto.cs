using System.ComponentModel.DataAnnotations;

namespace KYSYonetim.DtoLayer.Dtos.Okul
{
    public class OkulUpdateDto
    {
        [Required]
        public int OkulId { get; set; }

        [Required(ErrorMessage = "Okul adı zorunludur")]
        [StringLength(200, ErrorMessage = "Okul adı en fazla 200 karakter olabilir")]
        public string OkulAdi { get; set; }

        [StringLength(500, ErrorMessage = "Adres en fazla 500 karakter olabilir")]
        public string? Adres { get; set; }

        [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir")]
        [RegularExpression(@"^[0-9\s\+\-\(\)]+$", ErrorMessage = "Geçerli bir telefon numarası giriniz")]
        public string? Telefon { get; set; }

        [StringLength(100, ErrorMessage = "Email en fazla 100 karakter olabilir")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
        public string? Email { get; set; }

        [Range(0, 10000, ErrorMessage = "Çalışan sayısı 0 ile 10000 arasında olmalıdır")]
        public int? CalisanSayisi { get; set; }

        [StringLength(100, ErrorMessage = "Müdür adı en fazla 100 karakter olabilir")]
        public string? MudurAdi { get; set; }

        [StringLength(100, ErrorMessage = "Müdür soyadı en fazla 100 karakter olabilir")]
        public string? MudurSoyadi { get; set; }

        [StringLength(100, ErrorMessage = "KYS Temsilcisi adı en fazla 100 karakter olabilir")]
        public string? KysTemsilcisi { get; set; }

        [StringLength(50, ErrorMessage = "Kurum kodu en fazla 50 karakter olabilir")]
        public string? KurumKodu { get; set; }

        public int? IlceId { get; set; }

        public bool Durum { get; set; }
    }
}

