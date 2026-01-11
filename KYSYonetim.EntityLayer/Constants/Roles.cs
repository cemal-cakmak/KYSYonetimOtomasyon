namespace KYSYonetim.EntityLayer.Constants
{
    /// <summary>
    /// Sistemde kullanılan rol sabitleri
    /// Tüm rol string'leri buradan yönetilir
    /// </summary>
    public static class Roles
    {
        /// <summary>
        /// Admin rolü - Sistem yöneticisi
        /// </summary>
        public const string Admin = "Admin";

        /// <summary>
        /// Okul Yetkilisi rolü - Okul yöneticisi
        /// </summary>
        public const string OkulYetkilisi = "OkulYetkilisi";

        /// <summary>
        /// İç Tetkik Görevlisi rolü - İç tetkik yapan görevli
        /// </summary>
        public const string IcTetkikGorevlisi = "IcTetkikGorevlisi";

        /// <summary>
        /// Tüm rolleri döndürür
        /// </summary>
        public static List<string> GetAll()
        {
            return new List<string>
            {
                Admin,
                OkulYetkilisi,
                IcTetkikGorevlisi
            };
        }

        /// <summary>
        /// Rol geçerli mi kontrol eder
        /// </summary>
        public static bool IsValid(string rol)
        {
            if (string.IsNullOrWhiteSpace(rol))
                return false;

            return GetAll().Contains(rol);
        }
    }
}

