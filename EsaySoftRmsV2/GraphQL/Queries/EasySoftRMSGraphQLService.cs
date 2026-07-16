using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.GraphQL.Queries
{
    public class EasySoftRMSGraphQLService
    {
        private ILogger<EasySoftRMSGraphQLService> _logger;
        private IDataProtector _dataProtector;

        public EasySoftRMSGraphQLService(ILogger<EasySoftRMSGraphQLService> logger, IDataProtector dataProtector)
        {
            _logger = logger;
            _dataProtector = dataProtector;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Lookup> LookUps([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Lookups.Where(s => s.Isdelete == false);
            return _data;
        }


        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Adminhierarchy> AdminHierarchies([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Adminhierarchies
                               .Include(s => s.AdminhierarchyContacts)
                               .Include(s => s.Hierarchynomenclature)
                               .Include(s => s.Service);
            return _data;
        }


        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Billingcycle> BillingCycles([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Billingcycles;
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Calendaryearmaster> CalendarYearMas([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Calendaryearmasters;
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Billinggroup> BillingGroups([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Billinggroups;
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Company> Companys([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Companies
                               .Include(s => s.Services);
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Consumer> Consumers([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Consumers;
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Holidaycalendar> HolidayCalendars([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Holidaycalendars
                               .Include(s => s.Service);
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Hierarchynomenclature> HierarchyNomenclature([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Hierarchynomenclatures
                               .Include(s => s.Adminhierarchies);
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Ledger> Ledgers([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Ledgers;
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Meter> Meters([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Meters;
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Paymentprecedence> PaymentPrecedences([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Paymentprecedences
                               .Include(s => s.Tariffcategory)
                               .Include(s => s.Tariffcomponent);
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Pfrule> PFRules([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Pfrules
                               .Include(s => s.Tariffcategory);
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Processtype> ProcessTypes([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Processtypes;
            return _data;
        }

        //[UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        //[UseProjection]
        //[UseFiltering]
        //[UseSorting]
        //public IQueryable<Processtypesetting> ProcessTypeSettings([Service] IEsaysoftRmsContext context)
        //{
        //    var _data = context.Processtypesettings;
        //                       //.Include(s => s.Calendaryear)
        //                      // .Include(s => s.Processtype);
        //    return _data;
        //}

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Processingcycle> ProcessCycles([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Processingcycles
                               .Include(s => s.Service);
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Processcreation> ProcessCreations([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Processcreations
                               .Include(s => s.Processcreationdetails);
                               //.Include(s => s.Calendaryear);
                               //.Include(s => s.Processtypesetting);
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Rateslab> RateSlabs([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Rateslabs
                               .Include(s => s.Rateslabdetails)
                               .Include(s => s.Tariffcomponentcategoryrateslabs);
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<DataAccessLayer.Models.Master.Service> Services([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Services
                               .Include(s => s.Adminhierarchies)
                               .Include(s => s.Company)
                               .Include(s => s.Holidaycalendars)
                               .Include(s => s.Supplytypes);
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Supplytype> SupplyTypes([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Supplytypes
                               .Include(s => s.Consumertariffcategorysupplytypes);
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Tariffarchival> TariffArchival([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Tariffarchivals;
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Tariffcategory> TariffCategories([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Tariffcategories
                               .Include(s => s.Consumertariffcategorysupplytypes)
                               .Include(s => s.Tariffcategorytariffcomponents)
                               .Include(s => s.Tariffcomponentcategoryrateslabs);
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Tariffcategorytariffcomponent> TariffCategoryTariffComponents([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Tariffcategorytariffcomponents;
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Tariffcomponent> TariffComponents([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Tariffcomponents
                               .Include(s => s.Tariffcategorytariffcomponents)
                               .Include(s => s.Tariffcomponentcategoryrateslabs)
                               .Include(s => s.Paymentprecedences);
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Tariffcomponentcategoryrateslab> TariffComponentCategoryRateSlabs([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Tariffcomponentcategoryrateslabs
                               .Include(s => s.Rateslab)
                               .Include(s => s.Tariffcategory)
                               .Include(s => s.Tariffcomponent);
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Utility> Utilities([Service] IEsaysoftRmsContext context)
        {
            var _data = context.Utilities
                               .Include(s => s.Services);
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<BillValidationType> BillValidationTypes([Service] IEsaysoftRmsContext context)
        {
            var _data = context.BillValidationTypes.Where( s=> s.IsActive == true);
            return _data;
        }

        [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = int.MaxValue)]
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<BillValidationTypeDetail> BillValidationTypeDetails([Service] IEsaysoftRmsContext context)
        {
            var _data = context.BillValidationTypeDetails.Where(s => s.IsActive == true);
            return _data;
        }
    }
}
