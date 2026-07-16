using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Helper;
using EsaySoft.Rms.API.DataAccessLayer.Helper.Implementations;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.Repository.Implementations;
using EsaySoft.Rms.API.Repository.Implementations.NCMS;
using EsaySoft.Rms.API.Repository.IRepository;
using EsaySoft.Rms.API.Repository.IRepository.NCMS;
using EsaySoft.Rms.API.Service.IService;
using EsaySoft.Rms.API.Service.IService.BackgroundService;
using EsaySoft.Rms.API.Service.IService.EmailService;
using EsaySoft.Rms.API.Service.IService.NCMS;
using EsaySoft.Rms.API.Service.IService.PaymentProcessing;
using EsaySoft.Rms.API.Service.PaymentProcessingService;
using EsaySoft.Rms.API.Service.Service;
using EsaySoft.Rms.API.Service.Service.BackgroundService;
using EsaySoft.Rms.API.Service.Service.EmailService;
using EsaySoft.Rms.API.Service.Service.NCMS;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.GenericDataProcess.Impl;
using EsaySoft.Rms.API.Utilities.VoucherGeneration;
using EsaySoft.Rms.API.Utilities.VoucherGeneration.Impl;
using EsaySoft.Rms.API.Utilities.WordConversion;
using EsaySoft.Rms.API.Utilities.WordConversion.Impl;
using Microsoft.Extensions.Options;
using Scrutor;

namespace EsaySoft.Rms.API.Initiator
{
    public class RegisterServices
    {
        /// <summary>
        /// Register Services
        /// </summary>
        /// <param name="services"></param>
        public void RegisterService(IServiceCollection services)
        {
            services.AddTransient<EsaysoftRmsContext>();
            services.AddScoped<IEsaysoftRmsContext>(provider => provider.GetRequiredService<EsaysoftRmsContext>());

            services.Scan(scan => scan
                    .FromAssembliesOf(typeof(RepositoryInterfacesAssemblyHelper), typeof(RepositoryClassesAssemblyHelper))
                    .AddClasses(classes => classes.InNamespaces(RepositoryClassesAssemblyHelper.Namespace))
                    .UsingRegistrationStrategy(RegistrationStrategy.Replace(ReplacementBehavior.ServiceType))
                    .AsMatchingInterface()
                    .WithScopedLifetime()
                );

            services.Scan(scan => scan
                    .FromAssembliesOf(typeof(ServiceInterfaceAssemblyHelper), typeof(ServiceClassesAssemblyHelper))
                    .AddClasses(classes => classes.InNamespaces(ServiceClassesAssemblyHelper.Namespace))
                    .UsingRegistrationStrategy(RegistrationStrategy.Replace(ReplacementBehavior.ServiceType))
                    .AsMatchingInterface()
                    .WithScopedLifetime()
                );


            services.AddScoped<IGeneticDataProcessService, GenericDataProcessService>();
            services.AddScoped<IVoucherGeneration, VoucherGeneration>();
            services.AddScoped<IPaymentProcessEngine, PaymentProcessEngine>();
            services.AddSingleton<IProcessReadingService, ProcessReadingService>();
            services.AddScoped<IApplicationService, ApplicationService>();
            services.AddScoped<IApplicantRepository, ApplicantRepository>();
            services.AddScoped<IApplicationDocumentRepository, ApplicationDocumentRepository>();
            services.AddScoped<IApplicantAddressRepository, ApplicantAddressRepository>();
            services.AddScoped<IFileProcessService, FileProcessService>();
            services.AddScoped<IPdfGeneratorService, PdfGeneratorService>();
            services.AddScoped<IWordConversion, WordConversion>();
            services.AddScoped<IFileZipper, FileZipper>();
            services.AddScoped<ISqlQueryExecutor, SqlQueryExecutor>();
            services.AddSingleton(sp => sp.GetRequiredService<IOptions<APIAuthSettings>>().Value);
            services.AddSingleton<IMdmDataProcessService, MdmDataProcessService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<NotifyEmailProvider>();
        }
    }
}
