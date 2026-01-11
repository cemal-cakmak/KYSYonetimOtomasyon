using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulDegisiklikDegerlendirmeleri")]
    public class OkulDegisiklikDegerlendirme
    {
        [Key]
        public int OkulDegisiklikDegerlendirmeId { get; set; }

        [Required]
        public int OkulId { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellemeTarihi { get; set; }

        [StringLength(200)]
        public string? Hazirlayan { get; set; }

        [StringLength(200)]
        public string? Onaylayan { get; set; }

        [StringLength(50)]
        public string? Durum { get; set; } = "Taslak";

        // Navigation Properties
        [ForeignKey("OkulId")]
        public virtual Okul? Okul { get; set; }

        public virtual ICollection<OkulDegisiklikDegerlendirmeDetay> OkulDegisiklikDegerlendirmeDetaylar { get; set; } = new List<OkulDegisiklikDegerlendirmeDetay>();
    }
}

