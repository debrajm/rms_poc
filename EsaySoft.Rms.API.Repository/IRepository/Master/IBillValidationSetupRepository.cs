using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IBillValidationSetupRepository : IRepository<BillValidationSetup>
    {
        IList<BillValidationSetupTariffCategory> GetAllBillValidation(BaseSearchShortParams paramsObj);
        BillValidationSetupTariffCategory GetBillValidationById(int Id);

    }
}
