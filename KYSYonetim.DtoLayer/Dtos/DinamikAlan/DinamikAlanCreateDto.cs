using System.ComponentModel.DataAnnotations;

namespace KYSYonetim.DtoLayer.Dtos.DinamikAlan
{
    public class DinamikAlanCreateDto
    {
        [Required(ErrorMessage = "Şablon ID zorunludur")]
        public int SablonId { get; set; }

        [Required(ErrorMessage = "Alan adı zorunludur")]
        [StringLength(100, ErrorMessage = "Alan adı en fazla 100 karakter olabilir")]
        public string AlanAdi { get; set; }

        [StringLength(50, ErrorMessage = "Alan tipi en fazla 50 karakter olabilir")]
        public string? AlanTipi { get; set; }

        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir")]
        public string? Aciklama { get; set; }
    }
}

