using System.IO.Compression;

namespace EsaySoft.Rms.API.Utilities.GenericDataProcess
{
    public interface IFileZipper
    {
        Task StreamFilesAsZipAsync(List<string> filePaths, Stream outputStream, CompressionLevel compressionLevel = CompressionLevel.Optimal);
    }
}
