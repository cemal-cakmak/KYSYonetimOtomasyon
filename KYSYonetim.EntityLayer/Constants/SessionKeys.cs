namespace KYSYonetim.EntityLayer.Constants
{
    /// <summary>
    /// Session anahtarları - tüm session key string'leri buradan yönetilir.
    /// </summary>
    public static class SessionKeys
    {
        public const string KullaniciId = "KullaniciId";
        public const string IcTetkikGorevlisiId = "IcTetkikGorevlisiId";
        public const string Rol = "Rol";
        public const string GuvenlikKodu = "GuvenlikKodu";
        public const string KullaniciAdi = "KullaniciAdi";
        public const string Ad = "Ad";
        public const string Soyad = "Soyad";
        public const string Email = "Email";
        public const string OkulId = "OkulId";
        public const string SeciliOkulId = "SeciliOkulId";
        public const string SeciliOkulAdi = "SeciliOkulAdi";
        /// <summary>Şifre sıfırlama token anahtarı öneki. Kullanım: SifreSifirlaTokenPrefix + kullaniciId</summary>
        public const string SifreSifirlaTokenPrefix = "SifreSifirlaToken_";
        public const string SifreSifirlaKullaniciId = "SifreSifirlaKullaniciId";
        public const string ErrorMessage = "ErrorMessage";
    }
}
