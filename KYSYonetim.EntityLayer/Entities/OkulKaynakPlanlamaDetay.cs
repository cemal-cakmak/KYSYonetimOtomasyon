using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulKaynakPlanlamaDetaylari")]
    public class OkulKaynakPlanlamaDetay
    {
        [Key]
        public int OkulKaynakPlanlamaDetayId { get; set; }

        [Required]
        public int OkulKaynakPlanlamaId { get; set; }

        [StringLength(200)]
        public string? KaynakTuru { get; set; }

        [StringLength(1000)]
        public string? IhtiyacTanimi { get; set; }

        [StringLength(200)]
        public string? Sorumlu { get; set; }

        public DateTime? BaslangicTarihi { get; set; }

        public DateTime? BitisTarihi { get; set; }

        [StringLength(500)]
        public string? IzlemeYontemi { get; set; }

        [StringLength(50)]
        public string? Durum { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulKaynakPlanlamaId")]
        public virtual OkulKaynakPlanlama? OkulKaynakPlanlama { get; set; }
    }
}

