using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Integration;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.GraphQL.Queries;
using EsaySoft.Rms.API.Initiator;
using EsaySoft.Rms.API.Middleware;
using EsaySoft.Rms.API.Service.AutoMapper;
using EsaySoft.Rms.API.Service.IntegrationService;
using EsaySoft.Rms.API.Utilities.Configuration;
using HotChocolate.AspNetCore;
using HotChocolate.AspNetCore.Playground;
using HotChocolate.Data.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Globalization;
using System.Net;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

// Use Serilog as the logging provider
builder.Host.UseSerilog();

#region 🔹 Forwarded Headers (Nginx + IIS)

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto;

    // If Nginx runs on same machine
    //options.KnownProxies.Add(IPAddress.Parse("127.0.0.1"));

    // If using Docker / multiple proxies, comment above and uncomment below:
    // options.KnownNetworks.Clear();
    // options.KnownProxies.Clear();
});

#endregion

// Add memory cache
builder.Services.AddMemoryCache();
//MDM Settings
builder.Services.Configure<MDMSettings>(builder.Configuration.GetSection("MDMSettings"));

//Notify Settings
builder.Services.Configure<NotifySettings>(builder.Configuration.GetSection("NotifySettings"));

// Set URLs here before building app
var linuxPort = builder.Configuration.GetValue<string>("LinuxPort");
if (linuxPort != null)
    builder.WebHost.UseUrls($"http://*:{linuxPort}");

ConfigurationManager configuration = builder.Configuration; // allows both to access and to set up the config
IWebHostEnvironment environment = builder.Environment;

builder.Configuration
    .AddJsonFile($"appsettings.{environment.EnvironmentName}.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables();

IConfiguration Configuration = builder.Configuration;
ConfigReader.DeploymentEnviroment = environment.EnvironmentName;

builder.Services.Configure<LocalStorageOptions>(builder.Configuration.GetSection("FileStorage"));

// Register your background service
builder.Services.AddHostedService<ProcessReadingJobRunner>();
builder.Services.AddHostedService<MdmDataProcessIntegrationJob>();

builder.Services.AddCors(options => options.AddPolicy("ApiCorsPolicy", policy =>
{
    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod().WithExposedHeaders("Content-Disposition");
}));

// Use Localization
builder.Services.AddLocalization();

// Use AutoMapper
//builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

builder.Services.AddGraphQLServer()
                .AddQueryType<EasySoftRMSGraphQLService>(q => q.Name("Query"))
                //.AddMutationType<UserManagementMutations>(m => m.Name("Mutation"))
                .AddFiltering()
                .AddSorting()
                .AddProjections()
                .AddConvention<IFilterConvention>(new FilterConventionExtension(x => x.AddProviderExtension(
                                                        new HotChocolate.Data.Filters.Expressions.QueryableFilterProviderExtension(y => y.AddFieldHandler<QueryableStringInvariantContainsHandler>()))))
                .AddType<UploadType>();

builder.Services.AddControllers()
        .AddViewLocalization()
        .AddDataAnnotationsLocalization();
//.AddJsonOptions(opt =>
//{
//    opt.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
//});

//Add supported cultures
var supportedCultures = new[] { "en", "fr", "es" };
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("en");
    options.SupportedCultures = supportedCultures.Select(x => new CultureInfo(x)).ToList();
    options.SupportedUICultures = supportedCultures.Select(x => new CultureInfo(x)).ToList();
});

//builder.Services.AddDbContext<EsaysoftRmsContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("RmsDevDB")).EnableSensitiveDataLogging());
builder.Services.AddDbContext<EsaysoftRmsContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("RmsDevDB")));
var connectionInfo = Configuration.GetSection(nameof(ConnectionConfiguration)).Get<ConnectionConfiguration>();

//services.AddDbContext<MyDbContext>(options =>
//    options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"))
//           .EnableSensitiveDataLogging()
//);

//read token options from appsettings
var tokenOptions = Configuration.GetSection(nameof(TokenOptions)).Get<TokenOptions>();
builder.Services.AddSingleton(tokenOptions);


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpContextAccessor();

//builder.Services
//        .AddRepositoryModule();

new RegisterServices().RegisterService(builder.Services);

// Configure JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = tokenOptions.Issuer,
        ValidAudience = tokenOptions.Audience,
        ClockSkew = TimeSpan.Zero, // Ensure no grace period
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenOptions.Secret))
    };
});

