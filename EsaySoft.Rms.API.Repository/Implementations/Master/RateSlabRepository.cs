using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class RateSlabRepository : Repository<Rateslab>, IRateSlabRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;
        public RateSlabRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericUtility = genericUtility;
        }

        public IList<RateSlabViewModel> GetAllRateSlab(BaseSearchShortParams paramsObj)
        {
            int totalnoRowCnt = 0;
            int iPageNo = 0;
            int iPagesize = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;
                var rateSlabViewModels = (from s in _dbContext.Rateslabs
                                          join lk in _dbContext.Lookups on s.Uomid equals lk.Id
                                          join lk1 in _dbContext.Lookups on s.Rateslabtypeperiodid equals lk1.Id into lk1Join
                                          from lj in lk1Join.DefaultIfEmpty()
                                          where s.IsDeleted == false && s.IsActive == true
                                          orderby s.Rateslabid descending
                                          select new RateSlabViewModel()
                                          {
                                              Rateslabid = s.Rateslabid,
                                              Rateslabaltid = s.Rateslabaltid,
                                              Rateslabsyscode = s.Rateslabsyscode,
                                              Rateslabshortdesc = s.Rateslabshortdesc,
                                              Rateslablongdesc = s.Rateslablongdesc,
                                              Rateslabtype = s.Rateslabtype,
                                              IsActive = s.IsActive,
                                              Startdate = s.Startdate,
                                              Enddate = s.Enddate,
                                              CreatedOn = s.CreatedOn,
                                              Createdby = s.Createdby,
                                              UpdatedOn = s.UpdatedOn,
                                              Updatedby = s.Updatedby,
                                              IsDeleted = s.IsDeleted,
                                              IsSlab = s.Rateslabtype == "VR",
                                              Serviceid = s.Serviceid,
                                              Istodapply = s.Istodapply,
                                              Uomid = s.Uomid,
                                              Uomdesc = lk.Longdescription,
                                              RateSlabTypePeriodId = s.Rateslabtypeperiodid,
                                              RateSlabTypePeriodDesc = lj.Longdescription == null ? "" : lj.Longdescription,
                                              CreatedbyName = s.Createdby,
                                              UpdatedbyName = s.Updatedby
                                          }).ToList();
                if (rateSlabViewModels != null && rateSlabViewModels.Count > 0)
                {
                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        rateSlabViewModels = _genericUtility.FilterListData(rateSlabViewModels, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }
                    totalnoRowCnt = rateSlabViewModels.Count;

                    rateSlabViewModels = _genericUtility.UsePagingSortingInData(rateSlabViewModels, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);
                    rateSlabViewModels.ForEach(o => { o.TotalRowNo = totalnoRowCnt; });

                }
                return rateSlabViewModels;
            }
            else
                return null;
        }

        public RateSlabViewModel GetRateSlabById(int rateSlabId)
        {
            var rateSlabViewModel = (from s in _dbContext.Rateslabs
                                     join lk in _dbContext.Lookups on s.Uomid equals lk.Id
                                     //join lk1 in _dbContext.Lookups on s.Rateslabtypeperiodid equals lk1.Id
                                     join lk1 in _dbContext.Lookups on s.Rateslabtypeperiodid equals lk1.Id into lk1Join
                                     from lj in lk1Join.DefaultIfEmpty()
                                     where s.IsDeleted == false && s.IsActive == true && s.Rateslabid == rateSlabId
                                     orderby s.Rateslabid
                                     select new RateSlabViewModel()
                                     {
                                         Rateslabid = s.Rateslabid,
                                         Rateslabaltid = s.Rateslabaltid,
                                         Rateslabsyscode = s.Rateslabsyscode,
                                         Rateslabshortdesc = s.Rateslabshortdesc,
                                         Rateslablongdesc = s.Rateslablongdesc,
                                         Rateslabtype = s.Rateslabtype,
                                         IsActive = s.IsActive,
                                         Startdate = s.Startdate,
                                         Enddate = s.Enddate,
                                         CreatedOn = s.CreatedOn,
                                         Createdby = s.Createdby,
                                         UpdatedOn = s.UpdatedOn,
                                         Updatedby = s.Updatedby,
                                         IsDeleted = s.IsDeleted,
                                         IsSlab = s.Rateslabtype == "VR",
                                         Serviceid = s.Serviceid,
                                         Istodapply = s.Istodapply,
                                         Uomid = s.Uomid,
                                         Uomdesc = lk.Longdescription,
                                         RateSlabTypePeriodId = s.Rateslabtypeperiodid,
                                         RateSlabTypePeriodDesc = lj.Longdescription
                                     }).FirstOrDefault();

            return rateSlabViewModel;
        }

        public IList<RateSlabViewModel> GetAllRateSlabUntagg(BaseSearchShortParams paramsObj)
        {
            int totalnoRowCnt = 0;
            int iPageNo = 0;
            int iPagesize = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;
                var rateSlabViewModels = (from s in _dbContext.Rateslabs
                                          join lk in _dbContext.Lookups on s.Uomid equals lk.Id
                                          //join lk1 in _dbContext.Lookups on s.Rateslabtypeperiodid equals lk1.Id
                                          join lk1 in _dbContext.Lookups on s.Rateslabtypeperiodid equals lk1.Id into lk1Join
                                          from lj in lk1Join.DefaultIfEmpty()
                                          where s.IsDeleted == false && s.IsActive == true && !(from o in _dbContext.Rateslabdetails select o.RateSlabId).Contains(s.Rateslabid)
                                          orderby s.Rateslabid
                                          select new RateSlabViewModel()
                                          {
                                              Rateslabid = s.Rateslabid,
                                              Rateslabaltid = s.Rateslabaltid,
                                              Rateslabsyscode = s.Rateslabsyscode,
                                              Rateslabshortdesc = s.Rateslabshortdesc,
                                              Rateslablongdesc = s.Rateslablongdesc,
                                              Rateslabtype = s.Rateslabtype,
                                              IsActive = s.IsActive,
                                              Startdate = s.Startdate,
                                              Enddate = s.Enddate,
                                              CreatedOn = s.CreatedOn,
                                              Createdby = s.Createdby,
                                              UpdatedOn = s.UpdatedOn,
                                              Updatedby = s.Updatedby,
                                              IsDeleted = s.IsDeleted,
                                              IsSlab = s.Rateslabtype == "VR",
                                              Serviceid = s.Serviceid,
                                              Istodapply = s.Istodapply,
                                              Uomid = s.Uomid,
                                              Uomdesc = lk.Longdescription,
                                              RateSlabTypePeriodId = s.Rateslabtypeperiodid,
                                              RateSlabTypePeriodDesc = lj.Longdescription
                                          }).ToList();

                return rateSlabViewModels;
            }
            else
                return null;
        }

        public Task<int> CheckRateSlabExist(string code, int rateSlabId)
        {
            if (rateSlabId > 0)
            {
                return _dbContext.Rateslabs.Where(s => s.IsActive == true && s.IsDeleted == false && s.Rateslabid != rateSlabId && s.Rateslabsyscode == code).CountAsync();

            }
            else
            {
                return _dbContext.Rateslabs.Where(s => s.IsActive == true && s.IsDeleted == false && s.Rateslabsyscode == code).CountAsync();
            }
        }

        public List<RateSlabDetailViewModel> GetRateSlabDtlRecordsByRateSlabID(int rateslabId)
        {
            List<RateSlabDetailViewModel> lstRSDetailVM = new List<RateSlabDetailViewModel>();

            lstRSDetailVM = (from rsd in _dbContext.Rateslabdetails
                             where rsd.IsActive == true && rsd.IsDeleted == false
                             && rsd.RateSlabId == rateslabId
                             select new RateSlabDetailViewModel()
                             {
                                 Rateslabdetailid = rsd.Id,
                                 Rateslabid = rsd.RateSlabId,
                                 Minunit = rsd.MinUnit,
                                 Maxunit = rsd.MaxUnit,
                                 Unitprice = rsd.UnitPrice,
                                 Unitpercentage = rsd.UnitPercentage,
                                 Validationapply = rsd.ValidationApplied,
                                 Validationrule = rsd.ValidationRule == null ? "" : rsd.ValidationRule,
                                 Validationvalue = rsd.ValidationValue,
                                 PercentComponentId = rsd.PercentComponentid,
                                 CalculationBasis = rsd.CalculationBasis,
                                 Startdate = rsd.StartDate,
                                 Enddate = rsd.EndDate,
                                 Createdby = rsd.Createdby,
                                 Createddate = DateTime.SpecifyKind(rsd.CreatedOn, DateTimeKind.Utc),
                                 Updatedby = rsd.Updatedby,
                                 Updateddate = rsd.UpdatedOn,
                                 Isactive = rsd.IsActive,
                                 Isdeleted = rsd.IsDeleted

                             }).ToList();
            return lstRSDetailVM;
        }
    }
}
