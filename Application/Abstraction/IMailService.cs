using Application.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstraction
{
    public interface IMailService
    {
        void SendEmail(MailMessage message);
        Task SendEmailAsync(MailMessage message);
    }
}
