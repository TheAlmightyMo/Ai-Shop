using Ai_Shop.APIs.Settings;
using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Services.contract;
//using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Net;
using System.Net.Mail;
namespace Ai_Shop.APIs.Helpers
{
    public  class EmailService : IEmailService
    {
        //private MailSetting _options;

        //public EmailService(IOptions<MailSetting> options)
        //{
        //    _options = options.Value;
        //}
        public string SendGridSecret { get; set; }
        public EmailService(IConfiguration _config)
        {
            SendGridSecret = _config.GetValue<string>("sendGrid:secretKey");
        }
        #region Sendemail using mailkit
        //public void SendEmail(Email email)
        //{
        //    var mail = new MimeMessage
        //    {
        //        Sender = MailboxAddress.Parse(_options.Email),
        //        Subject = email.Subject,
        //    };
        //    mail.To.Add(MailboxAddress.Parse(email.To)); 
        //    var builder = new BodyBuilder();
        //    builder.TextBody = email.Body;
        //    mail.Body=builder.ToMessageBody();
        //    mail.From.Add(new MailboxAddress(_options.DisplayName,_options.Email));
        //    using var smtp = new SmtpClient();
        //    smtp.Connect(_options.Host,_options.Port,SecureSocketOptions.SslOnConnect);
        //    smtp.Authenticate(_options.Email, _options.Password);
        //    smtp.Send(mail);
        //    smtp.Disconnect(true);
        //} 
        #endregion

        public Task SendEmailAsync(Email email)
        {
            var client = new SendGridClient(SendGridSecret);
            var from = new EmailAddress("omniasabty@gmail.com", "Ai_shop");
            var to = new EmailAddress(email.To);
            var message = MailHelper.CreateSingleEmail(from, to, email.Subject, "", email.Body);
            return client.SendEmailAsync(message);
            
        }

    }
}

