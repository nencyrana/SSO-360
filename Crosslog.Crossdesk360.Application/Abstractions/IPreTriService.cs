using Crosslog.Crossdesk360.Application.Features.PreTri.ProductCodeChange;
using Crosslog.Crossdesk360.Common.Shared;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IPreTriService
    {
        Task<Result> ProductCodeChangeAsync(PreTriProductCodeChangeCommand command, CancellationToken cancellationToken);
        Task<Result> ClotureSortingAsync(CancellationToken cancellationToken);
        Task UpdateBurstStateAsync(int burstId, string state, string login, bool saveChanges, CancellationToken cancellationToken);
        Task UpdateOrderDateTrieAsync(int customerId, string orderNumber, bool saveChanges, CancellationToken cancellationToken);
    }
}
