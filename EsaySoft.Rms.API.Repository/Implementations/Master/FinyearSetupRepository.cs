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
    public class FinyearSetupRepository : Repository<FinyearSetup>, IFinyearSetupRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public FinyearSetupRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        /// <summary>
        /// Method for get all Financial year Setup
        /// </summary>
        /// <param name="paramsObj"></param>
        /// <returns></returns>
        public IList<FinyearSetupViewModel> GetAllFinyearSetup(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                var objdata = (from obj in _dbContext.FinyearSetups
                               join c in _dbContext.Companies on obj.Companyid equals c.CompanyId
                               join s in _dbContext.Services on obj.Serviceid equals s.Serviceid
                               where obj.IsDeleted == false && obj.IsActive == true
                               orderby obj.Id descending
                               select new FinyearSetupViewModel()
                               {
                                   Companyid = obj.Companyid,
                                   Serviceid = obj.Serviceid,
                                   CompanyName = c.CompanyName,
                                   ServiceName = s.Servicelongdesc,
                                   Startmonth = obj.Startmonth,
                                   Endmonth = obj.Endmonth,
                                   Id = obj.Id,
                                   Createddate = obj.CreatedOn,
                                   Createdby = obj.Createdby,
                                   Updateddate = obj.UpdatedOn,
                                   Updatedby = obj.Updatedby,
                                   Isactive = obj.IsActive,
                                   Isdelete = obj.IsDeleted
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

        /// <summary>
        /// Method for Get Financial Year Setup By Id
        /// </summary>
        /// <param name="finyearSetupId"></param>
        /// <returns></returns>
        public FinyearSetupViewModel GetFinyearSetupById(int finyearSetupId)
        {
            var finyearSetupViewModels = (from l in _dbContext.FinyearSetups
                                          join c in _dbContext.Companies on l.Companyid equals c.CompanyId
                                          join s in _dbContext.Services on l.Serviceid equals s.Serviceid
                                          where l.IsActive == true && l.IsDeleted == false && l.Id == finyearSetupId
                                          select new FinyearSetupViewModel()
                                          {
                                              Companyid = l.Companyid,
                                              Startmonth = l.Startmonth,
                                              CompanyName = c.CompanyName,
                                              ServiceName = s.Servicelongdesc,
                                              Endmonth = l.Endmonth,
                                              Id = l.Id,
                                              Createddate = l.CreatedOn,
                                              Createdby = l.Createdby,
                                              Updateddate = l.UpdatedOn,
                                              Updatedby = l.Updatedby,
                                              Isactive = l.IsActive,
                                              Isdelete = l.IsDeleted,
                                              Serviceid = l.Serviceid
                                          }).FirstOrDefault();

            return finyearSetupViewModels;
        }

        /// <summary>
        /// Method for Return FinyearSetup Data by Id
        /// </summary>
        /// <param name="finyearSetupId"></param>
        /// <returns></returns>
        public async Task<FinyearSetup> GetById(int finyearSetupId)
        {
            return await _dbContext.FinyearSetups.Where(s => s.IsActive == true && s.IsDeleted == false && s.Id == finyearSetupId)
                                            .FirstOrDefaultAsync();
        }
    }
}
