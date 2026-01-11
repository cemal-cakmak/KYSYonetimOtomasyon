using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulIcPaydasAnketSorular")]
    public class OkulIcPaydasAnketSoru
    {
        [Key]
        public int OkulIcPaydasAnketSoruId { get; set; }

        [Required]
        public int OkulIcPaydasAnketId { get; set; }

        [Required]
        [StringLength(1000)]
        public string SoruMetni { get; set; }

        public int SiraNo { get; set; } = 1;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulIcPaydasAnketId")]
        public virtual OkulIcPaydasAnket? OkulIcPaydasAnket { get; set; }

        public virtual ICollection<OkulIcPaydasAnketCevap> OkulIcPaydasAnketCevaplar { get; set; } = new List<OkulIcPaydasAnketCevap>();
    }
}

