using DocumentFormat.OpenXml.Office2010.Excel;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Security;
using EsaySoft.Rms.API.Service.IService.Job;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using EsaySoft.Rms.API.Utilities.GenericDataProcess.Impl;
using EsaySoft.Rms.API.Utilities.RequestResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Path = System.IO.Path;
//using Amazon.S3;
//using Amazon.S3.Model;

namespace EsaySoft.Rms.API.Controllers.Download
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DownloadController : BaseApiController
    {
        private readonly ILogger<DownloadController> _logger;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IScheduleJobService _scheduleJobService;
        private readonly IFileProcessService _fileProcessService;

        public DownloadController(IScheduleJobService scheduleJobService, ILogger<DownloadController> logger, IHttpContextAccessor httpContextAccessor,
            TokenOptions tokenOptions, IWebHostEnvironment env, IConfiguration configuration, IFileProcessService fileProcessService) : base(httpContextAccessor, tokenOptions)
        {
            _logger = logger;
            _env = env;
            _configuration = configuration;
            _scheduleJobService = scheduleJobService;
            _fileProcessService = fileProcessService;
        }

        // GET: api/download/filename.ext
        [HttpGet("{fileName}")]
        public IActionResult GetDownloadUrl(string fileName)
        {
            string mode = _configuration.GetValue<string>("FileDownloadConfig:Mode", "Local");

            return mode switch
            {
                //"AWS" => Ok(new { url = GenerateAwsPresignedUrl(fileName) }),
                "Local" => Ok(new { url = GenerateLocalFileUrl(fileName) }),
                _ => BadRequest("Invalid download mode in configuration")
            };
        }

        [HttpGet("GasBillsPdf")]
        public async Task<IActionResult> GetDownloadUrl(int jobId)
        {
            string mode = _configuration.GetValue<string>("FileDownloadConfig:Mode", "Local");

            var job = await _scheduleJobService.GetJobStatus(jobId);
            if (job == null || string.IsNullOrWhiteSpace(job.OutputPath))
                return NotFound(ApiResponse<long?>.ErrorResponse("Job not found"));

            // MULTIPLE FILES
            if (job.Files != null && job.Files.Count > 1)
            {
                var urlList = new List<string>();

                foreach (var file in job.Files)
                {
                    // file.Value = relative path
                    var fileUrl = GenerateLocalFileUrl(file.Value);
                    urlList.Add(fileUrl);
                }

                return Ok(new { urls = urlList });
            }

            // SINGLE FILE
            return mode switch
            {
                "Local" => Ok(new { url = GenerateLocalFileUrl(job.OutputPath) }),
                _ => BadRequest("Invalid download mode in configuration")
            };
        }

        // ========== AWS PRE-SIGNED URL ==========
        //private string GenerateAwsPresignedUrl(string fileName)
        //{
        //    var request = new GetPreSignedUrlRequest
        //    {
        //        BucketName = _config["FileDownloadConfig:AwsBucket"],
        //        Key = fileName,
        //        Expires = DateTime.UtcNow.AddHours(1),
        //        Verb = HttpVerb.GET
        //    };

        //    return _s3.GetPreSignedURL(request);
        //}

        // ========== LOCAL STATIC FILE DOWNLOAD URL ==========
        //private string GenerateLocalFileUrl(string fileName)
        //{
        //    return $"{Request.Scheme}://{Request.Host}/files/{fileName}";
        //}


        private string GenerateLocalFileUrlV2(string fullFilePath)
        {
            var pathBase = _configuration["AppSettings:PathBase"] ?? string.Empty;
            var fileStoragePath = _configuration["FileStorage:Path"] ?? "C:\\RMSV2\\FileStorage";
            //var fileStoragePath = @"C:\RMSV2\FileStorage";

            // Physical relative path (uses Path.Combine internally, safe)
            var relativePath = Path.GetRelativePath(fileStoragePath, fullFilePath)
                                   .Replace("\\", "/");

            var baseUrl = $"{Request.Scheme}://{Request.Host}";

            // Build URL path (NEVER using Path.Combine)
            if (!string.IsNullOrEmpty(pathBase))
            {
                return $"{baseUrl}/{pathBase}/files/{relativePath}";
            }
            else
            {
                return $"{baseUrl}/files/{relativePath}";
            }
        }

        private string GenerateLocalFileUrl(string relativeFilePath)
        {
            var pathBase = _configuration["AppSettings:PathBase"] ?? string.Empty;
            var baseUrl = $"{Request.Scheme}://{Request.Host}";

            // Build URL path (NEVER using Path.Combine)
            if (!string.IsNullOrEmpty(pathBase))
                return $"{baseUrl}/{pathBase}/files/{relativeFilePath}";
            else
                return $"{baseUrl}/files/{relativeFilePath}";
        }
    }
}
