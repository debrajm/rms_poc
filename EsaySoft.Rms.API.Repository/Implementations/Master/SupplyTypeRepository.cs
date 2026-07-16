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
    public class SupplyTypeRepository : Repository<Supplytype>, ISupplyTypeRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public SupplyTypeRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;            //_logger = logger;
            _genericMethodUtility = genericMethodUtility;
        }
        public IList<SupplyTypeViewModel> GetAllSupplyType(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                var supplyTypeViewModels = (from st in _dbContext.Supplytypes
                                            where st.IsDeleted == false && st.IsActive == true
                                            orderby st.Supplytypeid descending
                                            select new SupplyTypeViewModel()
                                            {
                                                Supplytypeid = st.Supplytypeid,
                                                Supplytypealtid = st.Supplytypealtid,
                                                Supplytypesyscode = st.Supplytypesyscode,
                                                IsActive = st.IsActive,
                                                Supplytypeshortdesc = st.Supplytypeshortdesc,
                                                Supplytypelongdesc = st.Supplytypelongdesc,
                                                CreatedOn = st.CreatedOn,
                                                Createdby = st.Createdby,
                                                UpdatedOn = st.UpdatedOn,
                                                Updatedby = st.Updatedby,
                                                IsDeleted = st.IsDeleted,
                                                Serviceid = (int)st.Serviceid
                                            }).ToList();

                if (supplyTypeViewModels.Count() > 0)
                {

                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        supplyTypeViewModels = _genericMethodUtility.FilterListData(supplyTypeViewModels, paramsObj.SearchColumn, paramsObj.SearchText, paramsObj.SearchDataType);
                    }
                    int totPage = supplyTypeViewModels.Count();

                    supplyTypeViewModels = _genericMethodUtility.UsePagingSortingInData(supplyTypeViewModels, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);

                    supplyTypeViewModels.ForEach(t => { t.TotalRowNo = totPage; });
                }
                return supplyTypeViewModels;
            }
            else
                return null;
        }
        public SupplyTypeViewModel GetDetailsSupplyTypeById(int Supplytypeid)
        {
            SupplyTypeViewModel supplyTypeViewModels = (from st in _dbContext.Supplytypes
                                                        where st.IsDeleted == false && st.IsActive == true
                                                        && st.Supplytypeid == Supplytypeid
                                                        select new SupplyTypeViewModel()
                                                        {
                                                            Supplytypeid = st.Supplytypeid,
                                                            Supplytypealtid = st.Supplytypealtid,
                                                            Supplytypesyscode = st.Supplytypesyscode,
                                                            IsActive = st.IsActive,
                                                            Supplytypeshortdesc = st.Supplytypeshortdesc,
                                                            Supplytypelongdesc = st.Supplytypelongdesc,
                                                            CreatedOn = st.CreatedOn,
                                                            Createdby = st.Createdby,
                                                            UpdatedOn = st.UpdatedOn,
                                                            Updatedby = st.Updatedby,
                                                            IsDeleted = st.IsDeleted,
                                                            Serviceid = (int)st.Serviceid
                                                        }).FirstOrDefault();

            return supplyTypeViewModels;
        }

        public async Task<IList<SupplyTypeViewModel>> GetAllSupplyTypes()
        {
            var supplyTypeViewModels = await (from st in _dbContext.Supplytypes
                                              where st.IsDeleted == false && st.IsActive == true
                                              orderby st.Supplytypeid descending
                                              select new SupplyTypeViewModel()
                                              {
                                                  Supplytypeid = st.Supplytypeid,
                                                  Supplytypealtid = st.Supplytypealtid,
                                                  Supplytypesyscode = st.Supplytypesyscode,
                                                  IsActive = st.IsActive,
                                                  Supplytypeshortdesc = st.Supplytypeshortdesc,
                                                  Supplytypelongdesc = st.Supplytypelongdesc,
                                                  CreatedOn = st.CreatedOn,
                                                  Createdby = st.Createdby,
                                                  UpdatedOn = st.UpdatedOn,
                                                  Updatedby = st.Updatedby,
                                                  IsDeleted = st.IsDeleted,
                                                  CreatedbyName = st.Createdby,
                                                  UpdatedbyName = st.Updatedby
                                              }).ToListAsync();

            return supplyTypeViewModels;
        }

        public async Task<int> CheckSupplyTypeCodeExistence(int supplyTypeId, string SupplyCode)
        {
            if (supplyTypeId > 0)
            {
                return await _dbContext.Supplytypes.Where(s => s.Supplytypesyscode == SupplyCode && s.Supplytypeid != supplyTypeId && s.IsActive == true && s.IsDeleted == false).CountAsync();

            }
            else
            {
                return await _dbContext.Supplytypes.Where(s => s.Supplytypesyscode == SupplyCode && s.IsActive == true && s.IsDeleted == false).CountAsync();
            }

        }

        public async Task<int> GetIdBySysCode(string sysCode)
        {
            sysCode = sysCode.Trim().ToLower();

            return await _dbContext.Supplytypes.Where(s => s.Supplytypesyscode != null && s.Supplytypesyscode.ToLower() == sysCode).
                Select(s => s.Supplytypeid).FirstOrDefaultAsync();
        }
    }
}
