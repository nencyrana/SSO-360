using Crosslog.Crossdesk360.Domain.Results;
using Refit;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IWsShippingCalendarExternalApiService
    {
        [Post("/CreateShortPlanningUrl")]
        Task<ApiResponse<string>> CreateShortPlanningUrl([Body(buffered: true)] ShippingCalendarResult request);
    }
}
