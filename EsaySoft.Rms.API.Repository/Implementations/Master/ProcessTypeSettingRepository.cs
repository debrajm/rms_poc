using EsaySoft.Rms.API.DataAccessLayer.Database;
using Microsoft.EntityFrameworkCore;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class ProcessTypeSettingRepository :  IProcessTypeSettingRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        public ProcessTypeSettingRepository(EsaysoftRmsContext dbContext) 
        {
            _dbContext = dbContext;
        }


    }
}
