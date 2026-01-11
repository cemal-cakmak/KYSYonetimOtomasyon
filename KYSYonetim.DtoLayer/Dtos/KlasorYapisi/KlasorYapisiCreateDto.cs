using System.ComponentModel.DataAnnotations;

namespace KYSYonetim.DtoLayer.Dtos.KlasorYapisi
{
    public class KlasorYapisiCreateDto
    {
        [Required(ErrorMessage = "Klasör adı zorunludur")]
        [StringLength(200, ErrorMessage = "Klasör adı en fazla 200 karakter olabilir")]
        public string KlasorAdi { get; set; }

        public int SiraNo { get; set; }

        public int? UstKlasorId { get; set; }

        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir")]
        public string? Aciklama { get; set; }

        public bool AktifMi { get; set; } = true;
    }
}

