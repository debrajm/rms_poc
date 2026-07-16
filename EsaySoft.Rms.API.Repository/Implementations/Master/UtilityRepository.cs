using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class UtilityRepository : Repository<Utility>, IUtilityRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public UtilityRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }
        public IList<UtilityViewModel> GetAllUtility(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                var utilityViewModels = (from st in _dbContext.Utilities
                                         where st.IsDeleted == false && st.IsActive == true
                                         orderby st.Utilityid descending
                                         select new UtilityViewModel()
                                         {
                                             Utilityid = st.Utilityid,
                                             Utilitysyscode = st.Utilitysyscode,
                                             Utilityshortdesc = st.Utilityshortdesc,
                                             Utilitylongdesc = st.Utilitylongdesc,
                                             Createddate = st.CreatedOn,
                                             Createdby = st.Createdby,
                                             Updateddate = st.UpdatedOn,
                                             Updatedby = st.Updatedby,
                                             Isactive = st.IsActive,
                                             Isdeleted = st.IsDeleted
                                         }).ToList();

                if (utilityViewModels.Count() > 0)
                {

                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        utilityViewModels = _genericMethodUtility.FilterListData(utilityViewModels, paramsObj.SearchColumn, paramsObj.SearchText, paramsObj.SearchDataType);
                    }
                    int totPage = utilityViewModels.Count();

                    utilityViewModels = _genericMethodUtility.UsePagingSortingInData(utilityViewModels, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);

                    utilityViewModels.ForEach(t => { t.TotalRowNo = totPage; });
                }
                return utilityViewModels;
            }
            else
                return null;
        }

        public UtilityViewModel GetUtilityById(int Utilityid)
        {
            UtilityViewModel utilityViewModels = (from st in _dbContext.Utilities
                                                  where st.IsDeleted == false && st.IsActive == true
                                                  && st.Utilityid == Utilityid
                                                  select new UtilityViewModel()
                                                  {
                                                      Utilityid = st.Utilityid,
                                                      Utilitysyscode = st.Utilitysyscode,
                                                      Utilityshortdesc = st.Utilityshortdesc,
                                                      Utilitylongdesc = st.Utilitylongdesc,
                                                      Createddate = st.CreatedOn,
                                                      Createdby = st.Createdby,
                                                      Updateddate = st.UpdatedOn,
                                                      Updatedby = st.Updatedby,
                                                      Isactive = st.IsActive,
                                                      Isdeleted = st.IsDeleted
                                                  }).FirstOrDefault();

            return utilityViewModels;
        }

    }
}
