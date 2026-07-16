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
    public class LedgerRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : Repository<Ledger>(dbContext), ILedgerRepository
    {
        private readonly EsaysoftRmsContext _dbContext = dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility = genericMethodUtility;

        public IQueryable<Ledger> GetLedgersQuery()
        {
            return _dbContext.Ledgers
                .Where(s => s.IsActive && !s.IsDeleted)
                .Select(l => new Ledger
                {
                    Ledgerid = l.Ledgerid,
                    Ledgeraltid = l.Ledgeraltid,
                    Ledgersyscode = l.Ledgersyscode,
                    Ledgershortdesc = l.Ledgershortdesc,
                    Ledgerlongdesc = l.Ledgerlongdesc,
                    Ledgerparentid = l.Ledgerparentid,
                    Isgeneralledger = l.Isgeneralledger,
                    Serviceid = l.Serviceid
                });
        }

        public async Task<List<Ledger>> GetLedgers()
        {
            return await GetLedgersQuery().ToListAsync();
        }

        public async Task<(List<Ledger> ledgers, int total)> GetAllLedgerByParam(BaseSearchShortParams paramsObj)
        {
            var ledgers = GetLedgersQuery();

            if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
            {
                ledgers = _genericMethodUtility.FilterListData(ledgers, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
            }
            int total = await ledgers.CountAsync();
            ledgers = _genericMethodUtility.UsePagingSortingInData(ledgers, paramsObj.PageNo, paramsObj.PageSize, paramsObj.OrderByColumn, paramsObj.OrderBy);
            var result = await ledgers.ToListAsync();

            return (result, total);
        }

        public LedgerViewModel GetLedgerById(int ledgerId)
        {
            var ledgerViewModels = (from l in _dbContext.Ledgers
                                    where l.IsActive == true && l.IsDeleted == false && l.Ledgerid == ledgerId
                                    select new LedgerViewModel()
                                    {
                                        Ledgerid = l.Ledgerid,
                                        Ledgershortdesc = l.Ledgershortdesc,
                                        Ledgerlongdesc = l.Ledgerlongdesc,
                                        Ledgeraltid = l.Ledgeraltid,
                                        Ledgersyscode = l.Ledgersyscode,
                                        Ledgerparentid = l.Ledgerparentid,
                                        Isgeneralledger = l.Isgeneralledger,
                                        Createddate = l.CreatedOn,
                                        Createdby = l.Createdby,
                                        Updateddate = l.UpdatedOn,
                                        Updatedby = l.Updatedby,
                                        Isactive = l.IsActive,
                                        Isdelete = l.IsDeleted,
                                        Serviceid = l.Serviceid
                                    }).FirstOrDefault();

            return ledgerViewModels;
        }

        public async Task<Ledger> GetById(int ledgerId)
        {
            return await _dbContext.Ledgers.Where(s => s.IsActive == true && s.IsDeleted == false && s.Ledgerid == ledgerId)
                                            .FirstOrDefaultAsync();
        }

        public IList<LedgerViewModel> GetAllLedgerHeads(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                var objdata = (from obj in _dbContext.Ledgers
                               where obj.IsDeleted == false && obj.IsActive == true && obj.Ledgerparentid == null
                               select new LedgerViewModel()
                               {
                                   Ledgerid = obj.Ledgerid,
                                   Ledgershortdesc = obj.Ledgershortdesc,
                                   Ledgerlongdesc = obj.Ledgerlongdesc,
                                   Ledgeraltid = obj.Ledgeraltid,
                                   Ledgersyscode = obj.Ledgersyscode,
                                   Ledgerparentid = obj.Ledgerparentid ?? 0,
                                   Isgeneralledger = obj.Isgeneralledger,
                                   Createddate = obj.CreatedOn,
                                   Createdby = obj.Createdby,
                                   Updateddate = obj.UpdatedOn,
                                   Updatedby = obj.Updatedby,
                                   Isactive = obj.IsActive,
                                   Isdelete = obj.IsDeleted,
                                   Serviceid = obj.Serviceid
                               }).ToList();

                //List<LedgerViewModel> listledgerViewModel = new();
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

        public IList<LedgerViewModel> GetAllSubLedgerHeads(BaseSearchShortParams paramsObj, long? LedgerId)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                var objdata = (((from obj in _dbContext.Ledgers
                                 where obj.IsDeleted == false && obj.IsActive == true
                                 && obj.Ledgerparentid == null && obj.Ledgerid == LedgerId
                                 select new LedgerViewModel()
                                 {
                                     Ledgerid = obj.Ledgerid,
                                     Ledgershortdesc = obj.Ledgershortdesc,
                                     Ledgerlongdesc = obj.Ledgerlongdesc,
                                     Ledgeraltid = obj.Ledgeraltid,
                                     Ledgersyscode = obj.Ledgersyscode,
                                     Ledgerparentid = obj.Ledgerparentid ?? 0,
                                     Isgeneralledger = obj.Isgeneralledger,
                                     Createddate = obj.CreatedOn,
                                     Createdby = obj.Createdby,
                                     Updateddate = obj.UpdatedOn,
                                     Updatedby = obj.Updatedby,
                                     Isactive = obj.IsActive,
                                     Isdelete = obj.IsDeleted,
                                     Serviceid = obj.Serviceid
                                 }).Except
                              (from obj in _dbContext.Ledgers
                               where obj.IsDeleted == false && obj.IsActive == true && obj.Ledgerparentid > 0
                               select new LedgerViewModel()
                               {
                                   Ledgerid = obj.Ledgerparentid ?? 0,
                                   Ledgershortdesc = obj.Ledgershortdesc,
                                   Ledgerlongdesc = obj.Ledgerlongdesc,
                                   Ledgeraltid = obj.Ledgeraltid,
                                   Ledgersyscode = obj.Ledgersyscode,
                                   Ledgerparentid = obj.Ledgerparentid ?? 0,
                                   Isgeneralledger = obj.Isgeneralledger,
                                   Createddate = obj.CreatedOn,
                                   Createdby = obj.Createdby,
                                   Updateddate = obj.UpdatedOn,
                                   Updatedby = obj.Updatedby,
                                   Isactive = obj.IsActive,
                                   Isdelete = obj.IsDeleted,
                                   Serviceid = obj.Serviceid
                               }))
                              .Union
                              (from obj in _dbContext.Ledgers
                               where obj.IsDeleted == false && obj.IsActive == true && obj.Ledgerparentid > 0
                               select new LedgerViewModel()
                               {
                                   Ledgerid = obj.Ledgerid,
                                   Ledgershortdesc = obj.Ledgershortdesc,
                                   Ledgerlongdesc = obj.Ledgerlongdesc,
                                   Ledgeraltid = obj.Ledgeraltid,
                                   Ledgersyscode = obj.Ledgersyscode,
                                   Ledgerparentid = obj.Ledgerparentid ?? 0,
                                   Isgeneralledger = obj.Isgeneralledger,
                                   Createddate = obj.CreatedOn,
                                   Createdby = obj.Createdby,
                                   Updateddate = obj.UpdatedOn,
                                   Updatedby = obj.Updatedby,
                                   Isactive = obj.IsActive,
                                   Isdelete = obj.IsDeleted,
                                   Serviceid = obj.Serviceid
                               })
                              ).ToList();

                //List<LedgerViewModel> listledgerViewModel = new();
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

        public async Task<int> ExsistLedgerCode(long ledgerId, string lCode)
        {
            if (ledgerId > 0)
            {
                return await _dbContext.Ledgers.Where(s => s.IsActive == true && s.IsDeleted == false && s.Ledgerid != ledgerId && s.Ledgersyscode == lCode).CountAsync();
            }
            else
            {
                return await _dbContext.Ledgers.Where(s => s.IsActive == true && s.IsDeleted == false && s.Ledgersyscode == lCode).CountAsync();
            }
        }
    }
}
