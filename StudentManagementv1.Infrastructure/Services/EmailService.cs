using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using StudentManagementv1.Application.Configuration;
using StudentManagementv1.Application.DTOs.Email;
using StudentManagementv1.Application.Interfaces;

namespace StudentManagementv1.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task SendEmailAsync(EmailRequestDto request)
        {
            var message = new MimeMessage();

            message.From.Add(
                new MailboxAddress(
                    _emailSettings.Name,
                    _emailSettings.EmailId));

            message.To.Add(
                MailboxAddress.Parse(request.ToEmail));

            message.Subject = request.Subject;

            var body = new BodyBuilder
            {
                HtmlBody = request.Body
            };

            message.Body = body.ToMessageBody();

            using var smtp = new SmtpClient();

            smtp.Timeout = 30000;

            await smtp.ConnectAsync(
                _emailSettings.Host,
                _emailSettings.Port,
                SecureSocketOptions.SslOnConnect);

            await smtp.AuthenticateAsync(
                _emailSettings.EmailId,
                _emailSettings.Password);

            await smtp.SendAsync(message);

            await smtp.DisconnectAsync(true);
        }
    }
}

