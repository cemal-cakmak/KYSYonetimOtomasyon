using System.ComponentModel.DataAnnotations;

namespace KYSYonetim.DtoLayer.Dtos.Kullanici
{
    public class KullaniciUpdateDto
    {
        [Required]
        public int KullaniciId { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı zorunludur")]
        [StringLength(100, ErrorMessage = "Kullanıcı adı en fazla 100 karakter olabilir")]
        public string KullaniciAdi { get; set; }

        [Required(ErrorMessage = "Email zorunludur")]
        [StringLength(100, ErrorMessage = "Email en fazla 100 karakter olabilir")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
        public string Email { get; set; }

        [StringLength(100, MinimumLength = 8, ErrorMessage = "Şifre en az 8 karakter olmalıdır")]
        public string? Sifre { get; set; } // Boş bırakılırsa değiştirilmez

        public string? SifreTekrar { get; set; } // Boş bırakılırsa değiştirilmez (Compare kontrolü controller'da yapılıyor)

        [Required(ErrorMessage = "Rol zorunludur")]
        [StringLength(50, ErrorMessage = "Rol en fazla 50 karakter olabilir")]
        public string Rol { get; set; }

        [StringLength(100, ErrorMessage = "Ad en fazla 100 karakter olabilir")]
        public string? Ad { get; set; }

        [StringLength(100, ErrorMessage = "Soyad en fazla 100 karakter olabilir")]
        public string? Soyad { get; set; }

        public int? OkulId { get; set; }

        public bool AktifMi { get; set; }
    }
}

