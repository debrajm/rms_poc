using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class TODSetupDetailRepository : Repository<TODSetupDetail>, ITODSetupDetailRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        public TODSetupDetailRepository(EsaysoftRmsContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }


        /// <summary>
        /// Method for getting latest TOD Setup Detail by TOD Setup Id
        /// </summary>
        /// <param name="todSetupId"></param>
        /// <returns></returns>
        public async Task<TODSetupDetail> GetLatestTODSetupDetail(int todSetupId)
        {
            var _data = await _dbContext.TODSetupDetails.Where(dtl => dtl.TODSetupId == todSetupId).OrderByDescending(dtl => dtl.EffectiveFrom).FirstOrDefaultAsync();
            if (_data == null)
            {
                _data = new TODSetupDetail();
            }
            return _data;
        }

    }
}
