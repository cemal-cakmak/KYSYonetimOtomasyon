using System.Text.RegularExpressions;

namespace KYSYonetimOtomasyonWebUI.Helpers
{
    public static class SifrePolitikasiHelper
    {
        /// <summary>
        /// Şifre politikası kontrolü yapar
        /// </summary>
        /// <param name="sifre">Kontrol edilecek şifre</param>
        /// <param name="hataMesaji">Hata mesajı (out parameter)</param>
        /// <returns>Şifre geçerliyse true, değilse false</returns>
        public static bool SifreGecerliMi(string sifre, out string hataMesaji)
        {
            hataMesaji = "";

            if (string.IsNullOrWhiteSpace(sifre))
            {
                hataMesaji = "Şifre boş olamaz.";
                return false;
            }

            // Minimum 8 karakter
            if (sifre.Length < 8)
            {
                hataMesaji = "Şifre en az 8 karakter olmalıdır.";
                return false;
            }

            // En az bir büyük harf
            if (!Regex.IsMatch(sifre, @"[A-Z]"))
            {
                hataMesaji = "Şifre en az bir büyük harf içermelidir.";
                return false;
            }

            // En az bir küçük harf
            if (!Regex.IsMatch(sifre, @"[a-z]"))
            {
                hataMesaji = "Şifre en az bir küçük harf içermelidir.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Şifre politikası gereksinimlerini metin olarak döndürür
        /// </summary>
        public static string SifreGereksinimleri()
        {
            return "Şifre gereksinimleri:\n" +
                   "• En az 8 karakter\n" +
                   "• En az bir büyük harf (A-Z)\n" +
                   "• En az bir küçük harf (a-z)";
        }
    }
}

