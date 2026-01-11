using System.ComponentModel.DataAnnotations;

namespace KYSYonetim.DtoLayer.Dtos.Kullanici
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Kullanıcı adı zorunludur")]
        [Display(Name = "Kullanıcı Adı")]
        public string KullaniciAdi { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Sifre { get; set; }

        [Required(ErrorMessage = "Güvenlik kodu gereklidir")]
        [Display(Name = "Güvenlik Kodu")]
        public string GuvenlikKodu { get; set; }

        [Display(Name = "Beni Hatırla")]
        public bool RememberMe { get; set; }
    }
}

