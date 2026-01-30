using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Refit;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IFinishParcelingService
    {
        [Post("/Parceling/FinishParceling360")]
        Task<ApiResponse<List<FinishParcelingResult>>> FinishParcelingAsync([Body(buffered: true)] FinishParcelingCommand request, [Header("Authorization")] string bearerToken);

        [Post("/Login/Authenticate")]
        Task<ApiResponse<string>> AuthenticateAsync([Body(buffered: true)] LoginRequest request, [Header("Authorization")] string bearerToken);
    }
}

