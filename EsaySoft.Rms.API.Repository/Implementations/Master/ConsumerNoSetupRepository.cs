using DocumentFormat.OpenXml.Office2010.Excel;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class ConsumerNoSetupRepository : Repository<ConsumerNoSetup>, IConsumerNoSetupRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public ConsumerNoSetupRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        /// <summary>
        /// Method for Get All Consumer No Setups
        /// </summary>
        /// <returns></returns>
        public async Task<List<ConsumerNoSetupViewModel>> GetAllConsumerNoSetups()
        {
            var _data = await (from s in _dbContext.ConsumerNoSetups
                               select new ConsumerNoSetupViewModel
                               {
                                   Id = s.Id,
                                   CompanyId = s.CompanyId,
                                   ServiceId = s.ServiceId,
                                   UtilityId = s.UtilityId,
                                   StartNumber = s.StartNumber,
                                   IncrementedBy = s.IncrementedBy,
                                   TotalLength = s.TotalLength,
                                   IsZeroPadding = s.IsZeroPadding,
                                   CreatedOn = s.CreatedOn,
                                   CreatedBy = s.Createdby,
                                   HierarchyData = (from sd in _dbContext.ConsumerNoSetupDetails
                                                    join hn in _dbContext.Hierarchynomenclatures on sd.FieldTypeId equals hn.Hierarchynomenclatureid
                                                    where sd.ConsumerNoSetupId == s.Id
                                                    select new ConsumerNoSetupDetailViewModel
                                                    {
                                                        Id = sd.Id,
                                                        ConsumerNoSetupId = sd.ConsumerNoSetupId,
                                                        FieldTypeId = sd.FieldTypeId,
                                                        FieldLength = sd.FieldLength,
                                                        SequenceNo = sd.SequenceNo,
                                                        FieldType = hn.Hierarchynomenclaturesyscode,
                                                        FieldTypeInfo = new FieldTypeInfo
                                                        {
                                                            Id = hn.Hierarchynomenclatureid,
                                                            SysCode = hn.Hierarchynomenclaturesyscode,
                                                            Description = hn.Hierarchynomenclaturelongdesc,
                                                            ShortDesc = hn.Hierarchynomenclatureshortdesc
                                                        },
                                                    }).ToList()

                               }).ToListAsync();
            return _data;
        }

        /// <summary>
        /// Method for Get Consumer No Setup By Company Service Utility
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="serviceId"></param>
        /// <param name="utilityId"></param>
        /// <returns></returns>
        public async Task<bool> GetConsumerNoSetupByCompanyServiceUtility(int companyId, int serviceId, int utilityId)
        {
            var data = await _dbContext.ConsumerNoSetups.FirstOrDefaultAsync(x => x.CompanyId == companyId && x.ServiceId == serviceId && x.UtilityId == utilityId);
            return data != null;
        }

        /// <summary>
        /// Method for Get Consumer No Setup By Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ConsumerNoSetupViewModel> GetConsumerNoSetupById(int id)
        {
            var _data = await (from s in _dbContext.ConsumerNoSetups
                               where s.Id == id
                               select new ConsumerNoSetupViewModel
                               {
                                   Id = s.Id,
                                   CompanyId = s.CompanyId,
                                   ServiceId = s.ServiceId,
                                   UtilityId = s.UtilityId,
                                   StartNumber = s.StartNumber,
                                   IncrementedBy = s.IncrementedBy,
                                   TotalLength = s.TotalLength,
                                   IsZeroPadding = s.IsZeroPadding,
                                   CreatedOn = s.CreatedOn,
                                   CreatedBy = s.Createdby,
                                   HierarchyData = (from sd in _dbContext.ConsumerNoSetupDetails
                                                    join hn in _dbContext.Hierarchynomenclatures on sd.FieldTypeId equals hn.Hierarchynomenclatureid
                                                    where sd.ConsumerNoSetupId == s.Id
                                                    select new ConsumerNoSetupDetailViewModel
                                                    {
                                                        Id = sd.Id,
                                                        ConsumerNoSetupId = sd.ConsumerNoSetupId,
                                                        FieldTypeId = sd.FieldTypeId,
                                                        FieldLength = sd.FieldLength,
                                                        SequenceNo = sd.SequenceNo,
                                                        FieldType = hn.Hierarchynomenclaturesyscode,
                                                        FieldTypeInfo = new FieldTypeInfo
                                                        {
                                                            Id = hn.Hierarchynomenclatureid,
                                                            SysCode = hn.Hierarchynomenclaturesyscode,
                                                            Description = hn.Hierarchynomenclaturelongdesc,
                                                            ShortDesc = hn.Hierarchynomenclatureshortdesc
                                                        },
                                                    }).ToList()

                               }).FirstOrDefaultAsync();
            return _data;
        }

        /// <summary>
        /// Method for Get Consumer No Setup Detail By Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ConsumerNoSetupDetail> GetConsumerNoSetupDetailById(int id)
        {
            return await _dbContext.ConsumerNoSetupDetails.FirstOrDefaultAsync(x => x.Id == id);
        }

        /// <summary>
        /// Method for Get Consumer Setup Data By Company Service Utility
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="serviceId"></param>
        /// <param name="utilityId"></param>
        /// <returns></returns>
        public async Task<ConsumerNoSetup> GetConsumerSetupData(int companyId, int serviceId, int utilityId)
        {
            var _data = await _dbContext.ConsumerNoSetups.Include(s => s.ConsumerNoSetupDetails).Where(x => x.CompanyId == companyId && x.ServiceId == serviceId && x.UtilityId == utilityId)
                .FirstOrDefaultAsync();
            return _data;
        }

        /// <summary>
        /// Method for Get Consumer Setup Field Type List
        /// </summary>
        /// <returns></returns>
        public async Task<List<FieldTypeInfo>> GetConsumerSetupFieldTypeList()
        {
            var _ids = await _dbContext.Adminhierarchies.Where(x => x.IsActive == true && x.IsDeleted == false).Select(x => x.Hierarchynomenclatureid).Distinct().ToListAsync();
            var _data = await (from hn in _dbContext.Hierarchynomenclatures
                               where _ids.Contains(hn.Hierarchynomenclatureid)
                               select new FieldTypeInfo
                               {
                                   Id = hn.Hierarchynomenclatureid,
                                   SysCode = hn.Hierarchynomenclaturesyscode,
                                   ShortDesc = hn.Hierarchynomenclatureshortdesc,
                                   Description = hn.Hierarchynomenclaturelongdesc,
                               }).ToListAsync();
            return _data;
        }
    }
}
