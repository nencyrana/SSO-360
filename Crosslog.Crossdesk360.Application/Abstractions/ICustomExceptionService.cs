using Crosslog.Crossdesk360.Common.Shared;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface ICustomExceptionService
    {
        Task<CustomException> ThrowCustomExceptionAsync(Error customError,
            Dictionary<string, string>? keyValues,
            CancellationToken cancellationToken = default);
        Task<CustomException> ThrowCustomExceptionAsync(Error customError,
            CancellationToken cancellationToken = default);
    }
}
