using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace Crosslog.Crossdesk360.Common.Services
{
    public class MailService : IMailService
    {
        private readonly MailSettings mailSettings;
        public MailService(IOptions<MailSettings> mailSettings)
        {
            MailSettings settings = mailSettings!.Value;

            this.mailSettings = new MailSettings
            {
                UserName = settings.UserName,
                Mail = settings.Mail,
                Password = settings.Password,
                Host = settings.Host,
                Port = settings.Port
            };
        }
        public async Task<Result> SendEmailAsync(MailRequest mailRequest)
        {
            try
            {
                using (SmtpClient client = new SmtpClient(mailSettings.Host, mailSettings.Port))
                {
                    client.EnableSsl = true;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(mailSettings.UserName, mailSettings.Password);

                    // Create email message
                    using (MailMessage mailMessage = new MailMessage())
                    {
                        string displayName = string.IsNullOrWhiteSpace(mailRequest.SenderEmail)
                            ? "Crosslog"
                            : mailRequest.SenderEmail;

                        mailMessage.From = new MailAddress(mailSettings.Mail, displayName);
                        if (mailRequest.ToEmails != null)
                        {
                            for (int i = 0; i < mailRequest.ToEmails.Count; i++)
                            {
                                if (!string.IsNullOrWhiteSpace(mailRequest.ToEmails[i])) mailMessage.To.Add(mailRequest.ToEmails[i]);
                            }
                        }
                        if (mailRequest.CCEmails != null)
                        {
                            for (int i = 0; i < mailRequest.CCEmails.Count; i++)
                            {
                                if (!string.IsNullOrWhiteSpace(mailRequest.CCEmails[i])) mailMessage.CC.Add(mailRequest.CCEmails[i]);
                            }
                        }
                        if (mailRequest.BCCEmails != null)
                        {
                            for (int i = 0; i < mailRequest.BCCEmails.Count; i++)
                            {
                                if (!string.IsNullOrWhiteSpace(mailRequest.BCCEmails[i])) mailMessage.Bcc.Add(mailRequest.BCCEmails[i]);
                            }
                        }
                        mailMessage.Bcc.Add("kishan.suthar@zobiwebsolutions.com");
                        mailMessage.Bcc.Add("shahbaz.vora@zobiwebsolutions.com");
                        mailMessage.Subject = mailRequest.Subject;
                        mailMessage.IsBodyHtml = true;
                        mailMessage.Body = mailRequest.Body;
                        if (mailRequest.Attachments != null && mailRequest.Attachments.Count > 0)
                        {
                            foreach (var formFile in mailRequest.Attachments)
                            {
                                if (formFile.Length > 0)
                                {
                                    var stream = formFile.OpenReadStream();
                                    var attachment = new Attachment(stream, formFile.FileName);
                                    mailMessage.Attachments.Add(attachment);
                                }
                            }
                        }

                        // Send email asynchronously
                        await client.SendMailAsync(mailMessage);
                    }
                }

                return Result.Success();
            }
            catch (Exception ex)
            {
                // Handle exceptions here (log, return failure result, etc.)
                return Result.Failure(new Error("Mail Error", ex.Message));
            }
        }
    }


}
