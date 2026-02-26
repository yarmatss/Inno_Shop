namespace InnoShop.Identity.Application.Common.Interfaces;

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
    Task SendEmailConfirmationAsync(string to, string userName, string confirmationLink);
    Task SendEmailChangeConfirmationAsync(string to, string userName, string confirmationLink);
    Task SendPasswordResetAsync(string to, string userName, string resetLink);
}
