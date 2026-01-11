using Microsoft.EntityFrameworkCore;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.Concrete
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }

        // DbSet'ler
        public DbSet<Okul> Okullar { get; set; }
        public DbSet<Basvuru> Basvurular { get; set; }
        public DbSet<Sablon> Sablonlar { get; set; }
        public DbSet<DinamikAlan> DinamikAlanlar { get; set; }
        public DbSet<OlusturulanDokuman> OlusturulanDokumanlar { get; set; }
        public DbSet<KlasorYapisi> KlasorYapilari { get; set; }
        public DbSet<BasvuruDurumLog> BasvuruDurumLoglar { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Ilce> Ilceler { get; set; }
        public DbSet<Bildirim> Bildirimler { get; set; }
        public DbSet<OtomatikAlan> OTOMATIKALANLAR { get; set; }
        public DbSet<DokumanTipi> DokumanTipleri { get; set; }
        public DbSet<Dokuman> Dokumanlar { get; set; }
        public DbSet<DokumanOnayGecmisi> DokumanOnayGecmisleri { get; set; }
        public DbSet<DokumanSablon> DokumanSablonlari { get; set; }
        public DbSet<DokumanSablonOkul> DokumanSablonOkullar { get; set; }
        public DbSet<SistemLog> SistemLoglari { get; set; }
        public DbSet<Mesaj> Mesajlar { get; set; }
        public DbSet<IcTetkikBelgesi> IcTetkikBelgeleri { get; set; }
        public DbSet<IcTetkikGorevlisi> IcTetkikGorevlileri { get; set; }
        public DbSet<IcTetkikGorevlisiBelge> IcTetkikGorevlisiBelgeleri { get; set; }
        public DbSet<IcTetkikGorevlisiAtama> IcTetkikGorevlisiAtamalari { get; set; }
        public DbSet<DokumanDegerlendirme> DokumanDegerlendirmeleri { get; set; }
        
        // Okul Bilgileri Tabloları
        public DbSet<OkulFizikiYapi> OkulFizikiYapilari { get; set; }
        public DbSet<OkulPersonelBilgisi> OkulPersonelBilgileri { get; set; }
        public DbSet<OkulIcPaydas> OkulIcPaydaslar { get; set; }
        public DbSet<OkulIcPaydasDetay> OkulIcPaydasDetaylari { get; set; }
        public DbSet<OkulDisPaydas> OkulDisPaydaslar { get; set; }
        public DbSet<OkulDisPaydasDetay> OkulDisPaydasDetaylari { get; set; }
        public DbSet<OkulİSGAlan> OkulİSGAlanlari { get; set; }
        public DbSet<OkulİSGAlanRiskliAlan> OkulİSGAlanRiskliAlanlar { get; set; }
        public DbSet<OkulİSGAlanAcilDurum> OkulİSGAlanAcilDurumlar { get; set; }
        public DbSet<OkulİSGAlanIlkyardimci> OkulİSGAlanIlkyardimcilar { get; set; }
        public DbSet<OkulYasalSartlar> OkulYasalSartlar { get; set; }
        public DbSet<OkulYasalSartlarDetay> OkulYasalSartlarDetaylari { get; set; }
        public DbSet<OkulIcDisHususIzleme> OkulIcDisHususIzlemeler { get; set; }
        public DbSet<OkulIcDisHususIzlemeDetay> OkulIcDisHususIzlemeDetaylari { get; set; }
        public DbSet<OkulIcDisHususDegerlendirme> OkulIcDisHususDegerlendirmeler { get; set; }
        public DbSet<OkulIcDisHususDegerlendirmeDetay> OkulIcDisHususDegerlendirmeDetaylari { get; set; }
        public DbSet<OkulIcPaydasAnket> OkulIcPaydasAnketler { get; set; }
        public DbSet<OkulIcPaydasAnketSoru> OkulIcPaydasAnketSorular { get; set; }
        public DbSet<OkulIcPaydasAnketCevap> OkulIcPaydasAnketCevaplar { get; set; }
        public DbSet<OkulDisPaydasAnket> OkulDisPaydasAnketler { get; set; }
        public DbSet<OkulDisPaydasAnketSoru> OkulDisPaydasAnketSorular { get; set; }
        public DbSet<OkulDisPaydasAnketCevap> OkulDisPaydasAnketCevaplar { get; set; }
        public DbSet<OkulIlgiliTarafAnalizi> OkulIlgiliTarafAnalizleri { get; set; }
        public DbSet<OkulIlgiliTarafAnaliziDetay> OkulIlgiliTarafAnaliziDetaylari { get; set; }
        public DbSet<OkulRiskDegerlendirme> OkulRiskDegerlendirmeleri { get; set; }
        public DbSet<OkulRiskDegerlendirmeDetay> OkulRiskDegerlendirmeDetaylari { get; set; }
        public DbSet<OkulDegisiklikDegerlendirme> OkulDegisiklikDegerlendirmeleri { get; set; }
        public DbSet<OkulDegisiklikDegerlendirmeDetay> OkulDegisiklikDegerlendirmeDetaylari { get; set; }
        public DbSet<OkulKaynakPlanlama> OkulKaynakPlanlamalari { get; set; }
        public DbSet<OkulKaynakPlanlamaDetay> OkulKaynakPlanlamaDetaylari { get; set; }
        public DbSet<OkulEkipmanEnvanteri> OkulEkipmanEnvanterleri { get; set; }
        public DbSet<OkulEkipmanEnvanteriDetay> OkulEkipmanEnvanteriDetaylari { get; set; }
        public DbSet<OkulEgitimIhtiyac> OkulEgitimIhtiyaclari { get; set; }
        public DbSet<OkulEgitimIhtiyacDetay> OkulEgitimIhtiyacDetaylari { get; set; }
        public DbSet<OkulIletisim> OkulIletisimleri { get; set; }
        public DbSet<OkulIletisimDetay> OkulIletisimDetaylari { get; set; }
        public DbSet<OkulDokumanKayitListesi> OkulDokumanKayitListeleri { get; set; }
        public DbSet<OkulDokumanKayitListesiDetay> OkulDokumanKayitListesiDetaylari { get; set; }
        public DbSet<OkulTatbikat> OkulTatbikatlar { get; set; }
        public DbSet<OkulTatbikatDetay> OkulTatbikatDetaylari { get; set; }
        public DbSet<OkulUygunsuzluk> OkulUygunsuzluklar { get; set; }
        public DbSet<OkulUygunsuzlukDetay> OkulUygunsuzlukDetaylari { get; set; }
        public DbSet<KurulumRehberi> KurulumRehberi { get; set; }
        public DbSet<KurulumRehberiAdim> KurulumRehberiAdimlar { get; set; }
        public DbSet<MenuAciklama> MenuAciklamalar { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Mesajlar tablosu için cascade delete sorununu çöz
            modelBuilder.Entity<Mesaj>()
                .HasOne(m => m.Gonderici)
                .WithMany()
                .HasForeignKey(m => m.GondericiId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Mesaj>()
                .HasOne(m => m.Alici)
                .WithMany()
                .HasForeignKey(m => m.AliciId)
                .OnDelete(DeleteBehavior.Restrict);

            // Okul Bilgileri 1-1 İlişkileri
            modelBuilder.Entity<OkulFizikiYapi>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulFizikiYapi)
                .HasForeignKey<OkulFizikiYapi>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OkulPersonelBilgisi>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulPersonelBilgisi)
                .HasForeignKey<OkulPersonelBilgisi>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OkulIcPaydas>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulIcPaydas)
                .HasForeignKey<OkulIcPaydas>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OkulDisPaydas>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulDisPaydas)
                .HasForeignKey<OkulDisPaydas>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OkulİSGAlan>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulİSGAlan)
                .HasForeignKey<OkulİSGAlan>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OkulYasalSartlar>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulYasalSartlar)
                .HasForeignKey<OkulYasalSartlar>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OkulIcDisHususIzleme>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulIcDisHususIzleme)
                .HasForeignKey<OkulIcDisHususIzleme>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            // OkulIcDisHususDegerlendirme - Okul ilişkisi (1-1)
            modelBuilder.Entity<OkulIcDisHususDegerlendirme>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulIcDisHususDegerlendirme)
                .HasForeignKey<OkulIcDisHususDegerlendirme>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            // OkulIcPaydasAnket - Okul ilişkisi (1-1)
            modelBuilder.Entity<OkulIcPaydasAnket>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulIcPaydasAnket)
                .HasForeignKey<OkulIcPaydasAnket>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            // OkulDisPaydasAnket - Okul ilişkisi (1-1)
            modelBuilder.Entity<OkulDisPaydasAnket>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulDisPaydasAnket)
                .HasForeignKey<OkulDisPaydasAnket>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            // OkulIlgiliTarafAnalizi - Okul ilişkisi (1-1)
            modelBuilder.Entity<OkulIlgiliTarafAnalizi>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulIlgiliTarafAnalizi)
                .HasForeignKey<OkulIlgiliTarafAnalizi>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            // OkulRiskDegerlendirme - Okul ilişkisi (1-1)
            modelBuilder.Entity<OkulRiskDegerlendirme>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulRiskDegerlendirme)
                .HasForeignKey<OkulRiskDegerlendirme>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            // OkulDegisiklikDegerlendirme - Okul ilişkisi (1-1)
            modelBuilder.Entity<OkulDegisiklikDegerlendirme>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulDegisiklikDegerlendirme)
                .HasForeignKey<OkulDegisiklikDegerlendirme>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            // OkulKaynakPlanlama - Okul ilişkisi (1-1)
            modelBuilder.Entity<OkulKaynakPlanlama>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulKaynakPlanlama)
                .HasForeignKey<OkulKaynakPlanlama>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            // OkulEkipmanEnvanteri - Okul ilişkisi (1-1)
            modelBuilder.Entity<OkulEkipmanEnvanteri>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulEkipmanEnvanteri)
                .HasForeignKey<OkulEkipmanEnvanteri>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OkulIletisim>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulIletisim)
                .HasForeignKey<OkulIletisim>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OkulDokumanKayitListesi>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulDokumanKayitListesi)
                .HasForeignKey<OkulDokumanKayitListesi>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OkulTatbikat>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulTatbikat)
                .HasForeignKey<OkulTatbikat>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            // OkulUygunsuzluk 1-1 İlişki
            modelBuilder.Entity<OkulUygunsuzluk>()
                .HasOne(o => o.Okul)
                .WithOne(ok => ok.OkulUygunsuzluk)
                .HasForeignKey<OkulUygunsuzluk>(o => o.OkulId)
                .OnDelete(DeleteBehavior.Cascade);

            // Kullanici - Okul ilişkisi (Many-to-One) - Okul silindiğinde OkulId NULL olur
            // NOT: Diğer ilişkiler (Basvuru, Dokuman, DokumanSablonOkul, OtomatikAlan, IcTetkikGorevlisiAtama)
            // ContextModelSnapshot'da zaten Cascade olarak tanımlı, bu yüzden burada tekrar tanımlanmıyor
            modelBuilder.Entity<Kullanici>()
                .HasOne(k => k.Okul)
                .WithMany()
                .HasForeignKey(k => k.OkulId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}

