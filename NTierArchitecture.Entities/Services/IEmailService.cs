namespace NTierArchitecture.Entities.Services;

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
}
