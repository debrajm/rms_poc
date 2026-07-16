using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class AdminHierarchyRepository : Repository<Adminhierarchy>, IAdminHierarchyRepository
    {
        private readonly EsaysoftRmsContext _dbContext;

        public AdminHierarchyRepository(EsaysoftRmsContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public AdminHierarchyViewModel GetAdminHierarchyById(int adminHierarchyId)
        {
            var adminHierarchyViewModels = (from ah in _dbContext.Adminhierarchies
                                            where ah.IsActive == true && ah.IsDeleted == false && ah.Adminhierarchyid == adminHierarchyId
                                            select new AdminHierarchyViewModel()
                                            {
                                                Adminhierarchyid = ah.Adminhierarchyid,
                                                Adminhierarchyshortdesc = ah.Adminhierarchyshortdesc,
                                                Adminhierarchylongdesc = ah.Adminhierarchylongdesc,
                                                Adminhierarchyaltid = ah.Adminhierarchyaltid,
                                                Adminhierarchysyscode = ah.Adminhierarchysyscode,
                                                Adminhierarchyparentid = ah.Adminhierarchyparentid,
                                                Adminhierarchyorderno = ah.Adminhierarchyorderno,
                                                Hierarchynomenclatureid = ah.Hierarchynomenclatureid,
                                                Adminhierarchyaddress = ah.Adminhierarchyaddress,
                                                Adminhierarchyphoneno = ah.Adminhierarchyphoneno,
                                                AdminhierarchyEmail = ah.AdminhierarchyEmail,
                                                CreatedOn = ah.CreatedOn,
                                                Createdby = ah.Createdby,
                                                UpdatedOn = ah.UpdatedOn,
                                                Updatedby = ah.Updatedby,
                                                IsDeleted = ah.IsDeleted,
                                                Serviceid = ah.Serviceid
                                            }).FirstOrDefault();

            var _child = _dbContext.AdminhierarchyContacts.Where(s => s.Adminhierarchyid == adminHierarchyId && s.IsActive == true && s.IsDeleted == false).ToList();
            if (_child.Any())
            {
                adminHierarchyViewModels.adminHierarchyContactsVM = new();
                foreach (var item in _child)
                {
                    AdminHierarchyContactsViewModel adminHierarchyContactsViewModel = new();

                    adminHierarchyContactsViewModel.AdminhierarchyContactId = item.AdminhierarchyContactId;
                    adminHierarchyContactsViewModel.Adminhierarchyid = item.Adminhierarchyid;
                    adminHierarchyContactsViewModel.ContactPersonName = item.ContactPersonName;
                    adminHierarchyContactsViewModel.ContactPersonPhone = item.ContactPersonPhone;
                    adminHierarchyContactsViewModel.ContactPersonEmail = item.ContactPersonEmail;
                    adminHierarchyContactsViewModel.ContactPersonDesignation = item.ContactPersonDesignation;
                    adminHierarchyContactsViewModel.Createdby = item.Createdby;
                    adminHierarchyContactsViewModel.Createddate = item.CreatedOn;
                    adminHierarchyContactsViewModel.Updateddate = item.UpdatedOn;
                    adminHierarchyContactsViewModel.Updatedby = item.Updatedby;
                    adminHierarchyContactsViewModel.Isactive = item.IsActive;
                    adminHierarchyContactsViewModel.Isdelete = item.IsDeleted;
                    adminHierarchyViewModels.adminHierarchyContactsVM.Add(adminHierarchyContactsViewModel);
                }
            }
            return adminHierarchyViewModels;
        }

        public async Task<Adminhierarchy?> GetById(int adminHierarchyId)
        {
            return await _dbContext.Adminhierarchies
                .Include(s => s.AdminhierarchyContacts)
                .Where(s => s.IsActive == true && s.IsDeleted == false && s.Adminhierarchyid == adminHierarchyId)
                .FirstOrDefaultAsync();
        }

        public async Task<IList<AdminHierarchyViewModel>> GetAllAdminHierarchy()
        {
            List<AdminHierarchyViewModel> listadminHierarchyViewModelObj = new();
            var objdata = await (from h in _dbContext.Adminhierarchies //.Include(p => p.AdminhierarchyContacts)
                                 join p in _dbContext.Hierarchynomenclatures on h.Hierarchynomenclatureid equals p.Hierarchynomenclatureid
                                 join s in _dbContext.Hierarchynomenclatures on h.Hierarchynomenclatureid equals s.Hierarchynomenclatureparentid into lftgrp
                                 from q1 in lftgrp.DefaultIfEmpty()
                                 where h.IsActive == true && h.IsDeleted == false
                                 select new AdminHierarchyViewModel()
                                 {
                                     Adminhierarchyid = h.Adminhierarchyid,
                                     Adminhierarchyshortdesc = h.Adminhierarchyshortdesc,
                                     Adminhierarchylongdesc = h.Adminhierarchylongdesc,
                                     Adminhierarchyaltid = h.Adminhierarchyaltid,
                                     Adminhierarchysyscode = h.Adminhierarchysyscode,
                                     Adminhierarchyparentid = h.Adminhierarchyparentid ?? 0,
                                     Adminhierarchyorderno = h.Adminhierarchyorderno,
                                     Hierarchynomenclatureid = h.Hierarchynomenclatureid,
                                     Hierarchynomenclaturesyscode = p.Hierarchynomenclaturesyscode,
                                     Hierarchynomenclatureshortdesc = p.Hierarchynomenclatureshortdesc,
                                     Hierarchynomenclaturelongdesc = p.Hierarchynomenclaturelongdesc,
                                     Adminhierarchyaddress = h.Adminhierarchyaddress,
                                     Adminhierarchyphoneno = h.Adminhierarchyphoneno,
                                     AdminhierarchyEmail = h.AdminhierarchyEmail,
                                     childhierarchynomenclatureid = q1.Hierarchynomenclatureid,
                                     childadminhierarchylongdesc = q1.Hierarchynomenclaturelongdesc,
                                     CreatedOn = h.CreatedOn,
                                     Createdby = h.Createdby,
                                     UpdatedOn = h.UpdatedOn,
                                     Updatedby = h.Updatedby,
                                     IsDeleted = h.IsDeleted,
                                     Serviceid = h.Serviceid,
                                     Hierarchynomenclaturelookupid = p.Hierarchynomenclaturelookupid
                                 }

                           ).ToListAsync();
            List<AdminHierarchyContactsViewModel> obj = new List<AdminHierarchyContactsViewModel>();
            if (objdata != null && objdata.Count > 0)
            {
                foreach (var ah in objdata)
                {
                    var admincontact = await (from a in _dbContext.AdminhierarchyContacts
                                              where a.Adminhierarchyid == ah.Adminhierarchyid
                                              select new AdminHierarchyContactsViewModel()
                                              {
                                                  AdminhierarchyContactId = a.AdminhierarchyContactId,
                                                  Adminhierarchyid = a.Adminhierarchyid,
                                                  ContactPersonName = a.ContactPersonName,
                                                  ContactPersonPhone = a.ContactPersonPhone,
                                                  ContactPersonEmail = a.ContactPersonEmail,
                                                  ContactPersonDesignation = a.ContactPersonDesignation,
                                                  Createdby = a.Createdby,
                                                  Createddate = a.CreatedOn,
                                                  Updateddate = a.UpdatedOn,
                                                  Updatedby = a.Updatedby,
                                                  Isactive = a.IsActive,
                                                  Isdelete = a.IsDeleted
                                              }
                                        ).ToListAsync();

                    ah.adminHierarchyContactsVM = new();
                    ah.adminHierarchyContactsVM.AddRange(admincontact);
                }
                listadminHierarchyViewModelObj = GetAllAdminHierarchyRecursive(0, objdata);
            }
            return listadminHierarchyViewModelObj;

        }

        public IList<AdminHierarchyViewModel> GetAdminHierarchicalData(string type)
        {
            var adminHierarchyViewModels = (from ah in _dbContext.Adminhierarchies
                                            join hc in _dbContext.Hierarchynomenclatures on ah.Hierarchynomenclatureid equals hc.Hierarchynomenclatureid
                                            where ah.IsActive == true && ah.IsDeleted == false && hc.Hierarchynomenclaturetype == type
                                            select new AdminHierarchyViewModel()
                                            {
                                                Adminhierarchyid = ah.Adminhierarchyid,
                                                Adminhierarchyshortdesc = ah.Adminhierarchyshortdesc,
                                                Adminhierarchylongdesc = ah.Adminhierarchylongdesc,
                                                Adminhierarchyaltid = ah.Adminhierarchyaltid,
                                                Adminhierarchysyscode = ah.Adminhierarchysyscode,
                                                Adminhierarchyparentid = ah.Adminhierarchyparentid,
                                                Adminhierarchyorderno = ah.Adminhierarchyorderno,
                                                Hierarchynomenclatureid = ah.Hierarchynomenclatureid,
                                                Adminhierarchyaddress = ah.Adminhierarchyaddress,
                                                Adminhierarchyphoneno = ah.Adminhierarchyphoneno,
                                                AdminhierarchyEmail = ah.AdminhierarchyEmail,
                                                Hierarchynomenclaturelookupid = hc.Hierarchynomenclaturelookupid,
                                                Serviceid = ah.Serviceid
                                            }).ToList();


            return adminHierarchyViewModels;
        }

        public async Task<int> GetIdByCodeAsync(string code)
        {
            code = code.Trim().ToLower();
            return await _dbContext.Adminhierarchies
                .Where(ah =>
                    ah.IsActive &&
                    !ah.IsDeleted &&
                    ah.Adminhierarchysyscode != null &&
                    ah.Adminhierarchysyscode.ToLower() == code)
                .Select(ah => ah.Adminhierarchyid)
                .FirstOrDefaultAsync();
        }

        public async Task<IList<AdminHierarchyViewModel>> GetAdminHierarchicalDataAll()
        {
            var adminHierarchyViewModels = await (from ah in _dbContext.Adminhierarchies
                                                  join hc in _dbContext.Hierarchynomenclatures on ah.Hierarchynomenclatureid equals hc.Hierarchynomenclatureid
                                                  where ah.IsActive == true && ah.IsDeleted == false
                                                  select new AdminHierarchyViewModel()
                                                  {
                                                      Adminhierarchyid = ah.Adminhierarchyid,
                                                      Adminhierarchyshortdesc = ah.Adminhierarchyshortdesc,
                                                      Adminhierarchylongdesc = ah.Adminhierarchylongdesc,
                                                      Adminhierarchyaltid = ah.Adminhierarchyaltid,
                                                      Adminhierarchysyscode = ah.Adminhierarchysyscode,
                                                      Adminhierarchyparentid = ah.Adminhierarchyparentid,
                                                      Adminhierarchyorderno = ah.Adminhierarchyorderno,
                                                      Hierarchynomenclatureid = ah.Hierarchynomenclatureid,
                                                      Adminhierarchyaddress = ah.Adminhierarchyaddress,
                                                      Adminhierarchyphoneno = ah.Adminhierarchyphoneno,
                                                      AdminhierarchyEmail = ah.AdminhierarchyEmail,
                                                      Hierarchynomenclaturelookupid = hc.Hierarchynomenclaturelookupid,
                                                      Serviceid = ah.Serviceid,
                                                      IsActive = ah.IsActive,
                                                      IsDeleted = ah.IsDeleted
                                                  }).ToListAsync();


            return adminHierarchyViewModels;
        }

        public IList<AdminHierarchyViewModel> GetAllAdminHierarchyForConsumer(int admhieid)
        {
            List<AdminHierarchyViewModel> listadminHierarchyViewModelObj = new();
            var objdata = (from h in _dbContext.Adminhierarchies //.Include(p => p.AdminhierarchyContacts)
                           join p in _dbContext.Hierarchynomenclatures on h.Hierarchynomenclatureid equals p.Hierarchynomenclatureid
                           join s in _dbContext.Hierarchynomenclatures on h.Hierarchynomenclatureid equals s.Hierarchynomenclatureparentid into lftgrp
                           from q1 in lftgrp.DefaultIfEmpty()
                           where h.IsActive == true && h.IsDeleted == false && h.Adminhierarchyid == admhieid
                           select new AdminHierarchyViewModel()
                           {
                               Adminhierarchyid = h.Adminhierarchyid,
                               Adminhierarchyshortdesc = h.Adminhierarchyshortdesc,
                               Adminhierarchylongdesc = h.Adminhierarchylongdesc,
                               Adminhierarchyaltid = h.Adminhierarchyaltid,
                               Adminhierarchysyscode = h.Adminhierarchysyscode,
                               Adminhierarchyparentid = h.Adminhierarchyparentid ?? 0,
                               Adminhierarchyorderno = h.Adminhierarchyorderno,
                               Hierarchynomenclaturelookupid = p.Hierarchynomenclaturelookupid,
                               Hierarchynomenclatureid = h.Hierarchynomenclatureid,
                               Hierarchynomenclaturesyscode = p.Hierarchynomenclaturesyscode,
                               Hierarchynomenclatureshortdesc = p.Hierarchynomenclatureshortdesc,
                               Hierarchynomenclaturelongdesc = p.Hierarchynomenclaturelongdesc,
                               Adminhierarchyaddress = h.Adminhierarchyaddress,
                               Adminhierarchyphoneno = h.Adminhierarchyphoneno,
                               AdminhierarchyEmail = h.AdminhierarchyEmail,
                               childhierarchynomenclatureid = q1.Hierarchynomenclatureid,
                               childadminhierarchylongdesc = q1.Hierarchynomenclaturelongdesc,
                           }

                           ).FirstOrDefault();
            if (objdata != null)
            {
                AdminHierarchyViewModel obj = new AdminHierarchyViewModel();
                obj.Adminhierarchyid = objdata.Adminhierarchyid;
                obj.Adminhierarchysyscode = objdata.Adminhierarchysyscode;
                obj.Adminhierarchyshortdesc = objdata.Adminhierarchyshortdesc;
                obj.Adminhierarchyparentid = objdata.Adminhierarchyparentid;
                obj.adminHierarchyChilds = new List<AdminHierarchyViewModel>();
                obj.adminHierarchyChilds = GetAllAdminHierarchyForConsumer(objdata.Adminhierarchyparentid ?? 0).ToList();
                listadminHierarchyViewModelObj.Add(obj);
            }

            return listadminHierarchyViewModelObj;
        }

        public async Task<int> CheckAdminHierarchyId(int adminHierarchyId)
        {
            return await _dbContext.BillingGroupMappings.Where(s => s.IsActive == true && s.IsDeleted == false && s.Adminhierarchyid == adminHierarchyId).CountAsync();
        }

        public async Task<int> CheckAdminHierarchyCodeExistance(int HierarchyId, string HierarchySysCode)
        {
            if (HierarchyId > 0)
            {
                return await _dbContext.Adminhierarchies.Where(s => s.Adminhierarchysyscode == HierarchySysCode && s.Adminhierarchyid != HierarchyId && s.IsActive == true && s.IsDeleted == false).CountAsync();
            }
            else
            {
                return await _dbContext.Adminhierarchies.Where(s => s.Adminhierarchysyscode == HierarchySysCode && s.IsActive == true && s.IsDeleted == false).CountAsync();
            }
        }

        public async Task<AdminhierarchyContact> GetAdminhierarchyContactById(int adminhierarchyContactId)
        {
            return await _dbContext.AdminhierarchyContacts
                .Where(s => s.IsActive == true && s.IsDeleted == false && s.AdminhierarchyContactId == adminhierarchyContactId)
                .FirstOrDefaultAsync();
        }

        public async Task<List<AdminHierarchyViewModel>> GetAdminHierarchiesAsync(int lookupType, int? parentId)
        {
            var adminHierarchies = await (from ah in _dbContext.Adminhierarchies
                                          join hn in _dbContext.Hierarchynomenclatures on ah.Hierarchynomenclatureid equals hn.Hierarchynomenclatureid
                                          where ah.IsActive == true && ah.IsDeleted == false
                                          && hn.Hierarchynomenclaturelookupid == lookupType
                                          && (parentId == null || ah.Adminhierarchyparentid == parentId)
                                          select new AdminHierarchyViewModel()
                                          {
                                              Adminhierarchyid = ah.Adminhierarchyid,
                                              Adminhierarchyshortdesc = ah.Adminhierarchyshortdesc,
                                              Adminhierarchylongdesc = ah.Adminhierarchylongdesc,
                                              Adminhierarchyaltid = ah.Adminhierarchyaltid,
                                              Adminhierarchysyscode = ah.Adminhierarchysyscode,
                                              Adminhierarchyparentid = ah.Adminhierarchyparentid,
                                              Adminhierarchyorderno = ah.Adminhierarchyorderno,
                                              Hierarchynomenclatureid = ah.Hierarchynomenclatureid,
                                              Adminhierarchyaddress = ah.Adminhierarchyaddress,
                                              Adminhierarchyphoneno = ah.Adminhierarchyphoneno,
                                              AdminhierarchyEmail = ah.AdminhierarchyEmail,
                                              Hierarchynomenclaturelookupid = hn.Hierarchynomenclaturelookupid,
                                              Serviceid = ah.Serviceid
                                          }).ToListAsync();
            return adminHierarchies;
        }

        /// <summary>
        /// Get method for getting current user all admin hierarchy
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<IList<AdminHierarchyUserViewModel>> GetCurrentUserAllAdminHierarchy(int userId)
        {
            var _userAdminHierarchyIds = await (from uah in _dbContext.UserWiseAdminHierarchies
                                                where uah.UserId == userId
                                                select uah.AdminHierarchyId).ToListAsync();

            var adminHierarchies = await (from h in _dbContext.Adminhierarchies
                                          join p in _dbContext.Hierarchynomenclatures on h.Hierarchynomenclatureid equals p.Hierarchynomenclatureid
                                          where h.IsActive == true && h.IsDeleted == false
                                          select new AdminHierarchyUserViewModel()
                                          {
                                              Adminhierarchyid = h.Adminhierarchyid,
                                              Adminhierarchysyscode = h.Adminhierarchysyscode,
                                              Adminhierarchyshortdesc = h.Adminhierarchyshortdesc,
                                              Adminhierarchyparentid = h.Adminhierarchyparentid > 0 ? h.Adminhierarchyparentid : 0,
                                              Adminhierarchyorderno = h.Adminhierarchyorderno,
                                              Hierarchynomenclatureid = h.Hierarchynomenclatureid,
                                              HierarchynomenclaturLookupid = p.Hierarchynomenclaturelookupid!,
                                              Hierarchynomenclaturesyscode = p.Hierarchynomenclaturesyscode!,
                                              Hierarchynomenclatureshortdesc = p.Hierarchynomenclatureshortdesc!
                                          }).ToListAsync();

            int _topParenNodeId = 0;
            var _topNodeOvject = adminHierarchies.Where(h => h.Adminhierarchyparentid == 0).FirstOrDefault();
            if (_topNodeOvject != null)
            {
                _topParenNodeId = _topNodeOvject.Adminhierarchyid;
            }

            if (_userAdminHierarchyIds != null && _userAdminHierarchyIds.Count > 0)
            {
                var useradminHierarchies = await (from h in _dbContext.Adminhierarchies
                                                  join p in _dbContext.Hierarchynomenclatures on h.Hierarchynomenclatureid equals p.Hierarchynomenclatureid
                                                  where h.IsActive == true && h.IsDeleted == false
                                                    && _userAdminHierarchyIds.Contains(h.Adminhierarchyid)
                                                  select new AdminHierarchyUserViewModel()
                                                  {
                                                      Adminhierarchyid = h.Adminhierarchyid,
                                                      Adminhierarchysyscode = h.Adminhierarchysyscode,
                                                      Adminhierarchyshortdesc = h.Adminhierarchyshortdesc,
                                                      Adminhierarchyparentid = h.Adminhierarchyparentid > 0 ? h.Adminhierarchyparentid : 0,
                                                      Adminhierarchyorderno = h.Adminhierarchyorderno,
                                                      Hierarchynomenclatureid = h.Hierarchynomenclatureid,
                                                      HierarchynomenclaturLookupid = p.Hierarchynomenclaturelookupid,
                                                      Hierarchynomenclaturesyscode = p.Hierarchynomenclaturesyscode,
                                                      Hierarchynomenclatureshortdesc = p.Hierarchynomenclatureshortdesc
                                                  }).ToListAsync();

                if (useradminHierarchies == null || !useradminHierarchies.Any())
                {
                    return new List<AdminHierarchyUserViewModel>();
                }
                else
                {
                    foreach (var item in useradminHierarchies)
                    {
                        item.AdminHierarchyChilds = FetchNestedHierarchyData(item.Adminhierarchyid, adminHierarchies);
                    }
                }

                return useradminHierarchies;
            }
            else
            {
                return FetchNestedHierarchyData(_topParenNodeId, adminHierarchies);
            }
        }

        /// <summary>
        /// Method to get lowest-level Adminhierarchy nodes with their parent chain
        /// </summary>
        /// <param name="parentAdminHierarchyIds"></param>
        /// <returns></returns>
        public async Task<IList<int>> GetLowestNodeIdsForParentsAsync(IList<int> parentAdminHierarchyIds)
        {
            if (parentAdminHierarchyIds == null || parentAdminHierarchyIds.Count == 0)
                return new List<int>();

            // Load active, not-deleted rows once for in-memory traversal
            var all = await _dbContext.Adminhierarchies
                .Where(a => a.IsActive == true && a.IsDeleted == false)
                .Select(a => new
                {
                    a.Adminhierarchyid,
                    a.Adminhierarchyparentid
                })
                .ToListAsync();

            if (all == null || all.Count == 0)
                return new List<int>();

            // Build a lookup of parentId -> children
            var childrenLookup = all.ToLookup(a => a.Adminhierarchyparentid);

            var resultSet = new HashSet<int>();
            var existingIds = new HashSet<int>(all.Select(a => a.Adminhierarchyid));

            foreach (var startId in parentAdminHierarchyIds)
            {
                // Skip start ids that are not present in the active set
                if (!existingIds.Contains(startId))
                    continue;

                var stack = new Stack<int>();
                stack.Push(startId);

                while (stack.Count > 0)
                {
                    var current = stack.Pop();
                    if (!resultSet.Add(current))
                        continue; // already visited

                    // push children (if any)
                    foreach (var child in childrenLookup[(int?)current])
                    {
                        if (!resultSet.Contains(child.Adminhierarchyid))
                            stack.Push(child.Adminhierarchyid);
                    }
                }
            }

            return resultSet.ToList();
        }

        /// <summary>
        /// method for getting admin hierarchies by nomenclature id
        /// </summary>
        /// <param name="nomenclatureId"></param>
        /// <returns></returns>
        public async Task<IList<AdminHierarchyViewModel>> GetAdminHierarchiesByNomenclatureId(int nomenclatureId)
        {
            return await (from ah in _dbContext.Adminhierarchies
                          where ah.IsActive == true && ah.IsDeleted == false && ah.Hierarchynomenclatureid == nomenclatureId
                          select new AdminHierarchyViewModel()
                          {
                              Adminhierarchyid = ah.Adminhierarchyid,
                              Adminhierarchyshortdesc = ah.Adminhierarchyshortdesc,
                              Adminhierarchylongdesc = ah.Adminhierarchylongdesc,
                              Adminhierarchyaltid = ah.Adminhierarchyaltid,
                              Adminhierarchysyscode = ah.Adminhierarchysyscode,
                              Adminhierarchyparentid = ah.Adminhierarchyparentid,
                              Adminhierarchyorderno = ah.Adminhierarchyorderno,
                              Hierarchynomenclatureid = ah.Hierarchynomenclatureid,
                              Adminhierarchyaddress = ah.Adminhierarchyaddress,
                              Adminhierarchyphoneno = ah.Adminhierarchyphoneno,
                              AdminhierarchyEmail = ah.AdminhierarchyEmail,
                              Serviceid = ah.Serviceid
                          }).ToListAsync();
        }

        /// <summary>
        /// method for getting current user lowest level admin hierarchy
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="totalLevelNo"></param>
        /// <returns></returns>
        public async Task<IList<AdminHierarchyUserViewModel>> GetCurrentUserLowestLevelAdminHierarchy(int userId, int totalLevelNo)
        {
            // get user assigned nodes
            var userAssignedIds = await (from uah in _dbContext.UserWiseAdminHierarchies
                                         where uah.UserId == userId
                                         select uah.AdminHierarchyId).ToListAsync();

            // load all active hierarchies with nomenclature lookup into memory
            var allHierarchies = await (from h in _dbContext.Adminhierarchies
                                        join p in _dbContext.Hierarchynomenclatures on h.Hierarchynomenclatureid equals p.Hierarchynomenclatureid
                                        where h.IsActive == true && h.IsDeleted == false && p.IsActive == true
                                        select new AdminHierarchyUserViewModel()
                                        {
                                            Adminhierarchyid = h.Adminhierarchyid,
                                            Adminhierarchysyscode = h.Adminhierarchysyscode,
                                            Adminhierarchyshortdesc = h.Adminhierarchyshortdesc,
                                            Adminhierarchyparentid = h.Adminhierarchyparentid > 0 ? h.Adminhierarchyparentid : 0,
                                            Adminhierarchyorderno = h.Adminhierarchyorderno,
                                            Hierarchynomenclatureid = h.Hierarchynomenclatureid,
                                            HierarchynomenclaturLookupid = p.Hierarchynomenclaturelookupid,
                                            Hierarchynomenclaturesyscode = p.Hierarchynomenclaturesyscode,
                                            Hierarchynomenclatureshortdesc = p.Hierarchynomenclatureshortdesc
                                        }).ToListAsync();

            if (allHierarchies == null || !allHierarchies.Any())
                return new List<AdminHierarchyUserViewModel>();

            var lowest3Lookups = await _dbContext.Hierarchynomenclatures.Where(s => s.IsActive == true).Select(s => s.Hierarchynomenclatureid).OrderByDescending(v => v).Take(totalLevelNo).ToListAsync();

            var topLookupId = lowest3Lookups.Any() ? lowest3Lookups.Min() : (int?)null;

            int _topParenNodeId = lowest3Lookups.LastOrDefault();// 0;
            var _topNodeOvject = allHierarchies.Where(h => h.Hierarchynomenclatureid == topLookupId).FirstOrDefault();
            if (_topNodeOvject != null)
            {
                _topParenNodeId = _topNodeOvject.Adminhierarchyparentid > 0 ? (int)_topNodeOvject.Adminhierarchyparentid : _topNodeOvject.Adminhierarchyid;
            }
            return FetchNestedHierarchyData(_topParenNodeId, allHierarchies);

        }

        /// <summary>
        /// Admin hierarchy data is fetched in bottom → top approach based on Billing Group 
        /// </summary>
        public async Task<List<ConsumerAdminHierarchyViewModel>> GetAdminHierarchyByProcessGroupIdAsync(int processGroupId)
        {
            var flatList = new List<ConsumerAdminHierarchyViewModel>();
            var adminHierarchyId = await _dbContext.BillingGroupMappings
                                                   .AsNoTracking()
                                                   .Where(bg => bg.Billinggroupid == processGroupId)
                                                   .Select(bg => bg.Adminhierarchyid)
                                                   .FirstOrDefaultAsync();

            while (adminHierarchyId != 0)
            {
                var node = await (
                    from ah in _dbContext.Adminhierarchies.AsNoTracking()
                    join hn in _dbContext.Hierarchynomenclatures.AsNoTracking()
                        on ah.Hierarchynomenclatureid equals hn.Hierarchynomenclatureid
                    where ah.Adminhierarchyid == adminHierarchyId
                    select new ConsumerAdminHierarchyViewModel
                    {
                        AdminHierarchyId = ah.Adminhierarchyid,
                        AdminHierarchySyscode = ah.Adminhierarchysyscode!,
                        AdminHierarchyShortDesc = ah.Adminhierarchyshortdesc!,
                        AdminHierarchyParentId = ah.Adminhierarchyparentid,
                        AdminHierarchyOrderNo = ah.Adminhierarchyorderno,

                        HierarchyNomenclatureId = hn.Hierarchynomenclatureid,
                        HierarchyNomenclaturLookupId = hn.Hierarchynomenclaturelookupid,
                        HierarchyNomenclatureSyscode = hn.Hierarchynomenclaturesyscode!,
                        HierarchyNomenclatureShortDesc = hn.Hierarchynomenclatureshortdesc!
                    }).FirstOrDefaultAsync();

                if (node == null)
                    break;

                // exclude HO (root)
                if (node.AdminHierarchyParentId == null || node.AdminHierarchyParentId == 0)
                    break;

                flatList.Add(node);

                adminHierarchyId = node.AdminHierarchyParentId.Value;
            }

            // Build nested hierarchy
            return BuildHierarchyTree(flatList);
        }

        /// <summary>
        /// Mthod for getting all parent admin hierarchy list by id 
        /// </summary>
        /// <param name="adminHierarchyId"></param>
        /// <returns></returns>
        public async Task<List<AdminHierarchyUserViewModel>> GetAllParentAdminHierarchyListById(int adminHierarchyId)
        {
            var finalList = new List<AdminHierarchyUserViewModel>();
            var allHierarchies = await (from h in _dbContext.Adminhierarchies
                                        join p in _dbContext.Hierarchynomenclatures on h.Hierarchynomenclatureid equals p.Hierarchynomenclatureid
                                        where h.IsActive == true && h.IsDeleted == false && p.IsActive == true
                                        select new AdminHierarchyUserViewModel()
                                        {
                                            Adminhierarchyid = h.Adminhierarchyid,
                                            Adminhierarchysyscode = h.Adminhierarchysyscode,
                                            Adminhierarchyshortdesc = h.Adminhierarchyshortdesc,
                                            Adminhierarchyparentid = h.Adminhierarchyparentid > 0 ? h.Adminhierarchyparentid : 0,
                                            Adminhierarchyorderno = h.Adminhierarchyorderno,
                                            Hierarchynomenclatureid = h.Hierarchynomenclatureid,
                                            HierarchynomenclaturLookupid = p.Hierarchynomenclaturelookupid,
                                            Hierarchynomenclaturesyscode = p.Hierarchynomenclaturesyscode,
                                            Hierarchynomenclatureshortdesc = p.Hierarchynomenclatureshortdesc
                                        }).ToListAsync();

            if (allHierarchies == null || !allHierarchies.Any())
                return new List<AdminHierarchyUserViewModel>();

            var objData = allHierarchies.Where(h => h.Adminhierarchyid == adminHierarchyId).FirstOrDefault();
            if (objData == null)
                return new List<AdminHierarchyUserViewModel>();
            else
            {
                finalList.Add(objData);
                if (objData != null  && objData.Adminhierarchyparentid != null && objData.Adminhierarchyparentid > 0)
                {
                    finalList.AddRange(FetchAllParentAdminHierarchyList(objData.Adminhierarchyparentid.Value, allHierarchies));
                }
            }
            return finalList;
        }

        

        #region Private Method
        /// <summary>
        /// Admin hierarchy data is fetched in bottom → top approach, this method will build the nested hierarchy tree by reversing the list and assigning child nodes to their respective parents.
        /// </summary>
        /// <param name="flatList"></param>
        /// <returns></returns>
        private List<ConsumerAdminHierarchyViewModel> BuildHierarchyTree(List<ConsumerAdminHierarchyViewModel> flatList)
        {
            // bottom → top → reverse to top → bottom
            flatList.Reverse();

            ConsumerAdminHierarchyViewModel root = null;

            for (int i = 0; i < flatList.Count; i++)
            {
                if (i == 0)
                {
                    root = flatList[i];
                }
                else
                {
                    flatList[i - 1].AdminHierarchyChilds.Add(flatList[i]);
                }
            }

            return root != null
                ? new List<ConsumerAdminHierarchyViewModel> { root }
                : new List<ConsumerAdminHierarchyViewModel>();
        }

        /// <summary>
        /// Method for getting all admin hierarchy recursive
        /// </summary>
        /// <param name="ParentId"></param>
        /// <param name="lstObj"></param>
        /// <returns></returns>
        private List<AdminHierarchyViewModel> GetAllAdminHierarchyRecursive(int ParentId, List<AdminHierarchyViewModel> lstObj)
        {
            var objdata = lstObj.Where(a => a.Adminhierarchyparentid == ParentId);

            List<AdminHierarchyViewModel> listadminHierarchyViewModel = new();
            if (objdata != null)
            {
                foreach (var ah in objdata)
                {
                    AdminHierarchyViewModel adminHierarchyViewModel = new AdminHierarchyViewModel();

                    adminHierarchyViewModel.Adminhierarchyid = ah.Adminhierarchyid;
                    adminHierarchyViewModel.Adminhierarchyshortdesc = ah.Adminhierarchyshortdesc;
                    adminHierarchyViewModel.Adminhierarchylongdesc = ah.Adminhierarchylongdesc;
                    adminHierarchyViewModel.Adminhierarchyaltid = ah.Adminhierarchyaltid;
                    adminHierarchyViewModel.Adminhierarchysyscode = ah.Adminhierarchysyscode;
                    adminHierarchyViewModel.Adminhierarchyparentid = ah.Adminhierarchyparentid;
                    adminHierarchyViewModel.Adminhierarchyorderno = ah.Adminhierarchyorderno;
                    adminHierarchyViewModel.Hierarchynomenclatureid = ah.Hierarchynomenclatureid;
                    adminHierarchyViewModel.Adminhierarchyaddress = ah.Adminhierarchyaddress;
                    adminHierarchyViewModel.Adminhierarchyphoneno = ah.Adminhierarchyphoneno;
                    adminHierarchyViewModel.AdminhierarchyEmail = ah.AdminhierarchyEmail;
                    adminHierarchyViewModel.childhierarchynomenclatureid = ah.childhierarchynomenclatureid;
                    adminHierarchyViewModel.childadminhierarchylongdesc = ah.childadminhierarchylongdesc;
                    adminHierarchyViewModel.CreatedOn = ah.CreatedOn;
                    adminHierarchyViewModel.Createdby = ah.Createdby;
                    adminHierarchyViewModel.UpdatedOn = ah.UpdatedOn;
                    adminHierarchyViewModel.Updatedby = ah.Updatedby;
                    adminHierarchyViewModel.IsDeleted = ah.IsDeleted;
                    adminHierarchyViewModel.Serviceid = ah.Serviceid;
                    adminHierarchyViewModel.Hierarchynomenclaturelookupid = ah.Hierarchynomenclaturelookupid;
                    adminHierarchyViewModel.Hierarchynomenclaturesyscode = ah.Hierarchynomenclaturesyscode;
                    adminHierarchyViewModel.Hierarchynomenclatureshortdesc = ah.Hierarchynomenclatureshortdesc;
                    adminHierarchyViewModel.Hierarchynomenclaturelongdesc = ah.Hierarchynomenclaturelongdesc;
                    adminHierarchyViewModel.adminHierarchyChilds = GetAllAdminHierarchyRecursive(ah.Adminhierarchyid, lstObj);
                    adminHierarchyViewModel.adminHierarchyContactsVM = new();
                    adminHierarchyViewModel.adminHierarchyContactsVM.AddRange(ah.adminHierarchyContactsVM);

                    listadminHierarchyViewModel.Add(adminHierarchyViewModel);
                }
            }

            return listadminHierarchyViewModel;
        }

        /// <summary>
        /// Method for fetching nested hierarchy data
        /// </summary>
        /// <param name="parentId"></param>
        /// <param name="allHierarchies"></param>
        /// <returns></returns>
        private List<AdminHierarchyUserViewModel> FetchNestedHierarchyData(int parentId, List<AdminHierarchyUserViewModel> allHierarchies)
        {
            var objData = allHierarchies.Where(h => h.Adminhierarchyparentid == parentId).ToList();

            List<AdminHierarchyUserViewModel> result = new();
            if (objData != null)
            {
                foreach (var item in objData)
                {
                    AdminHierarchyUserViewModel adminHierarchyUser = new();
                    adminHierarchyUser.Adminhierarchyid = item.Adminhierarchyid;
                    adminHierarchyUser.Adminhierarchysyscode = item.Adminhierarchysyscode;
                    adminHierarchyUser.Adminhierarchyshortdesc = item.Adminhierarchyshortdesc;
                    adminHierarchyUser.Adminhierarchyparentid = item.Adminhierarchyparentid;
                    adminHierarchyUser.Adminhierarchyorderno = item.Adminhierarchyorderno;
                    adminHierarchyUser.Hierarchynomenclatureid = item.Hierarchynomenclatureid;
                    adminHierarchyUser.HierarchynomenclaturLookupid = item.HierarchynomenclaturLookupid;
                    adminHierarchyUser.Hierarchynomenclaturesyscode = item.Hierarchynomenclaturesyscode;
                    adminHierarchyUser.Hierarchynomenclatureshortdesc = item.Hierarchynomenclatureshortdesc;
                    adminHierarchyUser.AdminHierarchyChilds = FetchNestedHierarchyData(item.Adminhierarchyid, allHierarchies);
                    result.Add(adminHierarchyUser);
                }
            }
            return result;
        }

        /// <summary>
        /// Method for Fetch All Parent Admin Hierarchy List based on admin hierarchy id
        /// </summary>
        /// <param name="parentId"></param>
        /// <param name="allHierarchies"></param>
        /// <returns></returns>
        private List<AdminHierarchyUserViewModel> FetchAllParentAdminHierarchyList(int parentId, List<AdminHierarchyUserViewModel> allHierarchies)
        {
            var result = new List<AdminHierarchyUserViewModel>();
            var _data = allHierarchies.Where(h => h.Adminhierarchyid == parentId).FirstOrDefault();

            if (_data != null)
            {
                result.Add(_data);

                if (_data.Adminhierarchyparentid != null && _data.Adminhierarchyparentid > 0)
                {
                    result.AddRange(FetchAllParentAdminHierarchyList(_data.Adminhierarchyparentid.Value, allHierarchies));
                }
            }

            return result;
        }
        #endregion

    }
}