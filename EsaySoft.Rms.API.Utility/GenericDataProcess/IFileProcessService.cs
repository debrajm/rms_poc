using EsaySoft.Rms.API.Utilities.GenericDataProcess.Impl;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Utilities.GenericDataProcess
{
    public interface IFileProcessService
    {
        Task<FileSaveResult> SaveFileAsync(IFormFile file, string? basePath = null, string? rootDirectory = null, bool? isNewName = false);
        Task<byte[]> GetFileBytesAsync(string filePath);
        string GetAbsolutePath(string relativePath);

    }
}
