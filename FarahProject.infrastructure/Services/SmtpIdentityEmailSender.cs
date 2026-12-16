using System.Net;
using System.Net.Mail;
using FarahProject.infrastructure.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace FarahProject.infrastructure.Services
{
    public sealed class SmtpIdentityEmailSender : IEmailSender<ApplicationUser>
    {
        private readonly IConfiguration _configuration;

        public SmtpIdentityEmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public Task SendConfirmationLinkAsync(
            ApplicationUser user,
            string email,
            string confirmationLink)
        {
            return SendEmailAsync(
                email,
                "Confirm your email",
                $"Use this link to confirm your email address: {confirmationLink}");
        }

        public Task SendPasswordResetCodeAsync(
            ApplicationUser user,
            string email,
            string resetCode)
        {
            return SendEmailAsync(
                email,
                "Password reset code",
                $"Your password reset code is: {resetCode}");
        }

        public Task SendPasswordResetLinkAsync(
            ApplicationUser user,
            string email,
            string resetLink)
        {
            return SendEmailAsync(
                email,
                "Reset your password",
                $"Use this link to reset your password: {resetLink}");
        }

        private async Task SendEmailAsync(
            string email,
            string subject,
            string body)
        {
            var host = RequiredSetting("Email:Smtp:Host");
            var fromAddress = RequiredSetting("Email:Smtp:FromAddress");
            var port = _configuration.GetValue<int?>("Email:Smtp:Port") ?? 587;
            var username = _configuration["Email:Smtp:Username"];
            var password = _configuration["Email:Smtp:Password"];

            using var message = new MailMessage(fromAddress, email, subject, body);
            using var client = new SmtpClient(host, port)
            {
                EnableSsl = _configuration.GetValue("Email:Smtp:EnableSsl", true)
            };

            if (!string.IsNullOrWhiteSpace(username))
            {
                client.Credentials = new NetworkCredential(username, password);
            }

            await client.SendMailAsync(message);
        }

        private string RequiredSetting(string key)
        {
            var value = _configuration[key];
            return !string.IsNullOrWhiteSpace(value)
                ? value
                : throw new InvalidOperationException(
                    $"Required email setting '{key}' is not configured.");
        }
    }
}
