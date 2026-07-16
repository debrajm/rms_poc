using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

    public class Meterimportdump : BaseEntity
    {
        public long Id { get; set; }
        public string Msn { get; set; } = string.Empty;
        public string? Makeofmeter { get; set; }
        public string? Phase { get; set; }
        public string? Type { get; set; }
        public decimal? Accuracyclass { get; set; }
        public long? Displaydigit { get; set; }
        public string? Currentrating {  get; set; }
        public string? Protocol { get; set; }
        public string? Ib {  get; set; }
        public string? Imax { get; set; }
        public string? Volume { get; set; }
        public string? Qmin { get; set; }
        public string? Qt { get; set; }
        public string? Qmax { get; set; }
        public string? Pmax { get; set; }
        public string? Communicationtype { get; set; }
        public string? Status { get; set; }
        public string? Utilitytype { get; set; }
        public bool? Isvalidate { get; set; }
        public bool? Isapprove { get; set; }
        public int? Isprocess { get; set; }
        public string? ValidationMessage { get; set; }
        public decimal? MF { get; set; }
        public decimal? InitialReading { get; set; }
}

