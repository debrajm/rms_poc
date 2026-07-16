using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class BillValidationSetupDetailViewModel
    {
        public int Id { get; set; }
        public int BillValidationSetupId { get; set; }
        public int BillValidationTypeDetailId { get; set; }
        public string Value { get; set; } = string.Empty;
        public string TypeDetailShortCode { get; set; } = string.Empty;
        public string TypeDetailCaptionDescription { get; set; } = string.Empty;
    }
   
}
