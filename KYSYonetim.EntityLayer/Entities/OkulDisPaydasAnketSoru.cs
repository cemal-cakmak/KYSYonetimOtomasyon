using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulDisPaydasAnketSorular")]
    public class OkulDisPaydasAnketSoru
    {
        [Key]
        public int OkulDisPaydasAnketSoruId { get; set; }

        [Required]
        public int OkulDisPaydasAnketId { get; set; }

        [Required]
        [StringLength(1000)]
        public string SoruMetni { get; set; }

        public int SiraNo { get; set; } = 1;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulDisPaydasAnketId")]
        public virtual OkulDisPaydasAnket? OkulDisPaydasAnket { get; set; }

        public virtual ICollection<OkulDisPaydasAnketCevap> OkulDisPaydasAnketCevaplar { get; set; } = new List<OkulDisPaydasAnketCevap>();
    }
}

