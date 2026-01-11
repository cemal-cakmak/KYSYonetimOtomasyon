using System.ComponentModel.DataAnnotations;

namespace KYSYonetim.DtoLayer.Dtos.IcTetkikGorevlisiBelge
{
    public class IcTetkikGorevlisiBelgeUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "İç Tetkik Görevlisi ID zorunludur")]
        public int IcTetkikGorevlisiId { get; set; }

        [Required(ErrorMessage = "Belge ID zorunludur")]
        public int BelgeId { get; set; }

        [StringLength(200, ErrorMessage = "Belge numarası en fazla 200 karakter olabilir")]
        public string? BelgeNo { get; set; }

        public DateTime? BelgeTarihi { get; set; }

        [StringLength(200, ErrorMessage = "Belge veren kurum en fazla 200 karakter olabilir")]
        public string? BelgeVerenKurum { get; set; }

        [StringLength(500, ErrorMessage = "Notlar en fazla 500 karakter olabilir")]
        public string? Notlar { get; set; }
    }
}

