using EsaySoft.Rms.API.DataAccessLayer.Models.Email;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Service.IService.EmailService
{
    public interface IEmailService
    {
        Task SendEmailAsync(EmailRequest request, CancellationToken cancellationToken = default);
    }
}
