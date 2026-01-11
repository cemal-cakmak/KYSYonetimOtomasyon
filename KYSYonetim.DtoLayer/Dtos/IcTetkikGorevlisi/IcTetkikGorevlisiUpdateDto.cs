using System.ComponentModel.DataAnnotations;

namespace KYSYonetim.DtoLayer.Dtos.IcTetkikGorevlisi
{
    public class IcTetkikGorevlisiUpdateDto
    {
        [Required]
        public int IcTetkikGorevlisiId { get; set; }

        [Required(ErrorMessage = "Ad zorunludur")]
        [StringLength(100, ErrorMessage = "Ad en fazla 100 karakter olabilir")]
        public string Ad { get; set; }

        [Required(ErrorMessage = "Soyad zorunludur")]
        [StringLength(100, ErrorMessage = "Soyad en fazla 100 karakter olabilir")]
        public string Soyad { get; set; }

        [Required(ErrorMessage = "Email zorunludur")]
        [StringLength(100, ErrorMessage = "Email en fazla 100 karakter olabilir")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
        public string Email { get; set; }

        [StringLength(255, ErrorMessage = "Şifre en fazla 255 karakter olabilir")]
        public string? Sifre { get; set; }

        [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir")]
        public string? Telefon { get; set; }

        [StringLength(500, ErrorMessage = "Adres en fazla 500 karakter olabilir")]
        public string? Adres { get; set; }

        [StringLength(200, ErrorMessage = "Unvan en fazla 200 karakter olabilir")]
        public string? Unvan { get; set; }

        [StringLength(500, ErrorMessage = "Notlar en fazla 500 karakter olabilir")]
        public string? Notlar { get; set; }

        public bool AktifMi { get; set; } = true;
    }
}

