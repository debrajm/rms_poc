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
    public class BillingClassRepository : Repository<BillingClass>, IBillingClassRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;

        public BillingClassRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericUtility = genericUtility;
        }

        public IList<BillingClassViewModel> GetAllBillingClass(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            int totalnoRowCnt = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                var billingClassViewModels = (from bc in _dbContext.BillingClasses
                                              join st in _dbContext.Supplytypes on bc.Supplytypeid equals st.Supplytypeid
                                              where bc.Supplytypeid == st.Supplytypeid && bc.IsActive == true && bc.IsDeleted == false
                                              orderby bc.Billingclassid descending
                                              select new BillingClassViewModel()
                                              {
                                                  Billingclassid = bc.Billingclassid,
                                                  Billingclassshortdesc = bc.Billingclassshortdesc,
                                                  Billingclasslongdesc = bc.Billingclasslongdesc,
                                                  Supplytypeid = bc.Supplytypeid,
                                                  Serviceid = bc.Serviceid,
                                                  IsActive = bc.IsActive,
                                                  Billingclassaltid = bc.Billingclassaltid,
                                                  Billingclasssyscode = bc.Billingclasssyscode,
                                                  CreatedOn = (DateTime)bc.CreatedOn,
                                                  Createdby = bc.Createdby,
                                                  UpdatedOn = (DateTime)bc.UpdatedOn,
                                                  Updatedby = bc.Updatedby,
                                                  IsDeleted = bc.IsDeleted,
                                                  Supplytypedesc = st.Supplytypelongdesc,
                                                  CreatedbyName = bc.Createdby,
                                                  UpdatedbyName = bc.Updatedby
                                              }).ToList();

                if (billingClassViewModels != null && billingClassViewModels.Count > 0)
                {
                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        billingClassViewModels = _genericUtility.FilterListData(billingClassViewModels, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }
                    totalnoRowCnt = billingClassViewModels.Count;
                    billingClassViewModels = _genericUtility.UsePagingSortingInData(billingClassViewModels, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);

                    billingClassViewModels.ForEach(o => { o.TotalRowNo = totalnoRowCnt; });
                }
                return billingClassViewModels;

            }
            else
                return null;
        }

        public BillingClassViewModel GetBillingClassById(int billingClassId)
        {
            var billingClassViewModels = (from bc in _dbContext.BillingClasses
                                          join st in _dbContext.Supplytypes on bc.Supplytypeid equals st.Supplytypeid
                                          where bc.Supplytypeid == st.Supplytypeid && bc.Billingclassid == billingClassId
                                          select new BillingClassViewModel()
                                          {
                                              Billingclassid = bc.Billingclassid,
                                              Billingclassshortdesc = bc.Billingclassshortdesc,
                                              Billingclasslongdesc = bc.Billingclasslongdesc,
                                              Supplytypeid = bc.Supplytypeid,
                                              Serviceid = bc.Serviceid,
                                              IsActive = bc.IsActive,
                                              Billingclassaltid = bc.Billingclassaltid,
                                              Billingclasssyscode = bc.Billingclasssyscode,
                                              CreatedOn = (DateTime)bc.CreatedOn,
                                              Createdby = bc.Createdby,
                                              UpdatedOn = (DateTime)bc.UpdatedOn,
                                              Updatedby = bc.Updatedby,
                                              IsDeleted = bc.IsDeleted,
                                              Supplytypedesc = st.Supplytypelongdesc
                                          }).FirstOrDefault();

            return billingClassViewModels;
        }

        public async Task<int> CheckBillingClassCodeExistance(int billingClassId, string classSysCode)
        {
            if (billingClassId > 0)
            {
                return await _dbContext.BillingClasses.Where(s => s.Billingclasssyscode == classSysCode && s.Billingclassid != billingClassId && s.IsActive == true && s.IsDeleted == false).CountAsync();

            }
            else
            {
                return await _dbContext.BillingClasses.Where(s => s.Billingclasssyscode == classSysCode && s.IsActive == true && s.IsDeleted == false).CountAsync();
            }

        }
    }
}
