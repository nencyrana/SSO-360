using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Refit;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IUserExternalAPIService
    {
        [Get("/api/user/get-support-users")]
        Task<ApiResponse<ApiResult<GetUsersResponse>>> GetSupportUsers();
    }
}
