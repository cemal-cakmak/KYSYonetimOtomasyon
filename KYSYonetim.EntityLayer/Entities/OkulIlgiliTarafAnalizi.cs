using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulIlgiliTarafAnalizleri")]
    public class OkulIlgiliTarafAnalizi
    {
        [Key]
        public int OkulIlgiliTarafAnaliziId { get; set; }

        [Required]
        public int OkulId { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellemeTarihi { get; set; }

        // Navigation Properties
        [ForeignKey("OkulId")]
        public virtual Okul? Okul { get; set; }

        public virtual ICollection<OkulIlgiliTarafAnaliziDetay> OkulIlgiliTarafAnaliziDetaylar { get; set; } = new List<OkulIlgiliTarafAnaliziDetay>();
    }
}

