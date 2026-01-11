using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("DokumanDegerlendirmeleri")]
    public class DokumanDegerlendirme
    {
        [Key]
        public int DegerlendirmeId { get; set; }

        [Required]
        public int DokumanId { get; set; }

        [Required]
        public int IcTetkikGorevlisiId { get; set; }

        [StringLength(50)]
        public string Durum { get; set; } = "Beklemede"; // Beklemede, İncelendi, Onaylandi, Reddedildi, DuzeltmeGerekli

        [Column(TypeName = "nvarchar(MAX)")]
        public string? Notlar { get; set; } // Değerlendirme notları

        [Column(TypeName = "nvarchar(MAX)")]
        public string? DuzeltmeNotlari { get; set; } // Düzeltme gereken noktalar

        public DateTime? IncelemeTarihi { get; set; }

        public DateTime? OnayTarihi { get; set; }

        public DateTime? RedTarihi { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellemeTarihi { get; set; }

        // Navigation Properties
        [ForeignKey("DokumanId")]
        public virtual Dokuman? Dokuman { get; set; }

        [ForeignKey("IcTetkikGorevlisiId")]
        public virtual IcTetkikGorevlisi? IcTetkikGorevlisi { get; set; }
    }
}

