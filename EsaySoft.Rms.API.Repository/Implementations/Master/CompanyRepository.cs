using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class CompanyRepository : Repository<Company>, ICompanyRepository
    {

        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;

        public CompanyRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericUtility = genericUtility;
        }

        /// <summary>
        /// Method for get Company by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Company> GetCompany(int id)
        {
            var data = await _dbContext.Companies.Include(y => y.Currency).Where(s => s.CompanyId == id).FirstOrDefaultAsync();
            return data;
        }

        /// <summary>
        /// Method for Get Company by Id with CompanyBank details
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<CompanyViewModel> GetCompanyById(int id)
        {
            var data = await (from c in _dbContext.Companies
                              join cur in _dbContext.Currencies on c.CurrencyId equals cur.CurrencyId
                              join cb in _dbContext.CompanyBanks on c.CompanyId equals cb.CompanyId into cbJoin
                              from cb in cbJoin.DefaultIfEmpty()
                              join cr in _dbContext.Currencies on c.CurrencyId equals cr.CurrencyId into crJoin
                              from cr in crJoin.DefaultIfEmpty()
                              join lk in _dbContext.Lookups on cb.AccountType equals lk.Id into lkJoin
                              from lk in lkJoin.DefaultIfEmpty()
                              join lkw in _dbContext.Lookups on c.WeeklyOffDay equals lkw.Id into lkwJoin
                              from lkw in lkwJoin.DefaultIfEmpty()
                              join lkow in _dbContext.Lookups on c.WeeklyOtherOffDay equals lkow.Id into lkowJoin
                              from lkow in lkowJoin.DefaultIfEmpty()
                              join srv in _dbContext.Services on c.CompanyId equals srv.Companyid into srvJoin
                              from srv in srvJoin.DefaultIfEmpty()
                              join ut in _dbContext.Utilities on srv.Utilityid equals ut.Utilityid into utJoin
                              from ut in utJoin.DefaultIfEmpty()
                              where c.CompanyId == id
                              select new CompanyViewModel
                              {
                                  CompanyId = c.CompanyId,
                                  CompanyName = c.CompanyName,
                                  CompanySysCode = c.CompanySysCode,
                                  CompanyAddress1 = c.CompanyAddress1,
                                  CompanyAddress2 = c.CompanyAddress2,
                                  CompanyCity = c.CompanyCity,
                                  CompanyDistrict = c.CompanyDistrict,
                                  CompanyState = c.CompanyState,
                                  CompanyCountry = c.CompanyCountry,
                                  CompanyPincode = c.CompanyPincode,
                                  CompanyEmail = c.CompanyEmail,
                                  CompanyPhoneNo = c.CompanyPhoneNo,
                                  CompanyTollNo = c.CompanyTollNo,
                                  CompanyWebsite = c.CompanyWebsite,
                                  CompanyLinkedin = c.CompanyLinkedin,
                                  CompanyTwitter = c.CompanyTwitter,
                                  CompanyHSN = c.CompanyHSN,
                                  CompanyGSTN = c.CompanyGSTN,
                                  CompanyPAN = c.CompanyPAN,
                                  CompanyVAT = c.CompanyVAT,
                                  CompanyContactPerson = c.CompanyContactPerson,
                                  CompanyLogo = c.CompanyLogo,
                                  LanguageCode = c.LanguageCode,
                                  IsAvgBill = c.IsAvgBill,
                                  MinPaymentAmount = c.MinPaymentAmount,
                                  CurrencyId = c.CurrencyId,
                                  CurrencyName = cr.CurrencyDescription,
                                  DateFormat = c.DateFormat,
                                  CompanyBankId = cb != null ? cb.Id : null,
                                  BankName = cb != null ? cb.BankName : null,
                                  AccountType = cb != null ? cb.AccountType : 0,
                                  AccountTypeName = lk != null ? lk.Longdescription : null,
                                  AccountNo = cb != null ? cb.AccountNo : null,
                                  IFSCCode = cb != null ? cb.IFSCCode : null,
                                  BranchAddress = cb != null ? cb.BranchAddress : null,
                                  WeeklyOffDay = c.WeeklyOffDay,
                                  WeeklyOffDayName = lkw != null ? lkw.Longdescription : null,
                                  WeeklyOtherOffDay = c.WeeklyOtherOffDay,
                                  WeeklyOtherOffDayName = lkow != null ? lkow.Longdescription : null,
                                  ServiceId = srv != null ? srv.Serviceid : null,
                                  UtilityId = ut != null ? ut.Utilityid : null,
                                  UtilityName = ut != null ? ut.Utilitylongdesc : null
                              }
                             ).FirstOrDefaultAsync();
            return data;
        }

        /// <summary>
        /// Method for Get Company by Id with CompanyBank details
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Company> GetById(int id)
        {
            return await _dbContext.Companies.Include(s => s.CompanyBanks).Where(c => c.CompanyId == id).FirstOrDefaultAsync();
        }
    }
}
