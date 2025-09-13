using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonLayer.Entities;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace BusinessLayer.Notifications
{
    public class EmailNotification : IEmailNotification
    {
        public IConfiguration _configuration;

        public EmailNotification(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void SendEmail(EmailSetting emailSetting)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(
                   "demo",
                   _configuration["EmailSettings:EmailFrom"]));

            message.To.Add(new MailboxAddress(
                emailSetting.ReceiverName,
                emailSetting.EmailTo));

            message.Subject = emailSetting.subject;

            message.Body = new TextPart("plain")
            {
                Text = emailSetting.Body
            };

            using (var client = new SmtpClient())
            {
                client.Connect(
                    _configuration["EmailSettings:Host"],
                    Convert.ToInt32(_configuration["EmailSettings:Port"]),
                    false);

                // Note: only needed if the SMTP server requires authentication
                client.Authenticate(
                    _configuration["EmailSettings:Username"],
                    _configuration["EmailSettings:Password"]);

                client.Send(message);
                client.Disconnect(true);
            }
        }


    }
}
