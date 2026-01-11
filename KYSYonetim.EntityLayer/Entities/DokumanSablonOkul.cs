using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("DokumanSablonOkullar")]
    public class DokumanSablonOkul
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SablonId { get; set; }

        [Required]
        public int OkulId { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("SablonId")]
        public virtual DokumanSablon? DokumanSablon { get; set; }

        [ForeignKey("OkulId")]
        public virtual Okul? Okul { get; set; }
    }
}

