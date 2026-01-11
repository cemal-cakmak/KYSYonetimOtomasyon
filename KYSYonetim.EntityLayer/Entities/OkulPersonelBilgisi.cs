using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulPersonelBilgileri")]
    public class OkulPersonelBilgisi
    {
        [Key]
        public int OkulPersonelBilgisiId { get; set; }

        [Required]
        public int OkulId { get; set; }

        public int? OgretmenSayisi { get; set; }

        public int? IdareciSayisi { get; set; }

        public int? HizmetliSayisi { get; set; }

        // Önerilen ek alanlar
        public int? MemurSayisi { get; set; }

        public int? GuvenlikGorevlisiSayisi { get; set; }

        public int? PsikologSayisi { get; set; }

        public int? RehberOgretmenSayisi { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellemeTarihi { get; set; }

        // Navigation Properties
        [ForeignKey("OkulId")]
        public virtual Okul? Okul { get; set; }
    }
}

