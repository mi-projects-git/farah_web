using FarahProject.infrastructure.Data.Entities;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.infrastructure.Services
{


    public sealed class IdentityEmailSender : IEmailSender<ApplicationUser>
    {
        private readonly SmtpOptions _options;

        public IdentityEmailSender(IOptions<SmtpOptions> options)
        {
            _options = options.Value;
        }

        public async Task SendPasswordResetCodeAsync(
            ApplicationUser user,
            string email,
            string resetCode)
        {
            using var message = new System.Net.Mail.MailMessage
            {
                From = new System.Net.Mail.MailAddress(_options.FromEmail, _options.FromName),
                Subject = "كود استعادة كلمة المرور",
                Body = $"كود استعادة كلمة المرور الخاص بك هو {resetCode}.",
                SubjectEncoding = Encoding.UTF8,
                BodyEncoding = Encoding.UTF8,
                IsBodyHtml = false
            };

            message.To.Add(email);

            using var smtp = new System.Net.Mail.SmtpClient(_options.Host, _options.Port)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new System.Net.NetworkCredential(
                    _options.Username,
                    _options.Password)
            };

            await smtp.SendMailAsync(message);
        }

        public Task SendConfirmationLinkAsync(
            ApplicationUser user,
            string email,
            string confirmationLink)
        {
            return SendAsync(
                email,
                "تأكيد البريد الإلكتروني",
                $"افتح الرابط التالي لتأكيد بريدك الإلكتروني:\n{confirmationLink}");
        }

        public Task SendPasswordResetLinkAsync(
            ApplicationUser user,
            string email,
            string resetLink)
        {
            return SendAsync(
                email,
                "استعادة كلمة المرور",
                $"افتح الرابط التالي لتغيير كلمة المرور:\n{resetLink}");
        }

        private async Task SendAsync(string email, string subject, string body)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(_options.FromName, _options.FromEmail));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = subject;
            message.Body = new TextPart("plain") { Text = body };

            using var client = new SmtpClient();

            await client.ConnectAsync(
                _options.Host,
                _options.Port,
                SecureSocketOptions.StartTls);

            await client.AuthenticateAsync(_options.Username, _options.Password);
            await client.SendAsync(new MailKit.SendRequest(message));
            await client.DisconnectAsync(true);
        }
    }
}
