using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Utilities.RequestResponse
{
    public class FileResponse
    {
        public byte[] ByteArray { get; set; } = [];
        public required string FileName { get; set; }
        public required string ContentType { get; set; }
        public required string Extension { get; set; }
    }
}
