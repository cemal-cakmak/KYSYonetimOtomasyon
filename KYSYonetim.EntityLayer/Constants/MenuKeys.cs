namespace KYSYonetim.EntityLayer.Constants
{
    public static class MenuKeys
    {
        // 1. Okul Bilgileri
        public const string FizikiYapi = "1_OkulBilgileri_FizikiYapi";
        public const string PersonelBilgisi = "1_OkulBilgileri_PersonelBilgisi";
        public const string EkipmanEnvanteri = "1_OkulBilgileri_EkipmanEnvanteri";

        // 2. Yasal Çerçeve
        public const string YasalSartlar = "2_YasalCerceve_YasalSartlar";

        // 3. Paydaşlar
        public const string IcPaydas = "3_Paydaslar_IcPaydas";
        public const string DisPaydas = "3_Paydaslar_DisPaydas";
        public const string IlgiliTarafAnalizi = "3_Paydaslar_IlgiliTarafAnalizi";

        // 4. Kuruluşun Bağlamı
        public const string IcDisHususIzleme = "4_KurulusunBaglami_IcDisHususIzleme";
        public const string IcDisHususDegerlendirme = "4_KurulusunBaglami_IcDisHususDegerlendirme";

        // 5. Görüş ve Geri Bildirim
        public const string IcPaydasAnket = "5_GorusGeriBildirim_IcPaydasAnket";
        public const string DisPaydasAnket = "5_GorusGeriBildirim_DisPaydasAnket";

        // 6. Risk ve Planlama
        public const string RiskDegerlendirme = "6_RiskPlanlama_RiskDegerlendirme";
        public const string DegisiklikDegerlendirme = "6_RiskPlanlama_DegisiklikDegerlendirme";
        public const string KaynakPlanlama = "6_RiskPlanlama_KaynakPlanlama";
        public const string EgitimIhtiyac = "6_RiskPlanlama_EgitimIhtiyac";

        // 7. Yönetim ve Kontrol
        public const string Iletisim = "7_YonetimKontrol_Iletisim";
        public const string DokumanKayitListesi = "7_YonetimKontrol_DokumanKayitListesi";

        // 8. Uygulama, Kontrol, İyileştirme
        public const string Tatbikat = "8_UygulamaKontrolIyilestirme_Tatbikat";
        public const string Uygunsuzluk = "8_UygulamaKontrolIyilestirme_Uygunsuzluk";
        public const string ISGAlan = "8_UygulamaKontrolIyilestirme_ISGAlan";

        // Helper method - Tüm menü key'lerini ve adlarını döndürür
        public static Dictionary<string, (string MenuAdi, string AnaMenuAdi)> GetAllKeys()
        {
            return new Dictionary<string, (string, string)>
            {
                // 1. Okul Bilgileri
                { FizikiYapi, ("Fiziki Yapı", "1. Okul Bilgileri") },
                { PersonelBilgisi, ("Personel Bilgisi", "1. Okul Bilgileri") },
                { EkipmanEnvanteri, ("Ekipman Envanteri", "1. Okul Bilgileri") },

                // 2. Yasal Çerçeve
                { YasalSartlar, ("Yasal Şartlar", "2. Yasal Çerçeve") },

                // 3. Paydaşlar
                { IcPaydas, ("İç Paydaş", "3. Paydaşlar") },
                { DisPaydas, ("Dış Paydaş", "3. Paydaşlar") },
                { IlgiliTarafAnalizi, ("İlgili Taraf Analizi", "3. Paydaşlar") },

                // 4. Kuruluşun Bağlamı
                { IcDisHususIzleme, ("İç ve Dış Hususlar İzleme", "4. Kuruluşun Bağlamı") },
                { IcDisHususDegerlendirme, ("İç ve Dış Hususlar Değerlendirme", "4. Kuruluşun Bağlamı") },

                // 5. Görüş ve Geri Bildirim
                { IcPaydasAnket, ("İç Paydaş Anketi", "5. Görüş ve Geri Bildirim") },
                { DisPaydasAnket, ("Dış Paydaş Anketi", "5. Görüş ve Geri Bildirim") },

                // 6. Risk ve Planlama
                { RiskDegerlendirme, ("Risk Değerlendirme", "6. Risk ve Planlama") },
                { DegisiklikDegerlendirme, ("Değişiklik Değerlendirme", "6. Risk ve Planlama") },
                { KaynakPlanlama, ("Kaynak Planlama", "6. Risk ve Planlama") },
                { EgitimIhtiyac, ("Eğitim İhtiyaç", "6. Risk ve Planlama") },

                // 7. Yönetim ve Kontrol
                { Iletisim, ("İletişim", "7. Yönetim ve Kontrol") },
                { DokumanKayitListesi, ("Doküman ve Kayıt Listesi", "7. Yönetim ve Kontrol") },

                // 8. Uygulama, Kontrol, İyileştirme
                { Tatbikat, ("Tatbikat", "8. Uygulama, Kontrol, İyileştirme") },
                { Uygunsuzluk, ("Uygunsuzluk", "8. Uygulama, Kontrol, İyileştirme") },
                { ISGAlan, ("İSG Alan", "8. Uygulama, Kontrol, İyileştirme") }
            };
        }

        // Ana menülere göre gruplama
        public static Dictionary<string, List<(string Key, string MenuAdi)>> GetGroupedByAnaMenu()
        {
            var allKeys = GetAllKeys();
            var grouped = new Dictionary<string, List<(string, string)>>();

            foreach (var kvp in allKeys)
            {
                var anaMenu = kvp.Value.AnaMenuAdi;
                if (!grouped.ContainsKey(anaMenu))
                {
                    grouped[anaMenu] = new List<(string, string)>();
                }
                grouped[anaMenu].Add((kvp.Key, kvp.Value.MenuAdi));
            }

            return grouped;
        }
    }
}

