using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Job
{
    public class BatchProcessInfo : BaseEntity
    {
        public long Id { get; set; }
        public string? FileName { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public long? ElapsedTime { get; set; }
        public long? TotalInserted { get; set; }
        public long? TotalRecord { get; set; }
        public bool IsSuccess { get; set; }
        public string? Messages { get; set; }
        public int? BillingGroupId { get; set; }
        public int? YearId { get; set; }
        public int? MonthId { get; set; }
        public string? UtilityType { get; set; }
    }
}
