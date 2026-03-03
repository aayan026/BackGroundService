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

        public async Task SendEmailAsync(string ToEmail)
        {
            var smptClient = new SmtpClient();

            smptClient.Host = _emailSettings.Host;
            smptClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            smptClient.UseDefaultCredentials = false;
            smptClient.Port = 587;
            smptClient.Credentials = new NetworkCredential(_emailSettings.Email, _emailSettings.Password);
            smptClient.EnableSsl = true;

            var mailMessage = new MailMessage();

            mailMessage.From = new MailAddress(_emailSettings.Email);
            mailMessage.To.Add(ToEmail);

            mailMessage.Body = "todo itemin expire datesi 1 gunden az qalib";
            mailMessage.IsBodyHtml = true;


            await smptClient.SendMailAsync(mailMessage);
        }
    }
}
