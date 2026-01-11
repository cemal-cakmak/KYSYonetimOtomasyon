using System.ComponentModel.DataAnnotations;

namespace KYSYonetim.DtoLayer.Dtos.DokumanDegerlendirme
{
    public class DokumanDegerlendirmeUpdateDto
    {
        [Required]
        public int DegerlendirmeId { get; set; }

        [Required(ErrorMessage = "Doküman ID zorunludur")]
        public int DokumanId { get; set; }

        [Required(ErrorMessage = "İç Tetkik Görevlisi ID zorunludur")]
        public int IcTetkikGorevlisiId { get; set; }

        [StringLength(50, ErrorMessage = "Durum en fazla 50 karakter olabilir")]
        public string Durum { get; set; } = "Beklemede";

        public string? Notlar { get; set; }

        public string? DuzeltmeNotlari { get; set; }
    }
}

