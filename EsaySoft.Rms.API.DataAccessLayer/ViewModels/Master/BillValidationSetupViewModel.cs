using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class BillValidationSetupViewModel
    {
        public int Id { get; set; }
        public int BillValidationTypeId { get; set; }
        public string? Description { get; set; }
        public int TariffCategoryId { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string BillValidationTypeShortCode { get; set; } = string.Empty;
        public string BillValidationTypeShortDescription { get; set; } = string.Empty;
        public string BillValidationTypeLongDescription { get; set; } = string.Empty;

        public List<BillValidationSetupDetailViewModel> BillValidationSetupDetails { get; set; } = new List<BillValidationSetupDetailViewModel>();

    }

    public class BillValidationSetupTariffCategory
    {
        public int TariffCategoryId { get; set; }
        public string TariffName { get; set; } = string.Empty;
        public List<BillValidationSetupViewModel> BillValidationSetup { get; set; } = new List<BillValidationSetupViewModel>();
    }
}
