using EsaySoft.Rms.API.Utilities.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace EsaySoft.Rms.API.Utilities.GenericDataProcess.Impl
{
    public class FileProcessService : IFileProcessService
    {
        private readonly IConfiguration _configuration;
        private readonly IOptions<LocalStorageOptions> _localStorageOptions;
        public FileProcessService(IConfiguration configuration, IOptions<LocalStorageOptions> localStorageOptions)
        {
            _configuration = configuration;
            _localStorageOptions = localStorageOptions;
        }
        public async Task<FileSaveResult> SaveFileAsync(IFormFile file, string basePath, string rootDirectory, bool? isNewName = false)
        {
            string newFileName, fileExtension;
            try
            {
                if (file == null || string.IsNullOrEmpty(file.FileName))
                {
                    return new FileSaveResult { Success = false, ErrorMessage = "File doesn't exist" };
                }
                string directoryPath = Path.Combine(basePath, rootDirectory);
                // Ensure the directory exists
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath!);
                }

                string filePath = Path.Combine(directoryPath, file.FileName);
                if (isNewName.HasValue && isNewName.Value)
                {
                    // Generate a new random file name
                    fileExtension = Path.GetExtension(file.FileName);
                    newFileName = $"{Guid.NewGuid()}{fileExtension}";
                    // Combine the path and file name
                    filePath = Path.Combine(directoryPath, newFileName);
                }

                using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.ReadWrite))
                {
                    await file.CopyToAsync(stream);
                }

                // Return success with relative path
                var relativePath = Path.GetRelativePath(basePath, filePath).Replace("\\", "/");
                return new FileSaveResult { Success = true, SavedPath = filePath, RelativePath = relativePath, FileName = file.FileName };
            }
            catch (Exception ex)
            {
                return new FileSaveResult { Success = false, ErrorMessage = ex.Message };
            }
        }


        public async Task<byte[]?> GetFileBytesAsync(string filePath)
        {
            if (!File.Exists(filePath))
                //throw new FileNotFoundException("File not found at path.", filePath);
                return null;

            //var fileExtension = Path.GetExtension(filePath).ToLowerInvariant();
            //var contentType = GetContentType(fileExtension);

            return await File.ReadAllBytesAsync(filePath);
        }

        private string GetContentType(string extension)
        {
            return extension switch
            {
                ".pdf" => "application/pdf",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".txt" => "text/plain",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                _ => "application/octet-stream"
            };
        }

        public string GetAbsolutePath(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                throw new ArgumentNullException(nameof(relativePath));

            // Normalize separators and trim
            relativePath = relativePath
                .Trim()
                .TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                .Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);

            // Combine with base root
            var basePath = _localStorageOptions.Value.Path;

            // Build final absolute path
            var absolutePath = Path.GetFullPath(Path.Combine(basePath, relativePath));

            // Security: Prevent path traversal outside the base folder
            if (!absolutePath.StartsWith(Path.GetFullPath(basePath), StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Invalid relative path.");

            return absolutePath;
        }

    }

    public class FileSaveResult
    {
        public bool Success { get; set; }
        public string SavedPath { get; set; }
        public string RelativePath { get; set; }
        public string? FileName { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class FileFetchResult
    {
        public bool Success { get; set; }
        public byte[]? FileBytes { get; set; }
        public string? FileName { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
