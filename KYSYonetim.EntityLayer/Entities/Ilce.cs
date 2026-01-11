using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("Ilceler")]
    public class Ilce
    {
        [Key]
        public int IlceId { get; set; }

        [Required]
        [StringLength(100)]
        public string IlceAdi { get; set; }

        public bool AktifMi { get; set; } = true;

        // Navigation Properties
        public virtual ICollection<Okul> Okullar { get; set; } = new List<Okul>();
    }
}

