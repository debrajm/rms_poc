using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Email
{
    public class EmailRequest
    {
        public string From { get; set; } = default!;

        public List<string> To { get; set; } = new();

        public string Subject { get; set; } = default!;

        public string Body { get; set; } = default!;

        /// Example: "Text" or "Html"
        public string ContentType { get; set; } = "Text";

        public List<EmailAttachment>? Attachments { get; set; }
        public List<string>? Cc { get; set; } = new();
        public List<string>? Bcc { get; set; } = new();

    }

    public class EmailAttachment
    {
        public string Name { get; set; } = default!;

        public string ContentType { get; set; } = default!;

        /// <summary>
        /// Base64 encoded file content
        /// </summary>
        public string Base64 { get; set; } = default!;
    }
}
