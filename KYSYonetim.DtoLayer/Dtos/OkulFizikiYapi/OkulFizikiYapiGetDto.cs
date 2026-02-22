namespace KYSYonetim.DtoLayer.Dtos.OkulFizikiYapi
{
    public class OkulFizikiYapiGetDto
    {
        public int OkulFizikiYapiId { get; set; }
        public int OkulId { get; set; }
        public int? BinaSayisi { get; set; }
        public int? KatSayisi { get; set; }
        public int? SinifSayisi { get; set; }
        public bool? YemekhaneVarMi { get; set; }
        public bool? KantinVarMi { get; set; }
        public bool? SporSalonuVarMi { get; set; }
        public int? OtoparkKapasitesi { get; set; }
        public string? BahceAlani { get; set; }
        public int? LaboratuvarSayisi { get; set; }
        public int? KutuphaneSayisi { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime? GuncellemeTarihi { get; set; }
    }
}
