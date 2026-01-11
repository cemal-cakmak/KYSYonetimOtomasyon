using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("Bildirimler")]
    public class Bildirim
    {
        [Key]
        public int BildirimId { get; set; }

        [Required]
        public int KullaniciId { get; set; }

        [Required]
        [StringLength(200)]
        public string Baslik { get; set; }

        [Required]
        [StringLength(1000)]
        public string Mesaj { get; set; }

        [StringLength(50)]
        public string Tip { get; set; } = "Bilgi"; // Bilgi, Uyarı, Başarı, Hata, Başvuru

        public bool OkunduMu { get; set; } = false;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        [StringLength(500)]
        public string? Link { get; set; } // Bildirime tıklandığında gidilecek sayfa

        // Navigation Properties
        [ForeignKey("KullaniciId")]
        public virtual Kullanici Kullanici { get; set; }
    }
}

