namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class MeterMasterViewModel
    {

        public int Id { get; set; }

        public string? Meterid { get; set; }

        public Guid Meteraltid { get; set; }

        public string? Metersyscode { get; set; }

        public string? Metershortdesc { get; set; }

        public string? Meterlongdesc { get; set; }

        public DateTime? Meterinstallationdate { get; set; }

        public string? Meterserialno { get; set; }

        public string? Metermanufactureno { get; set; }

        public int? Metertype { get; set; }

        public string? Deviceno { get; set; }

        public bool Isactive { get; set; }
        public int? Serviceid { get; set; }
        public int TotalRowNo { get; set; }

        public DateTime Createddate { get; set; }

        public int? Createdby { get; set; }

        public DateTime? Updateddate { get; set; }

        public int? Updatedby { get; set; }

        public bool Isdeleted { get; set; }

        public string? Metermanufacturename { get; set; }
        public int? Phase { get; set; }
        public string? PhaseDesc { get; set; }
        public decimal? Accuracyclass { get; set; }
        public long? Displaydigit { get; set; }
        public string? Currentrating { get; set; }
        public int? Protocol { get; set; }
        public string? ProtocolDesc { get; set; }
        public int? Ibval { get; set; }
        public int? Ibvalunit { get; set; }
        //public string? IbvalunitDesc { get; set; }
        public int? Imaxval { get; set; }
        public int? Imaxvalunit { get; set; }
        //public string? ImaxvalunitDesc { get; set; }
        public decimal? Volumeval { get; set; }
        public int? Volumevalunit { get; set; }
        //public string? VolumevalunitDesc { get; set; }
        public decimal? Qminval { get; set; }
        public int? Qminvalunit { get; set; }
        //public string? QminvalunitDesc { get; set; }
        public decimal? Qtval { get; set; }
        public int? Qtvalunit { get; set; }
        //public string? QtvalunitDesc { get; set; }
        public decimal? Qmaxval { get; set; }
        public int? Qmaxvalunit { get; set; }
        //public string? QmaxvalunitDesc { get; set; }
        public decimal? Pmaxval { get; set; }
        public int? Pmaxvalunit { get; set; }
        //public string? PmaxvalunitDesc { get; set; }
        public int? Communicationtype { get; set; }
        public string? CommunicationtypeDesc { get; set; }
        public int? Status { get; set; }
        public string? StatusDesc { get; set; }
        public decimal? MF { get; set; }
        public decimal? InitialMeterUnit { get; set; }
        public int? MeterCategory { get; set; }
        public string? MeterCategoryDesc { get; set; }
        public string? TenderNo { get; set; }
        public object MeterTypeDesc { get; set; }
    }
}
