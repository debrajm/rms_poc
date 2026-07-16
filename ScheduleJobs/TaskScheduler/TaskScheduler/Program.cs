using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;
using TaskScheduler.DBContext;
using TaskScheduler.Jobs;

var builder = WebApplication.CreateBuilder(args);

// Set URLs here before building app 
var linuxPort = builder.Configuration.GetValue<string>("LinuxPort"); //linuxport:4116
if (linuxPort != null)
    builder.WebHost.UseUrls($"http://*:{linuxPort}");

// Add services to the container.
builder.Services.AddDbContext<HangfireDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("HangfireConnection")));

// Configure PostgreSQL storage with custom options
var postgreSqlOptions = new PostgreSqlStorageOptions
{
    DistributedLockTimeout = TimeSpan.FromMinutes(5) // Adjust the timeout as needed
};

// Add Hangfire services and configure PostgreSQL as the storage backend
builder.Services.AddHangfire(configuration => configuration.UsePostgreSqlStorage(builder.Configuration.GetConnectionString("HangfireConnection"), postgreSqlOptions));

//+++++++++++++++++++++++++++++++++++++++++++++++++++++++++
builder.Services.AddHttpClient();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<DailyScheduleLogGenerationJobs>();
builder.Services.AddScoped<ScheduleLogProcessJob>();
builder.Services.AddScoped<BulkDataImportProcessJob>();
builder.Services.AddScoped<BulkMeterDataImportProcessJob>();
//builder.Services.AddScoped<RecurringJobs>();
//+++++++++++++++++++++++++++++++++++++++++++++++++++++++++
builder.Services.AddCors(options => options.AddPolicy("ApiCorsPolicy", policy =>
{
    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
}));

// Add Hangfire server
builder.Services.AddHangfireServer();

builder.Services.AddControllers();

var app = builder.Build();
app.UseRouting();
app.UseCors("ApiCorsPolicy");
app.UseAuthorization();

// Use Hangfire Dashboard for monitoring jobs
app.UseHangfireDashboard("/hangfire");

//app.UseHangfireDashboard();
app.UseHangfireServer();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});
//app.MapControllers();

var _environemnt = builder.Configuration.GetSection("ApiSettings:Environment").Value;

var _prod_schuleLogUrl = builder.Configuration.GetSection("ApiSettings:ProdScheduleLogsUrl").Value;
var _prod_schuleLogProcessUrl = builder.Configuration.GetSection("ApiSettings:ProdScheduleLohProcessUrl").Value;
var _prod_apiUrl = builder.Configuration.GetSection("ApiSettings:ProdAPIUrl").Value;

var _prodAuthUrl = builder.Configuration.GetSection("AuthSettings:ProdUserAuthenticationAPIUrl").Value;
var _prodAuthUserid = builder.Configuration.GetSection("AuthSettings:Credentials").GetSection("UserId").Value;
var _prodAuthUserpw = builder.Configuration.GetSection("AuthSettings:Credentials").GetSection("Password").Value;

var _prodCRMAuthUrl = builder.Configuration.GetSection("CRMAuthSettings:ProdUserAuthenticationAPIUrl").Value;
var _prodCRMAuthUserid = builder.Configuration.GetSection("CRMAuthSettings:Credentials").GetSection("UserId").Value;
var _prodCRMAuthUserpw = builder.Configuration.GetSection("CRMAuthSettings:Credentials").GetSection("Password").Value;

var _prodScheduleDailyPaymentProcess = builder.Configuration.GetSection("ApiSettings:ProdScheduleDailyPaymentProcess").Value;
var _prodScheduleAdvancePaymentProcess = builder.Configuration.GetSection("ApiSettings:ProdScheduleAdvancePaymentProcess").Value;

#region daily scheduler log generation job for Production environment
// It creates schedule jobs in job.schedule table "api/ScheduleLog/SaveScheduleLog" 
RecurringJob.AddOrUpdate<DailyScheduleLogGenerationJobs>("Execute Schedule Log Job - Production", job => job.ExecuteScheduleLogMethod(_prod_schuleLogUrl, _prodAuthUrl, _prodAuthUserid, _prodAuthUserpw), "*/59 * * * *");

// It pickup unschedule jobs from job.schedule table "api/ScheduleLog/GetUnScheduledTask"
RecurringJob.AddOrUpdate<ScheduleLogProcessJob>("Execute Schedule Job Process - Production", job => job.ExecuteScheduleLogProcessMethod(_prod_schuleLogProcessUrl, _prodAuthUrl, _prodAuthUserid, _prodAuthUserpw), "*/5 * * * *");

//It execute meter reading validation
//RecurringJob.AddOrUpdate<RecurringJobs>("Execute Schedule Meter Reading Validation - Production", job => job.ExecuteScheuleTasks(_prod_apiUrl, _prodAuthUrl, _prodAuthUserid, _prodAuthUserpw, "POST"), "*/10 * * * *");

//For meter reading data posting from meterdataparser table to meterreading table
RecurringJob.AddOrUpdate<RecurringJobs>("Post Meter Reading Data - Production", job => job.ExecuteMeterReadingDataInsertMethod(_prod_apiUrl, _prodAuthUrl, _prodAuthUserid, _prodAuthUserpw), "*/5 * * * *");

