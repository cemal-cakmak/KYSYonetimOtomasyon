using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulYasalSartlar")]
    public class OkulYasalSartlar
    {
        [Key]
        public int OkulYasalSartlarId { get; set; }

        [Required]
        public int OkulId { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellemeTarihi { get; set; }

        // Navigation Properties
        [ForeignKey("OkulId")]
        public virtual Okul? Okul { get; set; }

        public virtual ICollection<OkulYasalSartlarDetay> OkulYasalSartlarDetaylar { get; set; } = new List<OkulYasalSartlarDetay>();
    }
}

