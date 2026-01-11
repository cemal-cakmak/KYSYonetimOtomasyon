using AutoMapper;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DtoLayer.Dtos.IcTetkikGorevlisi;
using KYSYonetim.DtoLayer.Dtos.DokumanDegerlendirme;
using KYSYonetim.DtoLayer.Dtos.IcTetkikGorevlisiAtama;
using KYSYonetim.DtoLayer.Dtos.IcTetkikGorevlisiBelge;
using KYSYonetim.DtoLayer.Dtos.Kullanici;
using KYSYonetim.DtoLayer.Dtos.Okul;

namespace KYSYonetimOtomasyonWebUI.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // IcTetkikGorevlisi Mappings
            CreateMap<IcTetkikGorevlisi, IcTetkikGorevlisiGetDto>()
                .ForMember(dest => dest.BelgeSayisi, opt => opt.MapFrom(src => src.IcTetkikGorevlisiBelgeler.Count))
                .ForMember(dest => dest.AktifAtamaSayisi, opt => opt.MapFrom(src => src.Atamalar.Count(a => a.Durum == "Aktif")));
            
            CreateMap<IcTetkikGorevlisiCreateDto, IcTetkikGorevlisi>()
                .ForMember(dest => dest.OlusturmaTarihi, opt => opt.MapFrom(src => DateTime.Now));
            
            CreateMap<IcTetkikGorevlisiUpdateDto, IcTetkikGorevlisi>()
                .ForMember(dest => dest.GuncellemeTarihi, opt => opt.MapFrom(src => DateTime.Now));

            // DokumanDegerlendirme Mappings
            CreateMap<DokumanDegerlendirme, DokumanDegerlendirmeGetDto>()
                .ForMember(dest => dest.DokumanAdi, opt => opt.MapFrom(src => src.Dokuman != null ? src.Dokuman.DokumanAdi : null))
                .ForMember(dest => dest.GorevlisiAdi, opt => opt.MapFrom(src => src.IcTetkikGorevlisi != null ? src.IcTetkikGorevlisi.Ad : null))
                .ForMember(dest => dest.GorevlisiSoyadi, opt => opt.MapFrom(src => src.IcTetkikGorevlisi != null ? src.IcTetkikGorevlisi.Soyad : null));
            
            CreateMap<DokumanDegerlendirmeCreateDto, DokumanDegerlendirme>()
                .ForMember(dest => dest.OlusturmaTarihi, opt => opt.MapFrom(src => DateTime.Now));
            
            CreateMap<DokumanDegerlendirmeUpdateDto, DokumanDegerlendirme>()
                .ForMember(dest => dest.GuncellemeTarihi, opt => opt.MapFrom(src => DateTime.Now));

            // IcTetkikGorevlisiAtama Mappings
            CreateMap<IcTetkikGorevlisiAtama, IcTetkikGorevlisiAtamaGetDto>()
                .ForMember(dest => dest.OkulAdi, opt => opt.MapFrom(src => src.Okul != null ? src.Okul.OkulAdi : null))
                .ForMember(dest => dest.GorevlisiAdi, opt => opt.MapFrom(src => src.IcTetkikGorevlisi != null ? src.IcTetkikGorevlisi.Ad : null))
                .ForMember(dest => dest.GorevlisiSoyadi, opt => opt.MapFrom(src => src.IcTetkikGorevlisi != null ? src.IcTetkikGorevlisi.Soyad : null))
                .ForMember(dest => dest.AtayanKullaniciAdi, opt => opt.MapFrom(src => src.AtayanKullanici != null ? src.AtayanKullanici.KullaniciAdi : null));
            
            CreateMap<IcTetkikGorevlisiAtamaCreateDto, IcTetkikGorevlisiAtama>()
                .ForMember(dest => dest.AtamaTarihi, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.OlusturmaTarihi, opt => opt.MapFrom(src => DateTime.Now));
            
            CreateMap<IcTetkikGorevlisiAtamaUpdateDto, IcTetkikGorevlisiAtama>()
                .ForMember(dest => dest.GuncellemeTarihi, opt => opt.MapFrom(src => DateTime.Now));

            // IcTetkikGorevlisiBelge Mappings
            CreateMap<IcTetkikGorevlisiBelge, IcTetkikGorevlisiBelgeGetDto>()
                .ForMember(dest => dest.GorevlisiAdi, opt => opt.MapFrom(src => src.IcTetkikGorevlisi != null ? src.IcTetkikGorevlisi.Ad : null))
                .ForMember(dest => dest.GorevlisiSoyadi, opt => opt.MapFrom(src => src.IcTetkikGorevlisi != null ? src.IcTetkikGorevlisi.Soyad : null))
                .ForMember(dest => dest.BelgeAdi, opt => opt.MapFrom(src => src.Belge != null ? src.Belge.BelgeAdi : null));
            
            CreateMap<IcTetkikGorevlisiBelgeCreateDto, IcTetkikGorevlisiBelge>()
                .ForMember(dest => dest.OlusturmaTarihi, opt => opt.MapFrom(src => DateTime.Now));
            
            CreateMap<IcTetkikGorevlisiBelgeUpdateDto, IcTetkikGorevlisiBelge>();

            // Kullanici Mappings (mevcut DTO'lar için)
            CreateMap<Kullanici, KullaniciGetDto>()
                .ForMember(dest => dest.OkulAdi, opt => opt.MapFrom(src => src.Okul != null ? src.Okul.OkulAdi : null));
            
            CreateMap<KullaniciCreateDto, Kullanici>()
                .ForMember(dest => dest.SifreHash, opt => opt.MapFrom(src => src.Sifre)) // Şifre hashleme yok, direkt kaydediliyor
                .ForMember(dest => dest.OlusturmaTarihi, opt => opt.MapFrom(src => DateTime.Now));
            
            CreateMap<KullaniciUpdateDto, Kullanici>();

            // Okul Mappings (mevcut DTO'lar için)
            CreateMap<Okul, OkulGetDto>();
            
            CreateMap<OkulCreateDto, Okul>()
                .ForMember(dest => dest.OlusturmaTarihi, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Durum, opt => opt.MapFrom(src => true));
            
            CreateMap<OkulUpdateDto, Okul>();
        }
    }
}

