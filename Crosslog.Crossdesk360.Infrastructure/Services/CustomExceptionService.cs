using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Infrastructure.Utilities;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class CustomExceptionService(IMessageService messageService) : ICustomExceptionService
    {
        public async Task<CustomException> ThrowCustomExceptionAsync(Error customError,
            Dictionary<string, string>? keyValues,
            CancellationToken cancellationToken = default)
        {
            return await CreateExceptionAsync(customError, keyValues, cancellationToken);
        }

        public async Task<CustomException> ThrowCustomExceptionAsync(Error customError,
            CancellationToken cancellationToken = default)
        {
            return await CreateExceptionAsync(customError, null, cancellationToken);
        }

        private async Task<CustomException> CreateExceptionAsync(Error customError,
            Dictionary<string, string>? keyValues = null,
            CancellationToken cancellationToken = default)
        {
            var errorMessage = await messageService.GetErrorMessage(customError, cancellationToken);
            return CustomExceptionHelper.ThrowException(errorMessage, keyValues);
        }
    }
}
