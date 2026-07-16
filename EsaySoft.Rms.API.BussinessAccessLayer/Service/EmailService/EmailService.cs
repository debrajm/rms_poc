using EsaySoft.Rms.API.DataAccessLayer.Models.Email;
using EsaySoft.Rms.API.Service.IService.EmailService;
using Microsoft.Extensions.Logging;

namespace EsaySoft.Rms.API.Service.Service.EmailService
{
    public class EmailService : IEmailService
    {
        private readonly NotifyEmailProvider _emailProvider;
        private readonly ILogger<EmailService> _logger;

        public EmailService(NotifyEmailProvider emailProvider, ILogger<EmailService> logger)
        {
            _emailProvider = emailProvider;
            _logger = logger;
        }

        public async Task SendEmailAsync(EmailRequest request, CancellationToken cancellationToken = default)
        {
            const int maxRetries = 3;
            int attempt = 0;

            while (true)
            {
                attempt++;

                try
                {
                    string token = await _emailProvider.GetBearerToken(cancellationToken);
                    await _emailProvider.SendAsync(request, token, cancellationToken);

                    _logger.LogInformation("Email sent to {Recipient} on attempt {Attempt}", string.Join(",", request.To), attempt);
                    return;
                }
                catch (ApplicationException ex) when (attempt < maxRetries)
                {
                    _logger.LogWarning(ex, "Transient error sending email, retry attempt {Attempt}", attempt);
                    await Task.Delay((int)Math.Pow(2, attempt) * 1000, cancellationToken);
                }
                catch (HttpRequestException ex) when (attempt < maxRetries)
                {
                    _logger.LogWarning(ex, "Network error sending email, retry attempt {Attempt}", attempt);
                    await Task.Delay((int)Math.Pow(2, attempt) * 1000, cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Fatal error sending email after {Attempt} attempts", attempt);
                    throw;
                }
            }
        }
    }
}



