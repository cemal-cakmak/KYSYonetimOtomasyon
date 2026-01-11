using System.ComponentModel.DataAnnotations;

namespace KYSYonetim.DtoLayer.Dtos.IcTetkikGorevlisiAtama
{
    public class IcTetkikGorevlisiAtamaUpdateDto
    {
        [Required]
        public int AtamaId { get; set; }

        [Required(ErrorMessage = "Okul ID zorunludur")]
        public int OkulId { get; set; }

        [Required(ErrorMessage = "İç Tetkik Görevlisi ID zorunludur")]
        public int IcTetkikGorevlisiId { get; set; }

        public DateTime? BitisTarihi { get; set; }

        [StringLength(50, ErrorMessage = "Durum en fazla 50 karakter olabilir")]
        public string Durum { get; set; } = "Aktif";

        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir")]
        public string? Aciklama { get; set; }
    }
}

