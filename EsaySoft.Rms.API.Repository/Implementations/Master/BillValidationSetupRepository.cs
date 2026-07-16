using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class BillValidationSetupRepository : Repository<BillValidationSetup>, IBillValidationSetupRepository
    {
        private readonly EsaysoftRmsContext _dbContext;

        public BillValidationSetupRepository(EsaysoftRmsContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public IList<BillValidationSetupTariffCategory> GetAllBillValidation(BaseSearchShortParams paramsObj)
        {
            int totalnoRowCnt = 0;
            int iPageNo = 0;
            int iPagesize = 0;

            iPageNo = paramsObj.PageNo;
            iPagesize = paramsObj.PageSize;

            var billvalTariff = (from s in _dbContext.BillValidationSetups
                                 join t in _dbContext.Tariffcategories on s.TariffCategoryId equals t.TariffCategoryId
                                 where !s.IsDeleted
                                 select new BillValidationSetupTariffCategory()
                                 {
                                     TariffCategoryId = t.TariffCategoryId,
                                     TariffName = t.TariffCategoryShortDesc
                                 }).Distinct().ToList();


            var billvalViewModels = (from s in _dbContext.BillValidationSetups
                                     join d in _dbContext.BillValidationTypes on s.BillValidationTypeId equals d.Id
                                     where !s.IsDeleted
                                     orderby s.Id
                                     select new BillValidationSetupViewModel()
                                     {
                                         Id = s.Id,
                                         BillValidationTypeId = s.BillValidationTypeId,
                                         TariffCategoryId = s.TariffCategoryId,
                                         ValidFrom = s.ValidFrom,
                                         ValidTo = s.ValidTo,
                                         Description = s.Description,
                                         BillValidationTypeShortCode = d.ShortCode,
                                         BillValidationTypeShortDescription = d.ShortDescription,
                                         BillValidationTypeLongDescription = d.LongDescription,

                                     }).ToList();
            var billvalDetailViewModels = (from s in _dbContext.BillValidationSetupDetails
                                           join btd in _dbContext.BillValidationTypeDetails on s.BillValidationTypeDetailId equals btd.Id
                                           where !s.IsDeleted
                                           orderby s.Id
                                           select new BillValidationSetupDetailViewModel()
                                           {
                                               Id = s.Id,
                                               Value = s.Value,
                                               BillValidationSetupId = s.BillValidationSetupId,
                                               BillValidationTypeDetailId = s.BillValidationTypeDetailId,
                                               TypeDetailShortCode = btd.ShortCode,
                                               TypeDetailCaptionDescription = btd.CaptionDescription,

                                           }).ToList();

            if (billvalTariff != null && billvalTariff.Count > 0)
            {
                foreach (var item in billvalTariff)
                {
                    item.BillValidationSetup = new List<BillValidationSetupViewModel>();
                    if (billvalViewModels != null && billvalViewModels.Count > 0)
                        item.BillValidationSetup.AddRange(billvalViewModels.Where(o => o.TariffCategoryId.Equals(item.TariffCategoryId)));

                    if (item.BillValidationSetup.Count > 0)
                    {
                        foreach (var model in item.BillValidationSetup)
                        {
                            model.BillValidationSetupDetails = new List<BillValidationSetupDetailViewModel>();
                            if (billvalDetailViewModels != null && billvalDetailViewModels.Count > 0)

                                model.BillValidationSetupDetails.AddRange(billvalDetailViewModels.Where(o => o.BillValidationSetupId == model.Id));

                        }
                    }
                }
            }
            return billvalTariff;
        }

        public BillValidationSetupTariffCategory GetBillValidationById(int Id)
        {
            var billvalTariff = (from s in _dbContext.BillValidationSetups
                                 join t in _dbContext.Tariffcategories on s.TariffCategoryId equals t.TariffCategoryId
                                 where !s.IsDeleted && s.Id == Id
                                 select new BillValidationSetupTariffCategory()
                                 {
                                     TariffCategoryId = t.TariffCategoryId,
                                     TariffName = t.TariffCategoryShortDesc
                                 }).Distinct().FirstOrDefault();


            var billvalViewModels = (from s in _dbContext.BillValidationSetups
                                     join d in _dbContext.BillValidationTypes on s.BillValidationTypeId equals d.Id
                                     where !s.IsDeleted && s.Id == Id
                                     orderby s.Id
                                     select new BillValidationSetupViewModel()
                                     {
                                         Id = s.Id,
                                         BillValidationTypeId = s.BillValidationTypeId,
                                         TariffCategoryId = s.TariffCategoryId,
                                         ValidFrom = s.ValidFrom,
                                         ValidTo = s.ValidTo,
                                         Description = s.Description,
                                         BillValidationTypeShortCode = d.ShortCode,
                                         BillValidationTypeShortDescription = d.ShortDescription,
                                         BillValidationTypeLongDescription = d.LongDescription,

                                     }).ToList();

            var billvalDetailViewModels = (from s in _dbContext.BillValidationSetupDetails
                                           join btd in _dbContext.BillValidationTypeDetails on s.BillValidationTypeDetailId equals btd.Id
                                           join sh in _dbContext.BillValidationSetups on s.BillValidationSetupId equals sh.Id
                                           where !s.IsDeleted && s.BillValidationSetupId == Id
                                           orderby s.Id
                                           select new BillValidationSetupDetailViewModel()
                                           {
                                               Id = s.Id,
                                               Value = s.Value,
                                               BillValidationSetupId = s.BillValidationSetupId,
                                               BillValidationTypeDetailId = s.BillValidationTypeDetailId,
                                               TypeDetailShortCode = btd.ShortCode,
                                               TypeDetailCaptionDescription = btd.CaptionDescription,

                                           }).ToList();

            if (billvalTariff != null)
            {
                billvalTariff.BillValidationSetup = new List<BillValidationSetupViewModel>();
                if (billvalViewModels != null && billvalViewModels.Count > 0)
                    billvalTariff.BillValidationSetup.AddRange(billvalViewModels);

                if (billvalTariff.BillValidationSetup.Count > 0)
                {
                    foreach (var model in billvalTariff.BillValidationSetup)
                    {
                        model.BillValidationSetupDetails = new List<BillValidationSetupDetailViewModel>();
                        if (billvalDetailViewModels != null && billvalDetailViewModels.Count > 0)

                            model.BillValidationSetupDetails.AddRange(billvalDetailViewModels);
                    }
                }
            }
            return billvalTariff;
        }
    }
}
