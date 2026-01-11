using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("IcTetkikBelgeleri")]
    public class IcTetkikBelgesi
    {
        [Key]
        public int BelgeId { get; set; }

        [Required]
        [StringLength(200)]
        public string BelgeAdi { get; set; }

        [StringLength(500)]
        public string? Aciklama { get; set; }

        public int SiraNo { get; set; }

        public bool AktifMi { get; set; } = true;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        public virtual ICollection<IcTetkikGorevlisiBelge> IcTetkikGorevlisiBelgeler { get; set; } = new List<IcTetkikGorevlisiBelge>();
    }
}

