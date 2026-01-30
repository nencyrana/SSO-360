using Microsoft.AspNetCore.Http;

namespace Crosslog.Crossdesk360.Common.Shared
{
    public class MailRequest
    {
        public List<string> ToEmails { get; set; }
        public List<string> CCEmails { get; set; }
        public List<string> BCCEmails { get; set; }
        public string? FromEmail { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public List<IFormFile> Attachments { get; set; }
        public string? SenderEmail { get; set; }
    }
}
