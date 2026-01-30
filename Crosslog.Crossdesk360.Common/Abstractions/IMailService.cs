using Crosslog.Crossdesk360.Common.Shared;

namespace Crosslog.Crossdesk360.Common.Abstractions
{
    public interface IMailService
    {
        Task<Result> SendEmailAsync(MailRequest mailRequest);
    }


}
