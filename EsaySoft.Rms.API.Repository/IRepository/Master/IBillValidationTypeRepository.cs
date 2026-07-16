using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IBillValidationTypeRepository : IRepository<BillValidationType>
    {
        Task<IList<BillValidationType>> GetBillValidationTypes();
    }
}
