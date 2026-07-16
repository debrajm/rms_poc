using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using Microsoft.AspNetCore.Http;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.NCMS
{
    public class ApplicationViewModel : BaseModel
    {
        public long ApplicationId { get; set; }
        public string? ApplicationNumber { get; set; }
        public long ApplicantId { get; set; }
        public DateTime? ApplicationDate { get; set; }
        public int? ApplicationStatusId { get; set; }
        public int? ConnectionTypeId { get; set; }
        public int? OfficeSelectionId { get; set; }
        public int? SupplyTypeId { get; set; }
        public int? PurposeSupplyId { get; set; }
        public int? LoadTypeId { get; set; }
        public string? Phase { get; set; }
        public bool? NetMeter { get; set; }
        public long? TariffCategoryId { get; set; }
        public string? ExistingConnectionId { get; set; }
        public ApplicantViewModel? Applicant { get; set; }        
    }

    public class TariffComponentsRateSlab
    {
        public int? TariffCategoryId { get; set; }
        public string? Tariffcategorysyscode { get; set; }
        public string? Tariffcategoryshortdesc { get; set; }
        public string? Tariffcategorylongdesc { get; set; }
        public long? TariffComponentId { get; set; }
        public string? TariffComponentSysCode { get; set; }
        public string? TariffComponentShortDescription { get; set; }
        public int? RateSlabId { get; set; }
        public string? Rateslabsyscode { get; set; }
        public string? Rateslabshortdesc { get; set; }
        public string? Rateslablongdesc { get; set; }
        public int Rateslabdetailid { get; set; }
        public int? Minunit { get; set; }
        public int? Maxunit { get; set; }
        public decimal? Unitprice { get; set; }
        public DateTime? Startdate { get; set; }
        public DateTime? Enddate { get; set; }
    }


    public class ApplicationViewModelv1
    {
        public long ApplicationId { get; set; }
        public string? ApplicationNumber { get; set; }
        public long ApplicantId { get; set; }
        public DateTime ApplicationDate { get; set; }
        public int? ApplicationStatusId { get; set; }
        public string? ApplicantName { get; set; }
        public long MobileNo { get; set; }
        public string? Email { get; set; }
    }

    public class ApplicationViewModelV3 : ApplicationViewModel
    {
        public ICollection<ApplicationDocumentViewModel>? ApplicationDocuments { get; set; }
        public ICollection<ApplicationStatusViewModel>? ApplicationStatus { get; set; }
    }

    public class ApplicationDocuments
    {
        public IList<IFormFile>? Documents { get; set; }
    }
}
