using Application.Abstraction;
using Application.Core;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Infrastructure.Mail
{
    public class MailService : IMailService
    {
        private readonly MailConfiguration _config;

        public MailService(MailConfiguration config)
        {
            _config = config;
        }

        public void SendEmail(MailMessage message)
        {
            var emailMessage = CreateEmailMessage(message);

            Send(emailMessage);
        }

        public async Task SendEmailAsync(MailMessage message)
        {
            var emailMessage = CreateEmailMessage(message);

            await SendAsync(emailMessage);
        }

        private MimeMessage CreateEmailMessage(MailMessage message)
        {
            var to = new List<MailboxAddress>();
            to.AddRange(message.To.Select(x => new MailboxAddress(x.Name, x.Mail)));

            var msg = new MimeMessage();
            msg.From.Add(new MailboxAddress("email", _config.From));
            msg.To.AddRange(to);
            msg.Subject = message.Subject;

            if (message.CC != null && message.CC.Any())
            {
                var cc = new List<MailboxAddress>();
                cc.AddRange(message.CC.Select(x => new MailboxAddress(x.Name, x.Mail)));
                msg.Cc.AddRange(cc);
            }

            var bodyBuilder = new BodyBuilder { HtmlBody = message.Body };

            if (message.Attachments != null && message.Attachments.Any())
            {
                byte[] fileBytes;

                foreach (var attachment in message.Attachments)
                {
                    using (var ms = new MemoryStream())
                    {
                        attachment.CopyTo(ms);
                        fileBytes = ms.ToArray();
                    }

                    bodyBuilder.Attachments.Add(attachment.FileName, fileBytes, ContentType.Parse(attachment.ContentType));
                }
            }

            msg.Body = bodyBuilder.ToMessageBody();

            return msg;
        }

        private void Send(MimeMessage mailMessage)
        {
            using var client = new SmtpClient();

            try
            {
                client.Connect(_config.SmtpServer, _config.Port, true);
               
                client.AuthenticationMechanisms.Remove("XOAUTH2");
               
                client.Authenticate(_config.UserName, _config.Password);
                
                client.Send(mailMessage);
            }
            catch
            {
                throw;
            }
            finally
            {
                client.Disconnect(true);

                client.Dispose();
            }
        }

        private async Task SendAsync(MimeMessage mailMessage)
        {
            using var client = new SmtpClient();

            try
            {
                await client.ConnectAsync(_config.SmtpServer, _config.Port,SecureSocketOptions.StartTls);
               
                client.AuthenticationMechanisms.Remove("XOAUTH2");
                
                await client.AuthenticateAsync(_config.UserName, _config.Password);
              
                await client.SendAsync(mailMessage);
            }
            catch
            {
                throw;
            }
            finally
            {
                await client.DisconnectAsync(true);

                client.Dispose();
            }
        }



    }
}
