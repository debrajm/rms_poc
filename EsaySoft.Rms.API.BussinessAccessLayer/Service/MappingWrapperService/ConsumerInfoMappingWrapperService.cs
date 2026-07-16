using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Service.IService.MappingWrapperService;
using EsaySoft.Rms.API.Service.IService.Master;

namespace EsaySoft.Rms.API.Service.Service.MappingWrapperService
{
    public sealed class ConsumerInfoMappingService : IConsumerInfoMappingService
    {
        private readonly IAdminHierarchyRepository _adminHierarchyRepo;
        private readonly INetworkhierarchyRepository _networkhierarchyRepository;
        private readonly IBillingGroupRepository _billingGroupRepo;
        private readonly IBillingCycleRepository _billingCycleRepo;
        private readonly IMeterRepository _meterRepo;
        private readonly ILookupRepository _lookupRepository;
        private readonly ILookupService _lookupService;
        private readonly ISupplyTypeRepository _supplyTypeRepository;
        private readonly ITariffCategoryRepository _tariffcategoryRepository;


        public ConsumerInfoMappingService(
            IAdminHierarchyRepository adminHierarchyRepo,
            IBillingGroupRepository billingGroupRepo,
            IBillingCycleRepository billingCycleRepo,
            IMeterRepository meterRepo,
            INetworkhierarchyRepository networkhierarchyRepository,
            ILookupRepository lookupRepository,
            ILookupService lookupService,
            ISupplyTypeRepository supplyTypeRepository,
            ITariffCategoryRepository tariffcategoryRepository)
        {
            _adminHierarchyRepo = adminHierarchyRepo;
            _billingGroupRepo = billingGroupRepo;
            _billingCycleRepo = billingCycleRepo;
            //_sysCodeRepo = sysCodeRepo;
            _meterRepo = meterRepo;
            _networkhierarchyRepository = networkhierarchyRepository;
            _lookupRepository = lookupRepository;
            _lookupService = lookupService;
            _supplyTypeRepository = supplyTypeRepository;
            _tariffcategoryRepository = tariffcategoryRepository;
        }

