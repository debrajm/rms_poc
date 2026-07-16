namespace EsaySoft.Rms.API.DataAccessLayer.Arguments
{
    public class ProcessArguments
    {
        public int Year { get; set; }
        public int Month { get; set; }

    }

    public class UpdateProcessArguments
    {
        public long Id { get; set; }
        public bool IsActive { get; set; }
        public string? Type { get; set; }
    }
    public class UpdateProcessTask
    {
        public long Id { get; set; }
        public bool IsActive { get; set; }
        public string? Type { get; set; }
        public DateTime? CustomeStartdate { get; set; }
        public int Starthr { get; set; }
        public int Startmin { get; set; }
        public int? Finyeardetailid { get; set; }


    }
}
