using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulDisPaydasAnketler")]
    public class OkulDisPaydasAnket
    {
        [Key]
        public int OkulDisPaydasAnketId { get; set; }

        [Required]
        public int OkulId { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellemeTarihi { get; set; }

        // Navigation Properties
        [ForeignKey("OkulId")]
        public virtual Okul? Okul { get; set; }

        public virtual ICollection<OkulDisPaydasAnketSoru> OkulDisPaydasAnketSorular { get; set; } = new List<OkulDisPaydasAnketSoru>();
    }
}

