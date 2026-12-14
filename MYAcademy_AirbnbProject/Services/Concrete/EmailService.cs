using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger)
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(string to, string subject, string htmlBody, string? textBody = null, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(to))
                throw new ArgumentException("Alıcı e-posta adresi boş olamaz.", nameof(to));

            if (string.IsNullOrWhiteSpace(subject))
                throw new ArgumentException("E-posta konusu boş olamaz.", nameof(subject));

            if (string.IsNullOrWhiteSpace(htmlBody))
                throw new ArgumentException("E-posta içeriği boş olamaz.", nameof(htmlBody));

            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));

            message.To.Add(MailboxAddress.Parse(to));

            message.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = htmlBody,
                TextBody = textBody
            };

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();

            try
            {
                await client.ConnectAsync(_emailSettings.SmtpHost, _emailSettings.SmtpPort, _emailSettings.SecureSocketOptions, cancellationToken);

                await client.AuthenticateAsync(_emailSettings.Username, _emailSettings.Password, cancellationToken);

                await client.SendAsync(message, cancellationToken);

                _logger.LogInformation("E-posta başarıyla gönderildi. Konu: {Subject}", subject);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "E-posta gönderimi sırasında hata oluştu. Konu: {Subject}", subject);

                throw;
            }
            finally
            {
                if (client.IsConnected)
                {
                    try
                    {
                        await client.DisconnectAsync(true, CancellationToken.None);
                    }
                    catch (Exception exception)
                    {
                        _logger.LogWarning(exception, "SMTP bağlantısı kapatılırken hata oluştu.");
                    }
                }
            }
        }
    }
}