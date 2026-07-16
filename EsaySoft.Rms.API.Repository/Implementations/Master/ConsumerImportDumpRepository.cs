using System.Linq.Expressions;
using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class ConsumerImportDumpRepository : Repository<ConsumerImportDump>, IConsumerImportDumpRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;

        public ConsumerImportDumpRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericUtility = genericUtility;
        }

        public async Task<List<ConsumerImportDump>> GetConsumerDataFromDump()
        {
            return await _dbContext.ConsumerImportDumps.AsNoTracking().Where(a => a.Isvalidate == false).ToListAsync();
        }

        public async Task<List<ConsumerImportDumpViewModel>> GetInvalidRecordLists(BaseSearchShortParams searchParam)
        {
            int iPageNo = searchParam.PageNo;
            int iPagesize = searchParam.PageSize;
            int totalnoRowCnt = 0;


            var _data = await _dbContext.ConsumerImportDumps.Include(s => s.ConsumerImportValidationInfos).Where(a => a.Isvalidate == false)
                                   .Select(res => new ConsumerImportDumpViewModel()
                                   {
                                       Id = res.Id,
                                       ConsumerId = res.ConsumerId,
                                       ConsumerCode = res.ConsumerCode,
                                       LegacyConsumerCode = res.LegacyConsumerCode,
                                       FirstName = res.FirstName,
                                       LastName = res.LastName,
                                       Salutation = res.Salutation,
                                       EmailID = res.EmailID,
                                       OfficeCode = res.OfficeCode,
                                       OfficeName = res.OfficeName,
                                       TariffCode = res.TariffCode,
                                       Category = res.Category,
                                       Classification = res.Classification,
                                       PaymentType = res.PaymentType,
                                       NetMeter = res.NetMeter,
                                       ConnectionStatus = res.ConnectionStatus,
                                       SanctionedLoad = res.SanctionedLoad,
                                       ConnectedLoad = res.ConnectedLoad,
                                       ContractDemand = res.ContractDemand,
                                       LoadType = res.LoadType,
                                       Phase = res.Phase,
                                       MSN = res.MSN,
                                       MeterMake = res.MeterMake,
                                       ValidationDetails = res.ConsumerImportValidationInfos.Select(v => new ConsumerValidationInfoViewModel
                                       {
                                           ValidationType = v.ValidationType,
                                           PropertyName = v.PropertyName,
                                           Message = v.Message
                                       }).ToList()
                                   }).ToListAsync();

            if (_data != null && _data.Count > 0)
            {
                if (!string.IsNullOrEmpty(searchParam.SearchColumn))
                {
                    _data = _genericUtility.FilterListData(_data, searchParam.SearchColumn, searchParam.SearchText.ToLower(), searchParam.SearchDataType);
                }
                totalnoRowCnt = _data.Count;
                _data = _genericUtility.UsePagingSortingInData(_data, iPageNo, iPagesize, searchParam.OrderByColumn, searchParam.OrderBy);
                _data.ForEach(o => { o.TotalRowNo = totalnoRowCnt; });
            }

            return _data;
        }

        public async Task<List<ConsumerImportDump>> GetValidateConsumerDataFromDump(string utilityType)
        {
            return await _dbContext.ConsumerImportDumps.AsNoTracking().Where(x => x.Isvalidate == true && x.Isapprove == false && x.UtilityType == utilityType).ToListAsync();
        }

        public async Task<(List<ConsumerImportDumpDisplayViewModel> ImportDumpDataViewModel, int Total)> GetConsumerDataFromDumpAfterUpload(Expression<Func<ConsumerImportDump, bool>> ImportDumpPredicate, BaseSearchShortParams paramsObj)
        {
            int iPageNo = paramsObj.PageNo;
            int iPagesize = paramsObj.PageSize;
            int totalnoRowCnt = 0;

            var query = await (from res in _dbContext.ConsumerImportDumps.Where(ImportDumpPredicate)
                               orderby res.Id descending
                               select new ConsumerImportDumpDisplayViewModel
                               {
                                   ConsumerId = res.ConsumerId,
                                   ConsumerCode = res.ConsumerCode,
                                   LegacyConsumerCode = res.LegacyConsumerCode,
                                   FirstName = res.FirstName,
                                   LastName = res.LastName,
                                   Salutation = res.Salutation,
                                   ConsumerName = res.ConsumerName,
                                   BillingAddressLine1 = res.BillingAddressLine1,
                                   BillingAddressLine2 = res.BillingAddressLine2,
                                   BillingLandmark = res.BillingLandmark,
                                   BillingPostCode = res.BillingPostCode,
                                   BillingTownVillage = res.BillingTownVillage,
                                   BillingDistrict = res.BillingDistrict,
                                   BillingStateRegion = res.BillingStateRegion,
                                   BillingCountry = res.BillingCountry,
                                   BillingAddress = res.BillingAddress,
                                   MobileNumber = res.MobileNumber,
                                   AlternateMobileNumber = res.AlternateMobileNumber,
                                   LandlineNumber = res.LandlineNumber,
                                   EmailID = res.EmailID,
                                   AlternateEmailID = res.AlternateEmailID,
                                   ConsumerPriority = res.ConsumerPriority,
                                   InstallationAddressLine1 = res.InstallationAddressLine1,
                                   InstallationAddressLine2 = res.InstallationAddressLine2,
                                   InstallationLandmark = res.InstallationLandmark,
                                   InstallationPostCode = res.InstallationPostCode,
                                   InstallationTownVillage = res.InstallationTownVillage,
                                   InstallationDistrict = res.InstallationDistrict,
                                   InstallationStateRegion = res.InstallationStateRegion,
                                   InstallationCountry = res.InstallationCountry,
                                   InstallationAddress = res.InstallationAddress,
                                   Lattitude = res.Lattitude,
                                   Longitude = res.Longitude,
                                   OfficeCode = res.OfficeCode,
                                   OfficeName = res.OfficeName,
                                   AreaType = res.AreaType,
                                   SubStationPRSCode = res.SubStationPRSCode,
                                   SubStationPRSName = res.SubStationPRSName,
                                   FeederGasMainCode = res.FeederGasMainCode,
                                   FeederGasMainName = res.FeederGasMainName,
                                   DTRegulatorCode = res.DTRegulatorCode,
                                   DTRegulatorName = res.DTRegulatorName,
                                   ConnectionType = res.ConnectionType,
                                   VoltageLevel = res.VoltageLevel,
                                   TariffCode = res.TariffCode,
                                   Category = res.Category,
                                   Classification = res.Classification,
                                   PaymentType = res.PaymentType,
                                   NetMeter = res.NetMeter,
                                   ConnectionStatus = res.ConnectionStatus,
                                   SanctionedLoad = res.SanctionedLoad,
                                   ConnectedLoad = res.ConnectedLoad,
                                   ContractDemand = res.ContractDemand,
                                   LoadType = res.LoadType,
                                   Phase = res.Phase,
                                   MSN = res.MSN,
                                   MeterMake = res.MeterMake,
                                   MeterCTRatio = res.MeterCTRatio,
                                   MeterPTRatio = res.MeterPTRatio,
                                   MF = res.MF,
                                   DisplayDigit = res.DisplayDigit,
                                   CommunicationType = res.CommunicationType,
                                   MeterLocation = res.MeterLocation,
                                   ConnectedCTRatio = res.ConnectedCTRatio,
                                   ConnectedPTRatio = res.ConnectedPTRatio,
                                   ConnectedTo = res.ConnectedTo,
                                   ServiceStartDate = res.ServiceStartDate,
                                   BillDay = res.BillDay,
                                   BillCycle = res.BillCycle,
                                   BillingGroup = res.BillingGroup,
                                   UtilityType = res.UtilityType,
                                   Isvalidate = res.Isvalidate,
                                   Isapprove = res.Isapprove,
                                   Isprocess = res.Isprocess,
                                   CreatedOn = DateTime.SpecifyKind((DateTime)res.CreatedOn, DateTimeKind.Utc)
                               }).ToListAsync();


            var ConsumerImportDump = query;

            if (ConsumerImportDump != null)
            {
                if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                {
                    ConsumerImportDump = _genericUtility.FilterListData(ConsumerImportDump, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                }

                totalnoRowCnt = ConsumerImportDump.Count();

                ConsumerImportDump = _genericUtility.UsePagingSortingInData(ConsumerImportDump, paramsObj.PageNo, paramsObj.PageSize, paramsObj.OrderByColumn, paramsObj.OrderBy);

            }

            int total = totalnoRowCnt;
            return (ConsumerImportDump, total);
        }
        public async Task<ValidationCount> GetConsumerValidationCount()
        {

            ValidationCount objCount = new ValidationCount();
            objCount.PendingValidation = _dbContext.ConsumerImportDumps.Where(a => a.Isvalidate == false && a.Isapprove == false && a.Isprocess == (int)ProcessFlowType.Upload).Count();
            objCount.Valid = _dbContext.ConsumerImportDumps.Where(a => a.Isvalidate == true && a.Isapprove == false && a.Isprocess != (int)ProcessFlowType.Processed).Count();
            objCount.Invalid = _dbContext.ConsumerImportDumps.Where(a => a.Isvalidate == false && a.Isapprove == false && a.Isprocess == (int)ProcessFlowType.Error).Count();
            objCount.Approve = _dbContext.ConsumerImportDumps.Where(a => a.Isvalidate == true && a.Isapprove == true && a.Isprocess != (int)ProcessFlowType.Processed).Count();
            objCount.All = _dbContext.ConsumerImportDumps.Where(a => a.Isprocess != (int)ProcessFlowType.Processed).Count();
            return objCount;

        }

        public async Task<ConsumerImportDumpDisplayViewModel> GetConsumerDataByConsumerId(string ConsumerId)
        {
            var _data = _dbContext.ConsumerImportDumps.Where(o => o.ConsumerCode == ConsumerId).Select(res => new ConsumerImportDumpDisplayViewModel()
            {
                ConsumerId = res.ConsumerId,
                ConsumerCode = res.ConsumerCode,
                LegacyConsumerCode = res.LegacyConsumerCode,
                FirstName = res.FirstName,
                LastName = res.LastName,
                Salutation = res.Salutation,
                ConsumerName = res.ConsumerName,
                BillingAddressLine1 = res.BillingAddressLine1,
                BillingAddressLine2 = res.BillingAddressLine2,
                BillingLandmark = res.BillingLandmark,
                BillingPostCode = res.BillingPostCode,
                BillingTownVillage = res.BillingTownVillage,
                BillingDistrict = res.BillingDistrict,
                BillingStateRegion = res.BillingStateRegion,
                BillingCountry = res.BillingCountry,
                BillingAddress = res.BillingAddress,
                MobileNumber = res.MobileNumber,
                AlternateMobileNumber = res.AlternateMobileNumber,
                LandlineNumber = res.LandlineNumber,
                EmailID = res.EmailID,
                AlternateEmailID = res.AlternateEmailID,
                ConsumerPriority = res.ConsumerPriority,
                InstallationAddressLine1 = res.InstallationAddressLine1,
                InstallationAddressLine2 = res.InstallationAddressLine2,
                InstallationLandmark = res.InstallationLandmark,
                InstallationPostCode = res.InstallationPostCode,
                InstallationTownVillage = res.InstallationTownVillage,
                InstallationDistrict = res.InstallationDistrict,
                InstallationStateRegion = res.InstallationStateRegion,
                InstallationCountry = res.InstallationCountry,
                InstallationAddress = res.InstallationAddress,
                Lattitude = res.Lattitude,
                Longitude = res.Longitude,
                OfficeCode = res.OfficeCode,
                OfficeName = res.OfficeName,
                AreaType = res.AreaType,
                SubStationPRSCode = res.SubStationPRSCode,
                SubStationPRSName = res.SubStationPRSName,
                FeederGasMainCode = res.FeederGasMainCode,
                FeederGasMainName = res.FeederGasMainName,
                DTRegulatorCode = res.DTRegulatorCode,
                DTRegulatorName = res.DTRegulatorName,
                ConnectionType = res.ConnectionType,
                VoltageLevel = res.VoltageLevel,
                TariffCode = res.TariffCode,
                Category = res.Category,
                Classification = res.Classification,
                PaymentType = res.PaymentType,
                NetMeter = res.NetMeter,
                ConnectionStatus = res.ConnectionStatus,
                SanctionedLoad = res.SanctionedLoad,
                ConnectedLoad = res.ConnectedLoad,
                ContractDemand = res.ContractDemand,
                LoadType = res.LoadType,
                Phase = res.Phase,
                MSN = res.MSN,
                MeterMake = res.MeterMake,
                MeterCTRatio = res.MeterCTRatio,
                MeterPTRatio = res.MeterPTRatio,
                MF = res.MF,
                DisplayDigit = res.DisplayDigit,
                CommunicationType = res.CommunicationType,
                MeterLocation = res.MeterLocation,
                ConnectedCTRatio = res.ConnectedCTRatio,
                ConnectedPTRatio = res.ConnectedPTRatio,
                ConnectedTo = res.ConnectedTo,
                ServiceStartDate = res.ServiceStartDate,
                BillDay = res.BillDay,
                BillCycle = res.BillCycle,
                BillingGroup = res.BillingGroup,
                UtilityType = res.UtilityType,
                Isvalidate = res.Isvalidate,
                Isapprove = res.Isapprove,
                CreatedOn = DateTime.SpecifyKind((DateTime)res.CreatedOn, DateTimeKind.Utc)

            }).FirstOrDefault();


            return _data;
        }

        public async Task BulkUpdateAsync(List<ConsumerImportDump> consumers)
        {
            await _dbContext.BulkUpdateAsync(consumers);
        }

        public async Task BulkInsertOrUpdateAsync(List<ConsumerImportDump> consumers, BulkConfig bulkConfig)
        {
            await _dbContext.BulkInsertOrUpdateAsync(consumers, bulkConfig);
        }

        public async Task BulkUpdateAsync(List<ConsumerImportDump> consumers, BulkConfig bulkConfig)
        {
            await _dbContext.BulkUpdateAsync(consumers, bulkConfig);
        }

        public async Task<List<ConsumerImportDump>> GetConsumerImportDumps()
        {
            return await _dbContext.ConsumerImportDumps.AsNoTracking().ToListAsync();
        }
    }
}
