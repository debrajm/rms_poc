using AutoMapper;
using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.NCMS;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.NCMS;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;

namespace EsaySoft.Rms.API.Service.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<DataCounter, DataCounterModel>();          // Entity -> DTO
            CreateMap<DataCounterModel, DataCounter>();          // DTO -> Entity (optional)

            CreateMap<ApplicantViewModel, Applicant>();
            CreateMap<Applicant, ApplicantViewModel>();

            CreateMap<ApplicationViewModel, Application>();
            CreateMap<Application, ApplicationViewModel>();

            CreateMap<ApplicantAddressViewModel, ApplicantAddress>();
            CreateMap<ApplicantAddress, ApplicantAddressViewModel>();

            CreateMap<ApplicationDocumentViewModel, ApplicationDocument>();
            CreateMap<ApplicationDocument, ApplicationDocumentViewModel>();

            CreateMap<ApplicationConnectionViewModel, ApplicationConnection>();
            CreateMap<ApplicationConnection, ApplicationConnectionViewModel>();

            CreateMap<City, CityViewModel>();
            CreateMap<CityViewModel, City>();

            CreateMap<Country, CountryViewModel>();
            CreateMap<CountryViewModel, Country>();

            CreateMap<State, StateViewModel>();
            CreateMap<StateViewModel, State>();

            CreateMap<Street, StreetViewModel>();
            CreateMap<StreetViewModel, Street>();

            CreateMap<Lookup, LookupViewModel>();
            CreateMap<LookupViewModel, Lookup>();

            CreateMap<ApplicationStatusViewModel, ApplicationStatus>();
            CreateMap<ApplicationStatus, ApplicationStatusViewModel>();

            CreateMap<Consumer, ConsumerViewModel>();
            CreateMap<ConsumerViewModel, Consumer>();

            CreateMap<Consumer, ConsumerViewModel3>();
            CreateMap<ConsumerViewModel3, Consumer>();

            CreateMap<Person, PersonViewModel>();
            CreateMap<PersonViewModel, Person>();

            CreateMap<ConsumerMeterInstallationInfo, ConsumerMeterInstallationInfoViewModel>();
            CreateMap<ConsumerMeterInstallationInfoViewModel, ConsumerMeterInstallationInfo>();

            CreateMap<ConsumerSupplyInfo, ConsumerSupplyInfoViewModel>();
            CreateMap<ConsumerSupplyInfoViewModel, ConsumerSupplyInfo>();

            CreateMap<ConsumerWiseMeter, ConsumerWiseMeterViewModel>();
            CreateMap<ConsumerWiseMeterViewModel, ConsumerWiseMeter>();

            CreateMap<Consumer, ConsumerInfoNewViewModel>();
            CreateMap<ConsumerInfoNewViewModel, Consumer>();

            CreateMap<Meter, MeterMasterViewModel>();
            CreateMap<MeterMasterViewModel, Meter>();

            CreateMap<Ledger, LedgerViewModel>();
            CreateMap<LedgerViewModel, Ledger>();

            CreateMap<CRMSPaymentInfo, CRMSPaymentInfoViewModel>();
            CreateMap<CRMSPaymentInfoViewModel, CRMSPaymentInfo>();

            CreateMap<CRMSPaymentDetail, CRMSPaymentDetailViewModel>();
            CreateMap<CRMSPaymentDetailViewModel, CRMSPaymentDetail>();

            CreateMap<ScheduleJob, ScheduleJobViewModel>();
            CreateMap<ScheduleJobViewModel, ScheduleJob>();

            CreateMap<Company, CompanyViewModel>();
            CreateMap<CompanyViewModel, Company>();

            CreateMap<Currency, CurrencyViewModel>();
            CreateMap<CurrencyViewModel, Currency>();

            CreateMap<SecurityDeposit, SecurityDepositViewModel>();
            CreateMap<SecurityDepositViewModel, SecurityDeposit>();

            CreateMap<ScheduleJob, ScheduleJobViewModelV2>();
            CreateMap<ScheduleJobViewModelV2, ScheduleJob>();

            CreateMap<ConsumerBankInfo, ConsumerBankViewModel>();
            CreateMap<ConsumerBankViewModel, ConsumerBankInfo>();

            CreateMap<ConsumerTransferInfo, ConsumerTransferInfoViewModel>();
            CreateMap<ConsumerTransferInfoViewModel, ConsumerTransferInfo>();
        }
    }
}
