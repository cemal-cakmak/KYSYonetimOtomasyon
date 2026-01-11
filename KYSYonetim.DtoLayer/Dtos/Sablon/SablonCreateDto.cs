using System.ComponentModel.DataAnnotations;

namespace KYSYonetim.DtoLayer.Dtos.Sablon
{
    public class SablonCreateDto
    {
        [Required(ErrorMessage = "Şablon adı zorunludur")]
        [StringLength(200, ErrorMessage = "Şablon adı en fazla 200 karakter olabilir")]
        public string SablonAdi { get; set; }

        [StringLength(500, ErrorMessage = "Şablon dosya yolu en fazla 500 karakter olabilir")]
        public string? SablonDosyaYolu { get; set; }

        [StringLength(50, ErrorMessage = "Şablon tipi en fazla 50 karakter olabilir")]
        public string? SablonTipi { get; set; }

        [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir")]
        public string? Aciklama { get; set; }

        public bool AktifMi { get; set; } = true;
    }
}

