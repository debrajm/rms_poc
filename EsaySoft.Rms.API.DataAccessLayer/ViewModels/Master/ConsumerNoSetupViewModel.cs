using System.Text.Json.Serialization;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class ConsumerNoSetupViewModel
    {
        public int Id { get; set; }
        [JsonIgnore]
        public int CompanyId { get; set; }
        [JsonIgnore]
        public int ServiceId { get; set; }
        [JsonIgnore]
        public int UtilityId { get; set; }
        public int StartNumber { get; set; }
        public int IncrementedBy { get; set; }
        public int TotalLength { get; set; }
        public bool IsZeroPadding { get; set; }
        public List<ConsumerNoSetupDetailViewModel>? HierarchyData { get; set; }
        [JsonIgnore]
        public DateTime CreatedOn { get; set; }
        [JsonIgnore]
        public string? CreatedBy { get; set; }
    }
    public class ConsumerNoSetupDetailViewModel
    {
        public int Id { get; set; }
        public int ConsumerNoSetupId { get; set; }
        public int FieldTypeId { get; set; }
        public string? FieldType { get; set; }
        public int FieldLength { get; set; }
        public int SequenceNo { get; set; }
        public FieldTypeInfo? FieldTypeInfo { get; set; }
        [JsonIgnore]
        public DateTime CreatedOn { get; set; }
        [JsonIgnore]
        public string? CreatedBy { get; set; }
    }

    public class FieldTypeInfo
    {
        public int Id { get; set; }
        public string? SysCode { get; set; }
        public string? Description { get; set; }
        public string? ShortDesc { get; set; }
    }
}