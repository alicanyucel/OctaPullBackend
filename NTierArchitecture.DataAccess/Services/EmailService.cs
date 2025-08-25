
using Microsoft.Extensions.Options;
using NTierArchitecture.Entities.Models;
using NTierArchitecture.Entities.Services;
using System.Net;
using System.Net.Mail;
namespace NTierArchitecture.DataAccess.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public EmailService(IOptions<EmailSettings> options)
    {
        _settings = options.Value;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        using var client = new SmtpClient(_settings.ServerAddress, _settings.ServerPort)
        {
            EnableSsl = _settings.ServerUseSsl,
            Credentials = new NetworkCredential(_settings.Username, _settings.Password)
        };

        var mailMessage = new MailMessage
        {
            From = new MailAddress(_settings.FromAddress, _settings.FromName),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };

        mailMessage.To.Add(to);

        await client.SendMailAsync(mailMessage);
    }
}


