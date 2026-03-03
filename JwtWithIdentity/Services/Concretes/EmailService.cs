using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using JwtWithIdentity.Services.Abstracts;

namespace JwtWithIdentity.Services.Concretes
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> options)
        {
            _emailSettings = options.Value;
        }

        public async Task SendEmailAsync(string toEmail)
        {
            if (string.IsNullOrEmpty(toEmail))
            {
                Console.WriteLine("email nulldu");
                return;
            }

            using var smtpClient = new SmtpClient
            {
                Host = _emailSettings.Host,
                Port = 587,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(_emailSettings.Email, _emailSettings.Password),
                EnableSsl = true
            };

            using var mailMessage = new MailMessage
            {
                From = new MailAddress(_emailSettings.Email),
                Subject = "Todo Xatırlatma - Son Tarix Yaxınlaşır!",
                Body = "<h3>Xəbərdarlıq!</h3><p>Todo itemin expire datesi <b>1 gündən az</b> qalıb.</p>",
                IsBodyHtml = true
            };

            mailMessage.To.Add(toEmail);

            try
            {
                await smtpClient.SendMailAsync(mailMessage);
                Console.WriteLine($"Email gonderildi: {toEmail}");
            }
            catch (SmtpException ex)
            {
                Console.WriteLine($"Email gonderilmedi: {toEmail} — xeta: {ex.Message}");
            }
        }
    }
}