using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using Microsoft.AspNetCore.Http;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.NCMS
{
    public class ApplicationStatusViewModel : BaseModel
    {
        public int? ApplicationStatusId { get; set; }
        public long ApplicationId { get; set; }
        public int StatusId { get; set; }
        public string? Remarks { get; set; }
    }

    public class ApplicationStatusViewModelV2 : ApplicationStatusViewModel
    {
        public IList<IFormFile>? Documents { get; set; }
    }
}
