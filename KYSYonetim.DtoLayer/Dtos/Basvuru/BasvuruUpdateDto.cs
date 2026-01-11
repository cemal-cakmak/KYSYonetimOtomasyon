using System.ComponentModel.DataAnnotations;

namespace KYSYonetim.DtoLayer.Dtos.Basvuru
{
    public class BasvuruUpdateDto
    {
        [Required]
        public int BasvuruId { get; set; }

        [Required(ErrorMessage = "Okul ID zorunludur")]
        public int OkulId { get; set; }

        [StringLength(50, ErrorMessage = "Başvuru no en fazla 50 karakter olabilir")]
        public string? BasvuruNo { get; set; }

        [StringLength(50, ErrorMessage = "Durum en fazla 50 karakter olabilir")]
        public string Durum { get; set; }

        [StringLength(1000, ErrorMessage = "Notlar en fazla 1000 karakter olabilir")]
        public string? Notlar { get; set; }
    }
}

