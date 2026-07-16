using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IBillValidationTypeDetailRepository : IRepository<BillValidationTypeDetail>
    {
        Task<IList<BillValidationTypeDetail>> GetBillValidationTypeDetails(int billValidationTypeId);
    }
}
