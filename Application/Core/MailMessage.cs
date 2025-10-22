using Microsoft.AspNetCore.Http;

namespace Application.Core
{
    public class MailMessage
    {
        public IEnumerable<MailBox> To { get; set; }
        public IEnumerable<MailBox> CC { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public IFormFileCollection Attachments { get; set; }
    }

    public class MailBox
    {
        public string Name { get; set; }
        public string Mail { get; set; }
    }
}
