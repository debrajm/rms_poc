using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using System.ComponentModel.DataAnnotations.Schema;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class MeterDumpViewModel
    {
        public long Id { get; set; }
        public string? Msn { get; set; }
        public string? Makeofmeter { get; set; }
        public string? Phase { get; set; }
        public string? Type { get; set; }
        public decimal? Accuracyclass { get; set; }
        public long? Displaydigit { get; set; }
        public string? Currentrating { get; set; }
        public string? Protocol { get; set; }
        public string? Ib { get; set; }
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
        public int TotalRowNo { get; set; }
    }

    
    public class MeterImportDumpDisplayViewModel : Meterimportdump
    {
        [NotMapped]
        public int TotalRowNo { get; set; }
    }
}
