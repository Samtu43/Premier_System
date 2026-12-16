using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;

namespace Premier_System
{
    /// <summary>
    /// Sends application email using SMTP settings from App.config.
    /// Configure these settings for Mailpit during local development.
    /// </summary>
    public sealed class EmailService
    {
        public void Send(string recipient, string subject, string body)
        {
            Send(recipient, subject, body, false);
        }

        public void Send(string recipient, string subject, string body, bool isBodyHtml)
        {
            if (string.IsNullOrWhiteSpace(recipient))
                throw new ArgumentException("A recipient email address is required.", "recipient");

            string host = RequiredSetting("SmtpHost");
            int port;
            if (!int.TryParse(RequiredSetting("SmtpPort"), out port) || port < 1 || port > 65535)
                throw new ConfigurationErrorsException("SmtpPort must be a valid TCP port number.");

            bool enableSsl;
            if (!bool.TryParse(RequiredSetting("SmtpEnableSsl"), out enableSsl))
                throw new ConfigurationErrorsException("SmtpEnableSsl must be true or false.");

            string fromAddress = RequiredSetting("MailFrom");
            string fromName = ConfigurationManager.AppSettings["MailFromName"];

            using (var message = new MailMessage())
            {
                message.From = string.IsNullOrWhiteSpace(fromName)
                    ? new MailAddress(fromAddress)
                    : new MailAddress(fromAddress, fromName);
                message.To.Add(new MailAddress(recipient));
                message.Subject = subject ?? string.Empty;
                message.Body = body ?? string.Empty;
                message.IsBodyHtml = isBodyHtml;

                using (var client = new SmtpClient(host, port))
                {
                    client.EnableSsl = enableSsl;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = false;
                    client.Send(message);
                }
            }
        }

        private static string RequiredSetting(string key)
        {
            string value = ConfigurationManager.AppSettings[key];
            if (string.IsNullOrWhiteSpace(value))
                throw new ConfigurationErrorsException("The appSetting '" + key + "' is required.");
            return value.Trim();
        }
    }
}