// Add Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Revenue Management API", Version = "v1.0.0" });

    // Add JWT Authentication to Swagger
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement()
       {
           {
               new Microsoft.OpenApi.Models.OpenApiSecurityScheme
               {
                   Reference = new Microsoft.OpenApi.Models.OpenApiReference
                   {
                       Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                       Id = "Bearer"
                   },
                   Scheme = "oauth2",
                   Name = "Bearer",
                   In = Microsoft.OpenApi.Models.ParameterLocation.Header,
               },
               new List<string>()
           }
       });
});

//-----------
builder.Services.Configure<IISServerOptions>(options =>
{
    options.MaxRequestBodySize = 524288000; // 500MB
});

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = 524288000; // 500MB
});
//----------------

builder.Services.Configure<APIAuthSettings>(builder.Configuration.GetSection("CRMAuthSettings"));
// Named HttpClient used by RmsApiService; base address optional (service will accept absolute or relative urls)
builder.Services.AddHttpClient("CrmsApiClient", client =>
{
    // It's safe to set base if APIUrl is stable
    var apiUrl = builder.Configuration.GetValue<string>("CRMAuthSettings:APIUrl");
    if (!string.IsNullOrEmpty(apiUrl))
    {
        client.BaseAddress = new Uri(apiUrl);
    }
    client.Timeout = TimeSpan.FromSeconds(60);
});
var app = builder.Build();

// Must be first (especially behind Nginx/IIS)
app.UseForwardedHeaders();

//// ========= STATIC FILE HANDLING FOR LARGE FILES =========
var localDir = builder.Configuration["FileStorage:Path"] ?? @"C:\RMSV2\FileStorage";
if (!Directory.Exists(localDir))
{
    Directory.CreateDirectory(localDir);
}

if (!string.IsNullOrEmpty(localDir))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(localDir),
        RequestPath = "/files",
        ServeUnknownFileTypes = true, // allow .iso, .bin, etc.
        OnPrepareResponse = ctx =>
        {
            var fileInfo = new FileInfo(ctx.File.PhysicalPath);

            // Force download with proper filename
            ctx.Context.Response.Headers["Content-Disposition"] = $"attachment; filename=\"{fileInfo.Name}\"";

            // Content length
            ctx.Context.Response.Headers["Content-Length"] = fileInfo.Length.ToString();

            // Accept-Ranges for resume support
            ctx.Context.Response.Headers["Accept-Ranges"] = "bytes";

            // CORS headers
            ctx.Context.Response.Headers["Access-Control-Allow-Origin"] = "*";
            ctx.Context.Response.Headers["Access-Control-Allow-Headers"] = "*";
            ctx.Context.Response.Headers["Access-Control-Allow-Methods"] = "GET,OPTIONS";
        }
    });
}

// Optional: Ensure Accept-Ranges for very large files (20GB+)
app.Use(async (context, next) =>
{
    if (!context.Response.Headers.ContainsKey("Accept-Ranges"))
    {
        context.Response.Headers["Accept-Ranges"] = "bytes";
    }
    await next();
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1.0.0"));
}
else
{
    // Redirect HTTP → HTTPS
    app.UseHttpsRedirection();

    // In production, enforce browser HSTS
    app.UseHsts();

    app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
}

// Add supported cultures
app.UseRequestLocalization();
app.UseSwagger();
app.UseSwaggerUI();
app.UseRouting();

app.UseCors("ApiCorsPolicy");

app.UseAuthentication();
app.UseAuthorization();


//app.MapControllers();

app.UsePlayground(new PlaygroundOptions
{
    QueryPath = "/GraphQL",
    Path = "/playground"
});

// global cors policy
//app.UseCors(x => x
//    .SetIsOriginAllowed(origin => true)
//    //.AllowAnyOrigin()
//    .AllowAnyMethod()
//    .AllowAnyHeader()
//    .AllowCredentials());

app.UseGraphQLGraphiQL();

string env_text = environment.EnvironmentName;

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
    endpoints.MapGet("/", async context =>
    {
        await context.Response.WriteAsync($"Welcome to EasySoft RMS V2 API: {env_text}");
    });
    endpoints.MapGraphQL();
});

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<EsaysoftRmsContext>();
    context.MigrateDatabase();
}

app.Run();
