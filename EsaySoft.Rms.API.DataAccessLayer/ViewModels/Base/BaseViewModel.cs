using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using System.Text.Json.Serialization;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base
{
    public class BaseViewModel
    {
        public long Data { get; set; }
        public string? StatusMessage { get; set; }
        public string? StatusCode { get; set; }
    }

    public class BaseModel
    {
        public DateTime? CreatedOn { get; set; }
        [JsonIgnore]
        public string? Createdby { get; set; }
        public DateTime? UpdatedOn { get; set; }
        [JsonIgnore]
        public string? Updatedby { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDeleted { get; set; }
        public string? CreatedbyName { get; set; }
        public string? UpdatedbyName { get; set; }

    }

    public class ValidationCount
    {
        public int PendingValidation { get; set; }
        public int Invalid { get; set; }
        public int Valid { get; set; }
        public int Approve { get; set; }
        public int All { get; set; }
    }

    public class CommonReportFilters : BaseSearchShortParams
    {
        public int? FinYearDetailId { get; set; }
        public List<int>? TariffCategoryIds { get; set; }
        public List<int>? AdminHierarchyIds { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
