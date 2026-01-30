using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class HelperService : IHelperService
    {
        public async Task<Result> ReturnResultAsync(Func<Task<Result>> action,
            ILogger logger)
        {
            try
            {
                return await action();
            }
            catch (CustomException ex)
            {
                logger.LogError(ex, $"Error :- {ex.Message}");
                return Result.Failure(ClientErrors.CustomError(ex));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Error :- {ex.Message}");
                return Result.Failure(ClientErrors.InternalServerError(ex.Message));
            }
        }
    }
}
