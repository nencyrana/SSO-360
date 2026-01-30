using Crosslog.Crossdesk360.Common.Shared;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IHelperService
    {
        Task<Result> ReturnResultAsync(Func<Task<Result>> action, ILogger logger);
    }
}
