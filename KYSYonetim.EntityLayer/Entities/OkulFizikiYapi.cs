using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulFizikiYapilari")]
    public class OkulFizikiYapi
    {
        [Key]
        public int OkulFizikiYapiId { get; set; }

        [Required]
        public int OkulId { get; set; }

        public int? BinaSayisi { get; set; }

        public int? KatSayisi { get; set; }

        public int? SinifSayisi { get; set; }

        public bool? YemekhaneVarMi { get; set; }

        public bool? KantinVarMi { get; set; }

        public bool? SporSalonuVarMi { get; set; }

        // Önerilen ek alanlar
        public int? OtoparkKapasitesi { get; set; }

        [StringLength(200)]
        public string? BahceAlani { get; set; } // m² cinsinden

        public int? LaboratuvarSayisi { get; set; }

        public int? KutuphaneSayisi { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellemeTarihi { get; set; }

        // Navigation Properties
        [ForeignKey("OkulId")]
        public virtual Okul? Okul { get; set; }
    }
}

