using Crosslog.Crossdesk360.Common.Shared;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IMessageService
    {
        Task<Error> GetErrorMessage(Error error, CancellationToken cancellationToken = default);
        Task<string> GetLocalizedMessageAsync(MessageResult messageResult, CancellationToken cancellationToken = default);
        Task<Error> NotFoundAsync(string fieldName, CancellationToken ctx);
    }
}
