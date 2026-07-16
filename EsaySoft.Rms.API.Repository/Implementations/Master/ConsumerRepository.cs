using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Integration;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.RMS.Api.ViewModel;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class ConsumerRepository : Repository<Consumer>, IConsumerRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public ConsumerRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        public async Task<(List<ConsumerViewModel2> consumerList, int total)> GetConsumersByParam(BaseSearchShortParams paramsObj)
        {
            var query = (from c in _dbContext.Consumers
                         join p in _dbContext.Persons on c.PersonId equals p.PersonId
                         join bg in _dbContext.Billinggroups on c.Billinggroupid equals bg.Billinggroupid
                         join bc in _dbContext.Billingcycles on c.Billingcycleid equals bc.Billingcycleid
                         where c.IsActive && !c.IsDeleted
                         select new ConsumerViewModel2
                         {
                             Consumerid = c.Consumerid,
                             ConsumerNo = c.ConsumerNo,
                             Fullname = c.Fullname,
                             Meterid = c.Meterid,
                             Phoneno = p.PhoneNo,
                             Email = p.EmailId,
                             FullAddress = p.FullAddress,
                             Billinggroupshortdesc = bg.Billinggroupshortdesc,
                             Billingcycleshortdesc = bc.Billingcycleshortdesc,
                             Billinggroupid = c.Billinggroupid,
                             Billingcycleid = c.Billingcycleid
                         });


            if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
            {
                query = _genericMethodUtility.FilterListData(query, paramsObj.SearchColumn, paramsObj.SearchText, paramsObj.SearchDataType);
            }
            int total = await query.CountAsync();
            query = _genericMethodUtility.UsePagingSortingInData(query, paramsObj.PageNo, paramsObj.PageSize, paramsObj.OrderByColumn, paramsObj.OrderBy);
            var result = await query.ToListAsync();

            return (result, total);
        }

        public async Task<ConsumerDetails?> GetConsumerInfoByConsumerId(long consumerId)
        {
            return await (from c in _dbContext.Consumers
                          join p in _dbContext.Persons on c.PersonId equals p.PersonId
                          join adm in _dbContext.Adminhierarchies on c.Adminhierarchyid equals adm.Adminhierarchyid into divgroup
                          from adm in divgroup.DefaultIfEmpty()
                          join bg in _dbContext.Billinggroups on c.Billinggroupid equals bg.Billinggroupid into bggroup
                          from bg in bggroup.DefaultIfEmpty()
                          join bc in _dbContext.Billingcycles on c.Billingcycleid equals bc.Billingcycleid into bcgroup
                          from bc in bcgroup.DefaultIfEmpty()
                          join mr in _dbContext.Meters on c.Meterid equals mr.Meterid into mrgroup
                          from mr in mrgroup.DefaultIfEmpty()
                          join csi in _dbContext.ConsumerSupplyInfos on c.Consumerid equals csi.ConsumerId into csigroup
                          from csi in csigroup.DefaultIfEmpty()
                          join category in _dbContext.Lookups on csi.CategoryId equals category.Id into categorygroup
                          from category in categorygroup.DefaultIfEmpty()
                          join connectionStatus in _dbContext.Lookups on csi.ConnectionStatusId equals connectionStatus.Id into connectionStatusgroup
                          from connectionStatus in connectionStatusgroup.DefaultIfEmpty()
                          join paymentType in _dbContext.Lookups on csi.PaymentTypeId equals paymentType.Id into paymentTypegroup
                          from paymentType in paymentTypegroup.DefaultIfEmpty()
                          join loadType in _dbContext.Lookups on csi.LoadTypeId equals loadType.Id into loadTypegroup
                          from loadType in loadTypegroup.DefaultIfEmpty()
                          join meterLocation in _dbContext.Lookups on csi.MeterLocationid equals meterLocation.Id into meterLocationgroup
                          from meterLocation in meterLocationgroup.DefaultIfEmpty()
                          join tc in _dbContext.Tariffcategories on csi.TariffId equals tc.TariffCategoryId into tcgroup
                          from tc in tcgroup.DefaultIfEmpty()
                          join cmii in _dbContext.ConsumerMeterInstallationInfos on c.Consumerid equals cmii.ConsumerId into cmiigroup
                          from cmii in cmiigroup.DefaultIfEmpty()
                          join cwm in _dbContext.ConsumerWiseMeters on c.Consumerid equals cwm.ConsumerId into cwmgroup
                          from cwm in cwmgroup.DefaultIfEmpty()
                          where c.IsActive && !c.IsDeleted && c.Consumerid == consumerId
                          select new ConsumerDetails
                          {
                              Consumerid = c.Consumerid,
                              ConsumerNo = c.ConsumerNo,
                              Prvconsumerid = c.Prvconsumerid,
                              Fullname = c.Fullname,
                              FullAddress = p.FullAddress,
                              Email = p.EmailId,
                              Phoneno = p.PhoneNo,
                              AdminHierarchyCode = adm.Adminhierarchysyscode,
                              //Transformer name/id
                              Poleno = cwm.Poleno,
                              TariffCategory = tc.TariffCategoryShortDesc,
                              Category = category.Shortdescription,
                              ConnectionType = cwm.ConnectionType,
                              VoltageLevel = csi.VoltageLevel,
                              ConnectedLoad = csi.ConnectedLoad,
                              SanctionedLoad = csi.SanctionedLoad,
                              ConnectionStatus = connectionStatus.Shortdescription,
                              DateOfConnection = cwm.MeterInstallDate,
                              PaymentType = paymentType.Shortdescription,
                              LoadType = loadType.Shortdescription,
                              BillingGroup = bg.Billinggroupshortdesc,
                              Billingcycle = bc.Billingcycleshortdesc,
                              MeterDetails = new MeterDetails
                              {
                                  Meterid = c.Meterid,
                                  MeterInstallDate = cwm.MeterInstallDate,
                                  FullAddress = cmii.FullAddress,
                                  MeterLocation = meterLocation.Shortdescription,
                                  Phase = cwm.Phase,
                                  Displaydigit = mr.Displaydigit,
                                  MF = cwm.MF,
                                  LastMeterReading = c.Initialmeterunits,
                                  IsActiveMeter = cwm.IsActiveMeter,
                                  Metermanufacturename = mr.Metermanufacturename,
                              }
                          }).FirstOrDefaultAsync();
        }

        public async Task<List<ConsumerInfoViewModel>> ConsumerInfoByBillGrpId(int billGrpId, BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                var objdata = (from c in _dbContext.Consumers
                               join p in _dbContext.Persons on c.PersonId equals p.PersonId
                               join mr in _dbContext.Meters on c.Meterid equals mr.Meterid
                               join bg in _dbContext.Billinggroups on c.Billinggroupid equals bg.Billinggroupid
                               where c.Billinggroupid == (billGrpId > 0 ? billGrpId : c.Billinggroupid)
                               orderby c.Consumerid
                               select new ConsumerInfoViewModel
                               {
                                   ConsumerId = c.Consumerid,
                                   PrvConsumerId = c.Prvconsumerid,
                                   ConsumerName = c.Fullname ?? "",
                                   Email = p.EmailId,
                                   PhoneNo = p.PhoneNo,
                                   BillingGrDesc = bg.Billinggrouplongdesc,
                                   BillingCycleId = c.Billingcycleid,
                                   MeterId = c.Meterid,
                                   MeterType = mr.Metertype ?? 0,
                                   //MeterSysCode = mr.Metersyscode,
                               }).ToList();

                if (objdata.Count > 0)
                {
                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        objdata = _genericMethodUtility.FilterListData(objdata, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }

                    int totPage = objdata.Count();

                    objdata = _genericMethodUtility.UsePagingSortingInData(objdata, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);

                    objdata.ForEach(t => { t.TotalRowNo = totPage; });
                }
                return objdata;
            }
            else
                return null;
        }

        public async Task<ConsumerInfoNewViewModel> GetConsumerByConsumerId(long consumerId)
        {
            var objdata = await (from c in _dbContext.Consumers
                                 join p in _dbContext.Persons on c.PersonId equals p.PersonId
                                 join mrx in _dbContext.Meters on c.Meterid equals mrx.Meterid into mrinfo
                                 from mr in mrinfo.DefaultIfEmpty()
                                 join lkmrx in _dbContext.Lookups on mr.Communicationtype equals lkmrx.Id into lkmrinfo
                                 from lkmr in lkmrinfo.DefaultIfEmpty()
                                 join bg in _dbContext.Billinggroups on c.Billinggroupid equals bg.Billinggroupid into billgrp
                                 from billgrpx in billgrp.DefaultIfEmpty()
                                 join bc in _dbContext.Billingcycles on c.Billingcycleid equals bc.Billingcycleid into billcyl
                                 from billcylx in billcyl.DefaultIfEmpty()
                                 join cmi in _dbContext.ConsumerMeterInstallationInfos on c.Consumerid equals cmi.ConsumerId into cminfo
                                 from cminfox in cminfo.DefaultIfEmpty()
                                 join cwm in _dbContext.ConsumerWiseMeters on c.Consumerid equals cwm.ConsumerId into cwminfo
                                 from cwminfox in cwminfo.DefaultIfEmpty()
                                 join cwmlk in _dbContext.Lookups on cwminfox.MeterOwnerType equals cwmlk.Id into cwmlkinfo
                                 from cwmlk in cwmlkinfo.DefaultIfEmpty()
                                 join csi in _dbContext.ConsumerSupplyInfos on c.Consumerid equals csi.ConsumerId into csinfo
                                 from csinfox in csinfo.DefaultIfEmpty()
                                 join lkx in _dbContext.Lookups on csinfox.ConnectionStatusId equals lkx.Id into lkinfo
                                 from lk in lkinfo.DefaultIfEmpty()
                                 join lk1x in _dbContext.Supplytypes on csinfox.ConnectionTypeId equals lk1x.Supplytypeid into lk1info
                                 from lk1 in lk1info.DefaultIfEmpty()
                                 join lk2x in _dbContext.Lookups on csinfox.CategoryId equals lk2x.Id into lk2info
                                 from lk2 in lk2info.DefaultIfEmpty()
                                 join lk3x in _dbContext.Lookups on csinfox.PaymentTypeId equals lk3x.Id into lk3info
                                 from lk3 in lk3info.DefaultIfEmpty()
                                 join lk4x in _dbContext.Lookups on csinfox.LoadTypeId equals lk4x.Id into lk4info
                                 from lk4 in lk4info.DefaultIfEmpty()
                                 join lk5x in _dbContext.Lookups on csinfox.MeterLocationid equals lk5x.Id into lk5info
                                 from lk5 in lk5info.DefaultIfEmpty()
                                 join trfcatx in _dbContext.Tariffcategories on csinfox.TariffId equals trfcatx.TariffCategoryId into trariffinfo
                                 from trfcat in trariffinfo.DefaultIfEmpty()
                                 join st in _dbContext.Supplytypes on c.Connectiontype equals st.Supplytypesyscode into stinfo
                                 from stinfox in stinfo.DefaultIfEmpty()
                                 join ct in _dbContext.Citys on p.CityId equals ct.CityId into cityinfo
                                 from city in cityinfo.DefaultIfEmpty()
                                 join cbm in _dbContext.ConsumerBankInfos on c.Consumerid equals cbm.ConsumerId into cbinfo
                                 from cbm in cbinfo.DefaultIfEmpty()
                                 join bm in _dbContext.Banks on cbm.BankId equals bm.Id into bminfo
                                 from bm in bminfo.DefaultIfEmpty()
                                 join lkb in _dbContext.Lookups on cbm.AccountTypeId equals lkb.Id into lkbinfo
                                 from lkb in lkbinfo.DefaultIfEmpty()
                                 join lkmr2 in _dbContext.Lookups on mr.MeterCategory equals lkmr2.Id into lkmr2info
                                 from lkmr2 in lkmr2info.DefaultIfEmpty()
                                 join lkpapt in _dbContext.Lookups on c.ApplicantType equals lkpapt.Id into lkpaptinfo
                                 from lkpapt in lkpaptinfo.DefaultIfEmpty()
                                 join cp in _dbContext.ConnectionPurposes on c.ConnectionPurposeId equals cp.Id into cpjoin
                                 from cp in cpjoin.DefaultIfEmpty()
                                 join ctt in _dbContext.ConsumerTransferInfos on c.Consumerid equals ctt.ConsumerId into cttinfo
                                 from ctt in cttinfo.DefaultIfEmpty()
                                 join lkpctt in _dbContext.Lookups on ctt.ConsumerTransferTypeId equals lkpctt.Id into lkpcttinfo
                                 from lkpctt in lkpcttinfo.DefaultIfEmpty()
                                 join uc in _dbContext.UtilityCompanies on ctt.UtilityCompanyId equals uc.Id into ucinfo
                                 from uc in ucinfo.DefaultIfEmpty()
                                 where c.Consumerid == (consumerId > 0 ? consumerId : c.Consumerid) && mr.IsActive == true && csinfox.IsActive == true
                                 orderby c.Consumerid
                                 select new ConsumerInfoNewViewModel
                                 {
                                     ConsumerId = c.Consumerid,
                                     PrvConsumerId = c.Prvconsumerid,
                                     ConsumerName = c.Fullname ?? "",
                                     ConsumerCode = c.ConsumerNo,
                                     ConsumerNo = c.ConsumerNo,
                                     LegacyConsumerCode = c.LegacyConsumerCode,
                                     Firstname = p.FirstName,
                                     Lastname = p.LastName,
                                     Fullname = c.Fullname,
                                     Email = p.EmailId,
                                     Phoneno = p.PhoneNo,
                                     Accountno = c.Accountno,
                                     Address = p.FullAddress,
                                     City = city.CityName,
                                     Stateid = p.StateId,
                                     District = p.District,
                                     Pincode = p.PostalCode,
                                     Latitude = c.Latitude,
                                     Longitude = c.Longitude,
                                     Adminhierarchyid = c.Adminhierarchyid,
                                     NetworkHierarchyId = c.NetworkHierarchyId,
                                     Dtno = cwminfox.Dtno,
                                     Poleno = cwminfox.Poleno,
                                     Mruno = cwminfox.Mruno,
                                     Walkingsequence = c.Walkingsequence,
                                     Organizationtype = c.Organizationtype,
                                     Connectiontype = stinfox.Supplytypeshortdesc,
                                     BillingGroupDesc = billgrpx.Billinggroupshortdesc,
                                     BillingCycle = billcylx.Billingcycleshortdesc,
                                     BillDay = c.BillDay,
                                     Meterid = c.Meterid,
                                     Connectionload = cwminfox.Connectionload,
                                     Sanctionload = cwminfox.Sanctionload,
                                     BillingCycleId = (int)c.Billingcycleid,
                                     Initialmeterunits = c.Initialmeterunits,
                                     BillingGroupId = c.Billinggroupid,
                                     ConsumerPriority = c.ConsumerPriority,
                                     AreaTypeid = c.AreaTypeid,
                                     IsPublish = c.IsPublish,
                                     CreditBalence = c.CreditBalence,
                                     GuardianName = p.GuardianName,
                                     IsEbillRequired = c.IsEbillRequired,
                                     ApplicantType = c.ApplicantType,
                                     ApplicantTypeDesc = lkpapt != null ? lkpapt.Shortdescription : "",
                                     IsDiscomEmployee = c.IsDiscomEmployee,
                                     DiscomeEmpCode = c.DiscomeEmpCode,
                                     DiscomGradeDesignation = c.DiscomGradeDesignation,
                                     ConnectionPurposeId = c.ConnectionPurposeId,
                                     ConnectionPurposeDesc = cp.LongDescription,
                                     ConsumerNoPrefix = c.ConsumerNoPrefix,
                                     ConsumerSequenceNo = c.ConsumerSequenceNo,
                                     IsChangeOverConsumer = c.ConsumerTransferTypeId == (int)ConsumerTransferTypeEnum.ChangeOver ? true : false,
                                     PersonVM = new PersonViewModel
                                     {
                                         PersonId = p.PersonId,
                                         Salutation = p.Salutation,
                                         FirstName = p.FirstName,
                                         LastName = p.LastName,
                                         FullName = p.FullName,
                                         HouseNo = p.HouseNo,
                                         AddressLine1 = p.AddressLine1,
                                         AddressLine2 = p.AddressLine2,
                                         Landmark = p.Landmark,
                                         PostalCode = p.PostalCode,
                                         TownVillage = p.TownVillage,
                                         District = p.District,
                                         StateName = p.StateName,
                                         CountryName = p.CountryName,
                                         FullAddress = p.FullAddress,
                                         MobileNo = p.MobileNo,
                                         AlternateMobileNo = p.AlternateMobileNo,
                                         PhoneNo = p.PhoneNo,
                                         EmailId = p.EmailId,
                                         AlternateEmailId = p.AlternateEmailId,
                                         StreetId = p.StreetId,
                                         CityId = p.CityId,
                                         StateId = p.StateId,
                                         CountryId = p.CountryId
                                     },
                                     ConMeterInfoVM = new ConsumerMeterInstallationInfoViewModel
                                     {
                                         ConsumerMeterInstallationInfoId = cminfox != null ? cminfox.ConsumerMeterInstallationInfoId : 0,
                                         ConsumerId = cminfox != null ? cminfox.ConsumerId : 0,
                                         MeterId = cminfox != null ? cminfox.MeterId : 0,
                                         HouseNo = cminfox != null ? cminfox.HouseNo : "",
                                         AddressLine1 = cminfox != null ? cminfox.AddressLine1 : "",
                                         AddressLine2 = cminfox != null ? cminfox.AddressLine2 : "",
                                         Landmark = cminfox != null ? cminfox.Landmark : "",
                                         PostalCode = cminfox != null ? cminfox.PostalCode : "",
                                         TownVillage = cminfox != null ? cminfox.TownVillage : "",
                                         District = cminfox != null ? cminfox.District : "",
                                         StateName = cminfox != null ? cminfox.StateName : "",
                                         CountryName = cminfox != null ? cminfox.CountryName : "",
                                         FullAddress = cminfox != null ? cminfox.FullAddress : "",
                                         StreetId = cminfox != null ? cminfox.StreetId : 0,
                                         CityId = cminfox != null ? cminfox.CityId : 0,
                                         StateId = cminfox != null ? cminfox.StateId : 0,
                                         CountryId = cminfox != null ? cminfox.CountryId : 0
                                     },
                                     ConMtrVM = new ConsumerWiseMeterViewModel
                                     {
                                         ConsumerWiseMeterId = cwminfox != null ? cwminfox.ConsumerWiseMeterId : 0,
                                         ConsumerId = cwminfox != null ? cwminfox.ConsumerId : 0,
                                         MeterId = cwminfox != null ? cwminfox.MeterId : 0,
                                         MeterNo = cwminfox != null ? cwminfox.MeterNo : "",
                                         ConnectionType = cwminfox != null ? cwminfox.ConnectionType : "",
                                         Dtno = cwminfox != null ? cwminfox.Dtno : "",
                                         Poleno = cwminfox != null ? cwminfox.Poleno : "",
                                         Mruno = cwminfox != null ? cwminfox.Mruno : "",
                                         Connectionload = cwminfox != null ? cwminfox.Connectionload : 0,
                                         Sanctionload = cwminfox != null ? cwminfox.Sanctionload : 0,
                                         InitialMeterUnit = cwminfox != null ? cwminfox.InitialmMeterunits : 0,
                                         LastMeterReadingUnit = cwminfox != null ? cwminfox.LastMeterReadingUnit : 0,
                                         Phase = cwminfox != null ? cwminfox.Phase : "",
                                         MF = cwminfox != null ? cwminfox.MF : 0,
                                         CTRatio = cwminfox != null ? cwminfox.CTRatio : 0,
                                         PTRatio = cwminfox != null ? cwminfox.PTRatio : 0,
                                         NetMeter = cwminfox != null ? cwminfox.NetMeter : false,
                                         MeterInstallDate = cwminfox != null ? cwminfox.MeterInstallDate : DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc),
                                         MeterLastUsedDate = cwminfox != null ? cwminfox.MeterLastUsedDate : null,
                                         IsActiveMeter = cwminfox != null ? cwminfox.IsActive : false,
                                         Displaydigit = mr != null ? mr.Displaydigit : 0,
                                         CommunicationType = lkmr != null ? lkmr.Shortdescription : "",
                                         CommunicationTypeId = lkmr != null ? lkmr.Id : 0,
                                         MeterCategoryId = mr != null ? mr.MeterCategory : null,
                                         MeterCategoryDesc = lkmr2 != null ? lkmr2.Shortdescription : "",
                                         MeterOwnerType = cwminfox != null ? cwminfox.MeterOwnerType : null,
                                         MeterOwnerTypeDesc = cwmlk != null ? cwmlk.Longdescription : ""
                                     },
                                     ConSupplyInfoVM = new ConsumerSupplyInfoViewModel
                                     {
                                         ConsumerSupplyInfoId = csinfox != null ? csinfox.ConsumerSupplyInfoId : 0,
                                         ConsumerId = csinfox != null ? csinfox.ConsumerId : 0,
                                         ConnectionTypeId = csinfox != null ? csinfox.ConnectionTypeId : 0,
                                         VoltageLevel = csinfox != null ? csinfox.VoltageLevel : "",
                                         TariffId = csinfox != null ? csinfox.TariffId : 0,
                                         CategoryId = csinfox != null ? csinfox.CategoryId : 0,
                                         Classification = csinfox != null ? csinfox.Classification : "",
                                         PaymentTypeId = csinfox != null ? csinfox.PaymentTypeId : 0,
                                         ConnectionStatusId = csinfox != null ? csinfox.ConnectionStatusId : 0,
                                         SanctionedLoad = csinfox != null ? csinfox.SanctionedLoad : 0,
                                         ConnectedLoad = csinfox != null ? csinfox.ConnectedLoad : 0,
                                         ContractDemand = csinfox != null ? csinfox.ContractDemand : 0,
                                         LoadTypeId = csinfox != null ? csinfox.LoadTypeId : 0,
                                         MeterLocationid = csinfox != null ? csinfox.MeterLocationid : 0,
                                         ConnectedCTRatio = csinfox != null ? csinfox.ConnectedCTRatio : 0,
                                         ConnectedPTRatio = csinfox != null ? csinfox.ConnectedPTRatio : 0,
                                         ConnectedTo = csinfox != null ? csinfox.ConnectedTo : "",
                                         ConnectionTypeDesc = lk1 != null ? lk1.Supplytypesyscode : "",
                                         TariffCategoryDesc = trfcat != null ? trfcat.TariffCategoryShortDesc : "",
                                         CategoryDesc = lk2 != null ? lk2.Shortdescription : "",
                                         PaymentTypeDesc = lk3 != null ? lk3.Shortdescription : "",
                                         ConnectionStatusDesc = lk != null ? lk.Shortdescription : "",
                                         LoadTypeDesc = lk4 != null ? lk4.Shortdescription : "",
                                         MeterLocation = lk5 != null ? lk5.Shortdescription : "",
                                         ServiceStartDate = csinfox != null ? csinfox.ServiceStartDate : null
                                     },
                                     ConsumerBank = new ConsumerBankViewModel()
                                     {
                                         Id = cbm != null ? cbm.Id : 0,
                                         ConsumerId = cbm != null ? cbm.ConsumerId : c.Consumerid,
                                         BankId = cbm != null ? cbm.BankId : 0,
                                         BankName = cbm != null ? bm.BankName : null,
                                         AccountTypeId = cbm != null ? cbm.AccountTypeId : 0,
                                         AccountType = cbm != null ? lkb.Longdescription : null,
                                         AccountHolderName = cbm != null ? cbm.AccountHolderName : null,
                                         MICR = cbm != null ? cbm.MICR : null,
                                         AccountNo = cbm != null ? cbm.AccountNo : null
                                     },
                                     ChangeOverInfo = new ConsumerTransferInfoViewModel
                                     {
                                         Id = ctt != null ? ctt.Id : 0,
                                         ConsumerId = ctt != null ? ctt.ConsumerId : c.Consumerid,
                                         ConsumerTransferTypeId = ctt != null ? ctt.ConsumerTransferTypeId : 0,
                                         ConsumerTransferTypeDesc = lkpctt != null ? lkpctt.Shortdescription : "",
                                         UtilityCompanyId = ctt != null ? ctt.UtilityCompanyId : 0,
                                         UtilityCompanyName = uc != null ? uc.Name : "",
                                         TransferFromDate = ctt != null ? ctt.TransferFromDate : DateTime.UtcNow,
                                         Remarks = ctt != null ? ctt.Remarks : null,
                                         BusinessPartnetNo = ctt != null ? ctt.BusinessPartnetNo : null,
                                         PremiseNo = ctt != null ? ctt.PremiseNo : null,
                                         NewConsumerNo = ctt != null ? ctt.NewConsumerNo : null
                                     }
                                 }).FirstOrDefaultAsync();
            return objdata;
        }

        public async Task<Consumer> GetOnlyConsumers(long consumerId)
        {
            return _dbContext.Consumers.Include(s => s.Person).Where(s => s.Consumerid == consumerId).FirstOrDefault();
        }

        public async Task<(List<Consumer>, int)> GetConsumers(BaseSearchShortParams searchParam)
        {
            var consumers = _dbContext.Consumers.Include(p => p.Person).Where(s => s.IsActive == true && s.IsDeleted == false);

            if (!string.IsNullOrEmpty(searchParam.SearchColumn))
            {
                consumers = _genericMethodUtility.FilterListData(consumers, searchParam.SearchColumn, searchParam.SearchText.ToLower(), searchParam.SearchDataType);
            }
            int total = await consumers.CountAsync();
            consumers = _genericMethodUtility.UsePagingSortingInData(consumers, searchParam.PageNo, searchParam.PageSize, searchParam.OrderByColumn, searchParam.OrderBy);
            var result = await consumers.ToListAsync();

            return (result, total);
        }

        public async Task<List<string>> GetAllValidatedMsns()
        {
            return await _dbContext.ConsumerImportDumps
                .Where(c => !string.IsNullOrEmpty(c.MSN) && c.Isvalidate == true)
                .Select(c => c.MSN.Trim())
                .Distinct()
                .ToListAsync();
        }

        public async Task<Consumer?> GetConsumerByMeterId(string meterid)
        {
            var consumer = await _dbContext.Consumers.Where(a => a.Meterid == meterid
                                    && a.IsActive && !a.IsDeleted).FirstOrDefaultAsync();


            return consumer;
        }

        public async Task<IList<TariffCateogryViewModelV2>> GetTariffCategoryBySupplyTypeAndCategory(int SupplyTypeId, long? CategoryId)
        {

            var TariffCategories = await (from tcat in _dbContext.Tariffcategories
                                          join st in _dbContext.Supplytypes
                                          on tcat.SupplyTypeId equals st.Supplytypeid
                                          where tcat.SupplyTypeId == SupplyTypeId && tcat.CategoryId == CategoryId
                                           && tcat.IsActive == true && tcat.IsDeleted == false
                                          && st.IsActive == true

                                          select new TariffCateogryViewModelV2
                                          {

                                              Tariffcategoryid = tcat.TariffCategoryId,
                                              Tariffcategorysyscode = tcat.TariffCategorySysCode,
                                              Tariffcategoryshortdesc = tcat.TariffCategoryShortDesc,
                                              Tariffcategorylongdesc = tcat.TariffCategoryLongDesc,
                                              Supplytypesyscode = st.Supplytypesyscode,
                                              Supplytypeid = st.Supplytypeid,
                                              Supplytypeshortdesc = st.Supplytypeshortdesc,
                                              Supplytypelongdesc = st.Supplytypelongdesc
                                          }).ToListAsync();


            return TariffCategories;
        }
        public async Task<List<ConsumerValidationInfoViewModel>> GetConsumerValidationInfo()
        {
            var obj = await (from c in _dbContext.ConsumerImportValidationInfos
                             join cid in _dbContext.ConsumerImportDumps on c.ConsumerImportDumpId equals cid.Id
                             where c.IsActive == true
                             orderby c.CreatedOn descending
                             select new ConsumerValidationInfoViewModel
                             {
                                 ConsumerImportDumpId = c.ConsumerImportDumpId,
                                 ValidationType = c.ValidationType,
                                 PropertyName = c.PropertyName,
                                 Message = c.Message,
                                 CreatedOn = c.CreatedOn,
                                 ConsumerCode = cid.ConsumerCode
                             }).AsNoTracking().ToListAsync();
            return obj;
        }

        /// <summary>
        /// Method for getting consumer details by consumer number
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        public async Task<ConsumerMeterViewModel?> GetConsumerByConsumerNo(string consumerNo)
        {
            var _data = await (from c in _dbContext.Consumers
                               join p in _dbContext.Persons on c.PersonId equals p.PersonId
                               join cwm in _dbContext.ConsumerWiseMeters on c.Consumerid equals cwm.ConsumerId
                               join m in _dbContext.Meters on cwm.MeterId equals m.Id
                               join lk in _dbContext.Lookups on m.MeterCategory equals lk.Id into meterCatLookup
                               from lk in meterCatLookup.DefaultIfEmpty()
                               join cwmlk in _dbContext.Lookups on cwm.MeterOwnerType equals cwmlk.Id into cwmlkinfo
                               from cwmlk in cwmlkinfo.DefaultIfEmpty()
                               where c.IsActive && !c.IsDeleted && c.ConsumerNo == consumerNo && cwm.IsActiveMeter
                               select new ConsumerMeterViewModel
                               {
                                   ConsumerWiseMeterId = cwm.ConsumerWiseMeterId,
                                   ConsumerId = c.Consumerid,
                                   ConsumerName = c.Fullname,
                                   ConsumerNo = c.ConsumerNo,
                                   MeterId = m.Id,
                                   MeterNo = m.Meterserialno,
                                   Phase = m.Phase != null ? m.Phase : null,
                                   MeterInstallDate = cwm.MeterInstallDate,
                                   Displaydigit = m.Displaydigit,
                                   MeterMake = m.Metermanufacturename,
                                   MF = m.MF,
                                   LastReading = cwm.LastMeterReadingUnit,
                                   MeterCategory = m.MeterCategory,
                                   MeterCategoryDesc = lk != null ? lk.Shortdescription : null,
                                   MeterOwnerType = cwm.MeterOwnerType,
                                   MeterOwnerTypeDesc = cwmlk != null ? cwmlk.Longdescription : null
                               }).FirstOrDefaultAsync();

            var _meterReading = await _dbContext.Meterreadings
                                .Where(mr => mr.Meterid == _data.MeterNo && mr.IsActive && !mr.IsDeleted)
                                .OrderByDescending(mr => mr.Metercurrentreadingddate)
                                .FirstOrDefaultAsync();

            if (_meterReading != null)
            {
                var _billInfo = await _dbContext.BillingHeaders
                                .Where(bh => bh.ConsumerId == _data.ConsumerId && bh.FinyearId == _meterReading.Finyearid && bh.FinyearDetailId == _meterReading.Finyeardetailid
                                            && bh.BillStatus != BillStatus.Cancelled.ToString())
                                .FirstOrDefaultAsync();

                _data.CurrentReading = _meterReading.Metercurrreading;
                _data.MeterReadingId = _meterReading.Meterreadingid;
                _data.LastReading = _meterReading.Meterpastreading;
                _data.IsBillGenerated = _billInfo != null;
            }

            return _data;
        }

        public async Task<List<Consumer>> GetAllConsumers()
        {
            return await _dbContext.Consumers.Where(c => c.IsActive == true && c.IsDeleted == false).ToListAsync();
        }

        /// <summary>
        /// Method for get Consumer 360 data
        /// </summary>
        /// <param name="searchParam"></param>
        /// <returns></returns>
        public async Task<(List<Consumer360ViewModel>, int)> GetConsumer360Data(BaseSearchShortParams searchParam)
        {
            var consumers = await (from c in _dbContext.Consumers.AsNoTracking()
                                   join p in _dbContext.Persons.AsNoTracking() on c.PersonId equals p.PersonId
                                   join cwm in _dbContext.ConsumerWiseMeters.AsNoTracking() on c.Consumerid equals cwm.ConsumerId
                                   join cma in _dbContext.ConsumerMeterInstallationInfos.AsNoTracking() on c.Consumerid equals cma.ConsumerId
                                   join ct in _dbContext.Consumertariffcategorysupplytypes.AsNoTracking() on c.Consumerid equals ct.Consumerid
                                   join t in _dbContext.Tariffcategories.AsNoTracking() on ct.Tariffcategoryid equals t.TariffCategoryId
                                   join lkp in _dbContext.Lookups on c.ConsumerStatus equals lkp.Id
                                   join lkparear in _dbContext.Lookups on c.AreaTypeid equals lkparear.Id into lkparearinfo
                                   from lkparear in lkparearinfo.DefaultIfEmpty()
                                   join cbd in _dbContext.ConsumerBankInfos.AsNoTracking() on c.Consumerid equals cbd.ConsumerId into cbdinfo
                                   from cbd in cbdinfo.DefaultIfEmpty()
                                   join bm in _dbContext.Banks.AsNoTracking() on cbd.BankId equals bm.Id into bminfo
                                   from bm in bminfo.DefaultIfEmpty()
                                   join lkpactype in _dbContext.Lookups.AsNoTracking() on cbd.AccountTypeId equals lkpactype.Id into lkpactypeinfo
                                   from lkpactype in lkpactypeinfo.DefaultIfEmpty()
                                   join lkpapttype in _dbContext.Lookups.AsNoTracking() on c.ApplicantType equals lkpapttype.Id into lkpapttypeinfo
                                   from lkpapttype in lkpapttypeinfo.DefaultIfEmpty()
                                   join cp in _dbContext.ConnectionPurposes.AsNoTracking() on c.ConnectionPurposeId equals cp.Id into cppurposeinfo
                                   from cp in cppurposeinfo.DefaultIfEmpty()
                                   where c.IsActive && !c.IsDeleted && cwm.IsActiveMeter
                                   select new Consumer360ViewModel
                                   {
                                       ConsumerId = c.Consumerid,
                                       ServiceAccountNo = c.ServiceAccountNo,
                                       ConsumerNo = c.ConsumerNo,
                                       ConsumerName = c.Fullname,
                                       ConsumerGuardianName = p.GuardianName,
                                       MeterNo = c.Meterid,
                                       MobileNo = p.PhoneNo,
                                       Email = p.EmailId,
                                       Street = p.AddressLine1 + " " + p.AddressLine2 + " " + p.Landmark,
                                       District = p.District,
                                       City = p.TownVillage,
                                       State = p.StateName,
                                       MeterInstallDate = cwm.MeterInstallDate,
                                       AreaType = lkparear != null ? lkparear.Shortdescription : null,
                                       Phase = cwm.Phase,
                                       Load = cwm.Connectionload,
                                       ConsumerStatus = lkp.Shortdescription,
                                       PremiseId = cma.PremiseId,
                                       TariffCategory = t.TariffCategoryLongDesc,
                                       EBillRegistered = c.IsEbillRequired ? "Yes" : "No",
                                       ApplicantType = lkpapttype != null ? lkpapttype.Shortdescription : null,
                                       BankName = bm != null ? bm.BankName : null,
                                       IFSCCode = bm != null ? bm.IFSCCode : null,
                                       AccountNo = cbd != null ? cbd.AccountNo : null,
                                       AccountType = lkpactype != null ? lkpactype.Longdescription : null,
                                       IsDiscomEmployee = c.IsDiscomEmployee ? "Yes" : "No",
                                       DiscomEmpCode = c.DiscomeEmpCode,
                                       DiscomEmpDesignation = c.DiscomGradeDesignation,
                                       ConnectionPurpose = cp != null ? cp.LongDescription : null
                                   }).ToListAsync();


            if (!string.IsNullOrEmpty(searchParam.SearchColumn))
            {
                consumers = _genericMethodUtility.FilterListData(consumers, searchParam.SearchColumn, searchParam.SearchText.ToLower(), searchParam.SearchDataType);
            }
            int total = consumers.Count();
            consumers = _genericMethodUtility.UsePagingSortingInData(consumers, searchParam.PageNo, searchParam.PageSize, searchParam.OrderByColumn, searchParam.OrderBy);
            var result = consumers.FirstOrDefault() != null
                                     ? new List<Consumer360ViewModel> { consumers.FirstOrDefault()! }
                                     : new List<Consumer360ViewModel>();

            return (result, total);
        }

        /// <summary>
        /// Method for get Consumer 360 Meter Change data
        /// </summary>
        /// <param name="searchParam"></param>
        /// <returns></returns>
        public async Task<(List<Consumer360MeterChangeViewModel>, int)> GetConsumer360MeterChangeData(Consumer360SearchParam searchParam)
        {
            var _data = await (from c in _dbContext.Consumers.AsNoTracking()
                               join cwm in _dbContext.ConsumerWiseMeters.AsNoTracking() on c.Consumerid equals cwm.ConsumerId
                               join m in _dbContext.Meters.AsNoTracking() on cwm.MeterId equals m.Id
                               join l in _dbContext.Lookups.AsNoTracking() on m.Phase equals l.Id into phaseLookup
                               from l in phaseLookup.DefaultIfEmpty()
                               where c.IsActive && !c.IsDeleted && c.Consumerid == searchParam.ConsumerId && cwm.IsActiveMeter
                               select new Consumer360MeterChangeViewModel
                               {
                                   MeterId = m.Id,
                                   MeterNo = m.Meterserialno,
                                   Phase = m.Phase != null ? l.Syscode : null,
                                   MeterChangeDate = m.UpdatedOn ?? DateTime.MinValue,
                                   Displaydigit = m.Displaydigit,
                                   MeterMake = m.Metermanufacturename,
                                   MF = m.MF,
                               }).ToListAsync();

            int total = _data.Count();
            _data = _genericMethodUtility.UsePagingSortingInData(_data, searchParam.PageNo, searchParam.PageSize, searchParam.OrderByColumn, searchParam.OrderBy);
            return (_data, total);
        }

        /// <summary>
        /// Method for getting consumer details by consumer number
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        public async Task<ConsumerDataViewModel> GetConsumerInfoByConsumerNo(string consumerNo)
        {
            var consumer = await (
                        from c in _dbContext.Consumers.AsNoTracking()
                        join p in _dbContext.Persons on c.PersonId equals p.PersonId
                        join cs in _dbContext.ConsumerSupplyInfos.AsNoTracking() on c.Consumerid equals cs.ConsumerId
                        join tc in _dbContext.Tariffcategories.AsNoTracking() on cs.TariffId equals tc.TariffCategoryId
                        where c.ConsumerNo == consumerNo && c.IsActive && !c.IsDeleted
                        select new ConsumerDataViewModel
                        {
                            ConsumerId = c.Consumerid,
                            ConsumerNo = c.ConsumerNo,
                            ConsumerName = p.FirstName + " " + p.LastName,
                            FirstName = p.FirstName,
                            LastName = p.LastName,
                            MobileNo = p.PhoneNo,
                            Email = p.EmailId,
                            TariffCategory = tc.TariffCategoryLongDesc,
                            TariffCategoryCode = tc.TariffCategorySysCode,
                            TariffCategoryId = cs.TariffId
                        }).FirstOrDefaultAsync();

            return consumer;
        }

        /// <summary>
        /// Method for getting consumer address details by consumer number
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        public async Task<ConsumerAddressDataViewModel> GetConsumerAddressInfoByConsumerNo(string consumerNo)
        {
            var consumer = await (
                        from c in _dbContext.Consumers.AsNoTracking()
                        join cs in _dbContext.ConsumerSupplyInfos.AsNoTracking() on c.Consumerid equals cs.ConsumerId
                        join tc in _dbContext.Tariffcategories.AsNoTracking() on cs.TariffId equals tc.TariffCategoryId
                        join p in _dbContext.Persons on c.PersonId equals p.PersonId
                        where c.ConsumerNo == consumerNo && c.IsActive && !c.IsDeleted
                        select new ConsumerAddressDataViewModel
                        {
                            ConsumerId = c.Consumerid,
                            ConsumerNo = c.ConsumerNo,
                            ConsumerName = p.FirstName + " " + p.LastName,
                            FirstName = p.FirstName,
                            LastName = p.LastName,
                            MobileNo = p.PhoneNo,
                            Email = p.EmailId,
                            TariffCategory = tc.TariffCategoryLongDesc,
                            TariffCategoryCode = tc.TariffCategorySysCode,
                            TariffCategoryId = cs.TariffId,
                            HouseNo = p.HouseNo,
                            GuardianName = p.GuardianName,
                            AddressLine1 = p.AddressLine1,
                            AddressLine2 = p.AddressLine2,
                            Landmark = p.Landmark,
                            PostalCode = p.PostalCode,
                            TownVillage = p.TownVillage,
                            District = p.District,
                            State = p.StateName,
                            Country = p.CountryName,
                            CountryId = p.CountryId,
                            StateId = p.StateId,
                            DistrictId = p.CityId,
                            TownVillageId = p.StreetId,
                            FullAddress = p.FullAddress
                        }).FirstOrDefaultAsync();

            return consumer;
        }
        public async Task<List<ConsumerSupplyTypeViewModel>> GetSupplyTypeByProcessGroupIdAsync(int processGroupId)
        {
            var supplyType = await (from pg in _dbContext.BillingGroupMappings.AsNoTracking()
                                    join st in _dbContext.Supplytypes on pg.Supplytypeid equals st.Supplytypeid
                                    where pg.Billinggroupid == processGroupId && pg.IsActive && !pg.IsDeleted
                                    select new ConsumerSupplyTypeViewModel
                                    {
                                        SupplyTypeId = st.Supplytypeid,
                                        SupplyTypeCode = st.Supplytypesyscode,
                                        SupplyTypeDesc = st.Supplytypeshortdesc
                                    }).Distinct().ToListAsync();

            return supplyType;
        }

        /// <summary>
        /// Method for Get Consumer Last Serial No
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetLastConsumerSerialNo()
        {
            var _lastNo = await _dbContext.Consumers.OrderByDescending(c => c.ConsumerSequenceNo).Select(c => c.ConsumerSequenceNo).FirstOrDefaultAsync();
            return _lastNo;
        }
    }
}
