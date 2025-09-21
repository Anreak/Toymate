using Services.Interfaces;
using System.Net.Mail;
using System.Net;
using Microsoft.Extensions.Configuration;

namespace Services.Implementations
{
    public class MailService : IMailService
    {
        private readonly IConfiguration _config;

        public MailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var smtpSettings = _config.GetSection("SmtpSettings");
            var fromAddress = smtpSettings["FromAddress"]!;
            var host = smtpSettings["Host"]!;
            var port = int.Parse(smtpSettings["Port"]!);
            var username = smtpSettings["Username"]!;
            var password = smtpSettings["Password"]!;
            var enableSsl = bool.Parse(smtpSettings["EnableSsl"]!);

            // Create the branded HTML content for the email
            var brandedBody = $@"
            <html>
            <body style='font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 20px;'>
                <div style='max-width: 600px; margin: auto; background-color: #ffffff; padding: 20px; border-radius: 8px; box-shadow: 0 0 10px rgba(0,0,0,0.1);'>
                    <h2 style='color: #333333; text-align: center;'>Welcome to Toymate!</h2>
                    <p style='color: #666666;'>Hi,</p>
                    <p style='color: #666666;'>{body}</p>
                    <p style='color: #666666;'>Thanks for choosing Toymate!</p>
                    <p style='color: #999999; font-size: 12px; text-align: center;'>&copy; 2025 Toymate. All rights reserved.</p>
                </div>
            </body>
            </html>
        ";

            var mailMessage = new MailMessage(fromAddress, toEmail, subject, brandedBody);
            mailMessage.IsBodyHtml = true;

            using var smtpClient = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(username, password),
                EnableSsl = enableSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}