        public async Task<ConsumerInfoNewViewModel> MapCustomerInfoAsync(ConsumerInfoNewViewModel vm)
        {
            // ---- Lookups ----
            var lookups = await _lookupService.GetLookupCategoryList(
                "AREA_TYPE,METERLOCATION_TYPE_GAS,CONNECTIONSTATUS_TYPE_GAS,CONSUMER_TYPE_GAS," +
                "CONNECTION_TYPE_GAS,CATEGORY_TYPE_GAS,METER_BILL_TYPE,UNIT_TYPE,COMMUNICATION_TYPE");

            // ---- Hierarchy ----
            if (!string.IsNullOrWhiteSpace(vm.AdminHierarchySysCode))
                vm.Adminhierarchyid = await _adminHierarchyRepo.GetIdByCodeAsync(vm.AdminHierarchySysCode);

            if (!string.IsNullOrWhiteSpace(vm.NetworkHierarchySysCode))
                vm.NetworkHierarchyId =
                    await _networkhierarchyRepository.GetIdByCodeAsync(vm.NetworkHierarchySysCode);

            // ---- Tariff ----
            if (!string.IsNullOrWhiteSpace(vm.ConSupplyInfoVM?.TariffCategorySysCode))
                vm.ConSupplyInfoVM.TariffId =
                    (await _tariffcategoryRepository
                        .GetTariffCategoryIdByDescription(vm.ConSupplyInfoVM.TariffCategorySysCode)) ?? 0;

            // ---- Billing ----
            if (!string.IsNullOrWhiteSpace(vm.BillingGroupSysCode))
                vm.BillingGroupId =
                    await _billingGroupRepo.GetBillingGroupId(vm.BillingGroupSysCode) ?? 0;

            if (!string.IsNullOrWhiteSpace(vm.BillingCycleSysCode))
                vm.BillingCycleId =
                    (await _billingCycleRepo.GetIdByCodeAsync(vm.BillingCycleSysCode)) ?? 0;

            // ---- Supply Type ----
            if (!string.IsNullOrWhiteSpace(vm.ConSupplyInfoVM?.SupplyTypeSysCode))
                vm.ConSupplyInfoVM.ConnectionTypeId =
                    await _supplyTypeRepository.GetIdBySysCode(vm.ConSupplyInfoVM.SupplyTypeSysCode);

            // ---- Lookup-based mappings ----
            if (!string.IsNullOrWhiteSpace(vm.AreaTypeSysCode))
                vm.AreaTypeid =
                    lookups.FirstOrDefault(x => x.Syscode == vm.AreaTypeSysCode)?.Id
                    ?? vm.AreaTypeid;

            if (!string.IsNullOrWhiteSpace(vm.ConsumerPrioritySysCode))
                vm.ConsumerPriority =
                    lookups.FirstOrDefault(x => x.Syscode == vm.ConsumerPrioritySysCode)?.Id
                    ?? vm.ConsumerPriority;

            // ---- Supply Info ----
            if (!string.IsNullOrWhiteSpace(vm.ConSupplyInfoVM?.CategorySysCode))
                vm.ConSupplyInfoVM.CategoryId =
                    lookups.FirstOrDefault(x => x.Syscode == vm.ConSupplyInfoVM?.CategorySysCode)?.Id
                    ?? vm.ConSupplyInfoVM.CategoryId;

            if (!string.IsNullOrWhiteSpace(vm.ConSupplyInfoVM?.PaymentTypeSysCode))
                vm.ConSupplyInfoVM.PaymentTypeId =
                    lookups.FirstOrDefault(x => x.Syscode == vm.ConSupplyInfoVM?.PaymentTypeSysCode)?.Id
                    ?? vm.ConSupplyInfoVM.PaymentTypeId;

            if (!string.IsNullOrWhiteSpace(vm.ConSupplyInfoVM?.ConnectionStatusSysCode))
                vm.ConSupplyInfoVM.ConnectionStatusId =
                    lookups.FirstOrDefault(x => x.Syscode == vm.ConSupplyInfoVM?.ConnectionStatusSysCode)?.Id
                    ?? vm.ConSupplyInfoVM.ConnectionStatusId;

            if (!string.IsNullOrWhiteSpace(vm.ConSupplyInfoVM?.LoadTypeSysCode))
                vm.ConSupplyInfoVM.LoadTypeId =
                    lookups.FirstOrDefault(x => x.Syscode == vm.ConSupplyInfoVM?.LoadTypeSysCode)?.Id
                    ?? vm.ConSupplyInfoVM.LoadTypeId;

            if (!string.IsNullOrWhiteSpace(vm.ConSupplyInfoVM?.MeterLocationSysCode))
                vm.ConSupplyInfoVM.MeterLocationid =
                    lookups.FirstOrDefault(x => x.Syscode == vm.ConSupplyInfoVM?.MeterLocationSysCode)?.Id
                    ?? vm.ConSupplyInfoVM.MeterLocationid;

            // ---- Meter Communication ----
            if (!string.IsNullOrWhiteSpace(vm.ConMtrVM?.CommunicationTypeSysCode))
                vm.ConMtrVM.CommunicationTypeId =
                    lookups.FirstOrDefault(x => x.Syscode == vm.ConMtrVM?.CommunicationTypeSysCode)?.Id
                    ?? vm.ConMtrVM.CommunicationTypeId;

            // ---- Meter ----
            if (!string.IsNullOrWhiteSpace(vm.Meterid))
            {
                var meter = await _meterRepo.GetMeterByMSN(vm.Meterid);
                if (meter != null)
                {
                    if (vm.ConMtrVM != null)
                    {
                        vm.ConMtrVM.MeterId = meter.Id;
                        vm.ConMtrVM.MeterNo = meter.Meterid;
                        vm.ConMtrVM.MF = meter.MF;
                        vm.ConMtrVM.Displaydigit = meter.Displaydigit;
                        vm.ConMtrVM.IsActiveMeter = meter.IsActive;
                    }
                    vm.Initialmeterunits = meter.InitialMeterUnit;
                    if (vm.ConMeterInfoVM != null)
                        vm.ConMeterInfoVM.MeterId = meter.Id;
                }
            }

            return vm;
        }
    }
}
