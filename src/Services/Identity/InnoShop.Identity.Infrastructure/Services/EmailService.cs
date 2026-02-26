using InnoShop.Identity.Application.Common.Interfaces;
using InnoShop.Identity.Infrastructure.Configuration;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace InnoShop.Identity.Infrastructure.Services;

public class EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger) : IEmailService
{
    private readonly EmailSettings _emailSettings = emailSettings.Value;

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        try
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;

            var builder = new BodyBuilder
            {
                HtmlBody = body
            };
            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, 
                _emailSettings.EnableSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None);

            if (!string.IsNullOrEmpty(_emailSettings.Username))
            {
                await smtp.AuthenticateAsync(_emailSettings.Username, _emailSettings.Password);
            }

            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);

            logger.LogInformation("Email sent successfully to {To}", to);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send email to {To}", to);
            throw;
        }
    }

    public async Task SendEmailConfirmationAsync(string to, string userName, string confirmationLink)
    {
        var subject = "Confirm your email - InnoShop";
        var body = $@"
            <html>
            <body style='font-family: Arial, sans-serif;'>
                <h2>Welcome to InnoShop, {userName}!</h2>
                <p>Thank you for registering. Please confirm your email address by clicking the link below:</p>
                <p>
                    <a href='{confirmationLink}' 
                       style='background-color: #4CAF50; color: white; padding: 14px 20px; 
                              text-decoration: none; border-radius: 4px; display: inline-block;'>
                        Confirm Email
                    </a>
                </p>
                <p>Or copy and paste this link into your browser:</p>
                <p>{confirmationLink}</p>
                <p>This link will expire in 24 hours.</p>
                <hr>
                <p style='color: #666; font-size: 12px;'>
                    If you didn't create an account, please ignore this email.
                </p>
            </body>
            </html>
        ";

        await SendEmailAsync(to, subject, body);
    }

    public async Task SendEmailChangeConfirmationAsync(string to, string userName, string confirmationLink)
    {
        var subject = "Confirm your new email address - InnoShop";
        var body = $@"
            <html>
            <body style='font-family: Arial, sans-serif;'>
                <h2>Email Change Request</h2>
                <p>Hello {userName},</p>
                <p>You requested to change your email address. Please confirm your new email by clicking the link below:</p>
                <p>
                    <a href='{confirmationLink}' 
                       style='background-color: #FF9800; color: white; padding: 14px 20px; 
                              text-decoration: none; border-radius: 4px; display: inline-block;'>
                        Confirm New Email
                    </a>
                </p>
                <p>Or copy and paste this link into your browser:</p>
                <p>{confirmationLink}</p>
                <p>This link will expire in 24 hours.</p>
                <p><strong>Important:</strong> Your current email will remain active until you confirm this new email address.</p>
                <hr>
                <p style='color: #666; font-size: 12px;'>
                    If you didn't request this email change, please ignore this message and contact support immediately.
                </p>
            </body>
            </html>
        ";

        await SendEmailAsync(to, subject, body);
    }

    public async Task SendPasswordResetAsync(string to, string userName, string resetLink)
    {
        var subject = "Reset your password - InnoShop";
        var body = $@"
            <html>
            <body style='font-family: Arial, sans-serif;'>
                <h2>Password Reset Request</h2>
                <p>Hello {userName},</p>
                <p>We received a request to reset your password. Click the link below to reset it:</p>
                <p>
                    <a href='{resetLink}' 
                       style='background-color: #2196F3; color: white; padding: 14px 20px; 
                              text-decoration: none; border-radius: 4px; display: inline-block;'>
                        Reset Password
                    </a>
                </p>
                <p>Or copy and paste this link into your browser:</p>
                <p>{resetLink}</p>
                <p>This link will expire in 1 hour.</p>
                <hr>
                <p style='color: #666; font-size: 12px;'>
                    If you didn't request a password reset, please ignore this email or contact support if you have concerns.
                </p>
            </body>
            </html>
        ";

        await SendEmailAsync(to, subject, body);
    }
}
