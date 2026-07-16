using EsaySoft.Rms.API.DataAccessLayer.Models.Email;
using EsaySoft.Rms.API.Service.IService.EmailService;
using HotChocolate.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EsaySoft.Rms.API.Controllers.Email
{
    [ApiController]
    [Route("api/email")]
    //[Authorize]
    public class EmailController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public EmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendEmail([FromBody] EmailRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            //Working code
            //string filePath = //@"C:\Users\SUNIL KUMAR\OneDrive - Esyasoft Technologies Pvt. Ltd\Desktop\SUNIL_Signature_3.jpg";
            //    @"C:\RMSV2\FileStorage\MeterBills\MeterBills_PC1_1_November_2025\MeterBills_ProcessingCycle1_November_2025_20260205_1.pdf";

            //if (!System.IO.File.Exists(filePath))
            //    return BadRequest("File not found.");

            //byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            //string base64 = Convert.ToBase64String(fileBytes);

            //var emailAttachment = new EmailAttachment
            //{
            //    Name = System.IO.Path.GetFileName(filePath),
            //    ContentType = "application/pdf",   // ✅ Correct MIME type
            //    Base64 = base64
            //};

            //// ✅ Add attachment to request
            //request.Attachments ??= new List<EmailAttachment>();
            //request.Attachments.Add(emailAttachment);

            await _emailService.SendEmailAsync(request);

            return Ok("Email sent successfully.");
        }

    }

}
