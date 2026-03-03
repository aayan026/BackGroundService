namespace JwtWithIdentity.Services.Abstracts;


public interface IEmailService
{
    Task SendEmailAsync(string toEmail);
}

