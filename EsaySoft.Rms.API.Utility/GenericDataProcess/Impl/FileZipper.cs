using System.IO.Compression;


namespace EsaySoft.Rms.API.Utilities.GenericDataProcess.Impl
{
    public class FileZipper : IFileZipper
    {
        /// <summary>
        /// Streams multiple files as a ZIP archive directly into the output stream.
        /// </summary>
        /// <param name="filePaths">List of absolute file paths</param>
        /// <param name="outputStream">Stream to write the ZIP archive to</param>
        /// <param name="compressionLevel">Compression level</param>
        /// <returns>Task</returns>
        public async Task StreamFilesAsZipAsync(List<string> filePaths, Stream outputStream, CompressionLevel compressionLevel = CompressionLevel.Optimal)
        {
            if (filePaths == null || filePaths.Count == 0)
                throw new ArgumentException("No files provided to zip.");

            using (var archive = new ZipArchive(outputStream, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (var filePath in filePaths)
                {
                    if (!File.Exists(filePath))
                        continue;

                    var entryName = Path.GetFileName(filePath); // safe across OS
                    var entry = archive.CreateEntry(entryName, compressionLevel);

                    using var entryStream = entry.Open();
                    using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, true);
                    await fileStream.CopyToAsync(entryStream);
                }
            }
        }
    }

}
