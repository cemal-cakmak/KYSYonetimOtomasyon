using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using KYSYonetim.EntityLayer.Constants;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("Kullanicilar")]
    public class Kullanici
    {
        [Key]
        public int KullaniciId { get; set; }

        [Required]
        [StringLength(100)]
        public string KullaniciAdi { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(255)]
        public string SifreHash { get; set; }

        [Required]
        [StringLength(50)]
        public string Rol { get; set; } = Roles.OkulYetkilisi; // Admin, OkulYetkilisi, IcTetkikGorevlisi

        [StringLength(100)]
        public string? Ad { get; set; }

        [StringLength(100)]
        public string? Soyad { get; set; }

        public int? OkulId { get; set; } // Okul yetkilisi için

        public bool AktifMi { get; set; } = true;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime? SonGirisTarihi { get; set; }

        public bool IlkGirisMi { get; set; } = true; // İlk giriş kontrolü için (sadece OkulYetkilisi için kullanılacak)

        // Navigation Properties
        [ForeignKey("OkulId")]
        public virtual Okul? Okul { get; set; }
    }
}

