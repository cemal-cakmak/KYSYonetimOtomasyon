using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulDisPaydasAnketCevaplar")]
    public class OkulDisPaydasAnketCevap
    {
        [Key]
        public int OkulDisPaydasAnketCevapId { get; set; }

        [Required]
        public int OkulDisPaydasAnketSoruId { get; set; }

        [Required]
        [Range(1, 5)]
        public int CevapDegeri { get; set; } // 1-5 arası Likert ölçeği

        [StringLength(200)]
        public string? CevaplayanAdi { get; set; }

        [StringLength(100)]
        public string? CevaplayanTipi { get; set; } // Veli, Toplum, Belediye, STK, vb.

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulDisPaydasAnketSoruId")]
        public virtual OkulDisPaydasAnketSoru? OkulDisPaydasAnketSoru { get; set; }
    }
}