//For consumer dump data posting from csv to consumer_import_dump table
RecurringJob.AddOrUpdate<BulkDataImportProcessJob>("Post Consumer Dump Data - Production", job => job.ExecuteConsumerDumpDataInsertMethod(_prod_apiUrl, _prodAuthUrl, _prodAuthUserid, _prodAuthUserpw), "*/5 * * * *");

// For aproved data posting from consumer_import_dump table to Consumer table
RecurringJob.AddOrUpdate<BulkDataImportProcessJob>("Consumer Data Import - Production", job => job.ExecuteConsumerDataProcessMethod(_prod_apiUrl, _prodAuthUrl, _prodAuthUserid, _prodAuthUserpw), "*/15 * * * *");

//For meter dump data posting from csv to Meterimportdump table
RecurringJob.AddOrUpdate<BulkMeterDataImportProcessJob>("Post Meter Dump Data - Production", job => job.ExecuteMeterDumpDataInsertMethod(_prod_apiUrl, _prodAuthUrl, _prodAuthUserid, _prodAuthUserpw), "*/5 * * * *");

// For aproved data posting from Meterimportdump table to Meter table 
RecurringJob.AddOrUpdate<BulkMeterDataImportProcessJob>("Meter Data Import - Production", job => job.ExecuteMeterDataProcessMethod(_prod_apiUrl, _prodAuthUrl, _prodAuthUserid, _prodAuthUserpw), "*/15 * * * *");

//For Periodic Data Counter Update Flow Process
RecurringJob.AddOrUpdate<DataSyncFlowProcessJob>("Periodic Data Counter Update - Production", job => job.ExecutePeriodicDataCounterUpdateMethod(_prod_apiUrl, _prodAuthUrl, _prodAuthUserid, _prodAuthUserpw), "*/5 * * * *");

//For Payment collection dump data posting from csv to payment_collection_import_dump table
RecurringJob.AddOrUpdate<BulkPaymentCollectionDataImportProcessJob>("Post Payment Collection Dump Data - Production", job => job.ExecutePaymentCollectionDumpDataInsertMethod(_prod_apiUrl, _prodAuthUrl, _prodAuthUserid, _prodAuthUserpw), "*/5 * * * *");

// For aproved data posting from payment_collection_import_dump table to Payment Hdr and Detail table 
RecurringJob.AddOrUpdate<BulkPaymentCollectionDataImportProcessJob>("Payment Collection Data Import - Production", job => job.ExecutePaymentCollectionDataProcessMethod(_prod_apiUrl, _prodAuthUrl, _prodAuthUserid, _prodAuthUserpw), "*/15 * * * *");

//For Daily Payment Processing
RecurringJob.AddOrUpdate<DailyPaymentProcessJob>("Daily Payment Processing - Production", job => job.ExecuteDailyPaymentProcessMethod(_prodAuthUrl, _prodAuthUserid, _prodAuthUserpw, _prodScheduleDailyPaymentProcess), "0 5 * * *");

//For Advance Payment Processing
RecurringJob.AddOrUpdate<AdvancePaymentProcessJob>("Advance Payment Processing - Production", job => job.ExecuteAdvancePaymentProcessMethod(_prodAuthUrl, _prodAuthUserid, _prodAuthUserpw, _prodScheduleAdvancePaymentProcess), "0 4 * * *");

#endregion


#region Hangfire information on cron expression
//////#### Execute the command every minute of every day. ->> * * * * *
//////#### To run the job every 5 minutes ->> */5 * * * *
//////#### To run the job every hour at minute 0 ->> 0 * * * *
//////#### To run the job every day at midnight ->> 0 0 * * *
//////#### To run the job every Sunday at midnight ->> 0 0 * * 0
//////#### To run the job every 1st day of the month at midnight ->> 0 0 1 * *
//////#### To run the job once per month on the 2nd day, at 3PM ->> 0 0 15 2 *
//////#### To run the job once per week on Sunday at 4AM ->> 0 4 * * 0
//////#### To run the job once per month on the last day of the month at 11:55PM ->> 55 23 L * *
//////#### To run the job every Saturday and Sunday at 2AM ->> 0 2 * * 6,0
//////#### To run the job every Friday at 5PM ->> 0 17 * * 5
//////#### To run the job every Monday to Friday at 6AM ->> 0 6 * * 1-5
//////#### To run the job every 15 minutes between 8AM and 5PM on weekdays ->> */15 8-17 * * 1-5
//////#### To run the job every 10 minutes between 8AM and 6PM on the 1st and 15th of each month ->> */10 8-18 1,15 * *
//////#### To run the job every 5 minutes between 9AM and 6PM on weekdays in January and June ->> */5 9-18 * 1,6 1-5
//////#### To run the job at 05:00 AM of every day ->> 0 5 * * *
//////#### To run the job at 11:45 PM of every day ->> 45 23 * * *
//////#### Explanation of all the fields used by cronjob schedular :
//////#### field #   meaning        allowed values
//////#### -------   ------------   --------------
//////####    1      minute         0-59
//////####    2      hour           0-23
//////####    3      day of month   1-31
//////####    4      month          1-12 (or names, see below)
//////####    5      day of week    0-7 (0 or 7 is Sun, or use names)
//////#### -------   ------------   --------------
#endregion

app.Run();
