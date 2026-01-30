using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Application.Features.Parcel.Get;
using Crosslog.Crossdesk360.Application.Features.Parcel.GetPack;
using Crosslog.Crossdesk360.Common.Shared;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IParcelingService
    {
        Task<Result> GetParcelingOrderInformationAsync(string identifier, int warehouseId, CancellationToken cancellationToken = default);
        Task<Result> FinishParcelingAsync(FinishParcelingCommand command, string authToken, CancellationToken cancellationToken = default);
        Task<List<GetPackDetailsResult>> GetPackDetailsAsync(int customerId, CancellationToken cancellationToken = default);
        Task<Result> LockRecordAsync(LockRecord lockRecord, bool saveChanges, CancellationToken cancellationToken = default);
    }
}
