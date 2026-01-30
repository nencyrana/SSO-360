using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Preparation.DeclarePacks;
using Crosslog.Crossdesk360.Application.Features.Preparation.GetColisageOrdersComposition;
using Crosslog.Crossdesk360.Application.Features.Preparation.GetLatestBursts;
using Crosslog.Crossdesk360.Application.Features.Preparation.GetOrderPrinterDocuments;
using Crosslog.Crossdesk360.Application.Features.Preparation.LoadRafaleContent;
using Crosslog.Crossdesk360.Application.Features.Preparation.ReprintOrderDocuments;
using Crosslog.Crossdesk360.Application.Features.Preparation.ReprintRafale;
using Crosslog.Crossdesk360.Application.Features.Preparation.ReprintTruck;
using Crosslog.Crossdesk360.Common.Shared;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IPreparationService
    {
        Task<Result> DeclarePacksAsync(DeclarePacksCommand command, CancellationToken cancellationToken);
        Task<LoadRafaleContentResult> LoadRafaleContentAsync(LoadRafaleContentQuery query, CancellationToken cancellationToken);
        Task<ReprintOrderDocumentsResult> ReprintOrderDocumentsAsync(ReprintOrderDocumentsCommand command, CancellationToken cancellationToken);
        Task<Result> ReprintTruckAsync(ReprintTruckQuery query, CancellationToken cancellationToken);
        Task<string> TestPrinterAsync(CancellationToken cancellationToken = default);
        Task<List<GetColisageOrdersCompositionResult>> GetColisageOrdersCompositionAsync(CancellationToken cancellationToken = default);
        Task<List<ItemListResult>> GetUndeclaredPacksAsync(CancellationToken cancellationToken = default);
        Task<List<GetLatestBurstsResult>> GetLatestBurstsAsync(CancellationToken cancellationToken = default);
        Task<List<StandardListResult>> GetLatestCN23Async(CancellationToken cancellationToken = default);
		 Task<GetOrderPrinterDocumentsResult> GetOrderPrinterDocumentsAsync(GetOrderPrinterDocumentsQuery query,CancellationToken cancellationToken = default);
        Task<Result> ReprintRafaleAsync(ReprintRafaleCommand command, CancellationToken cancellationToken);
        Task<bool> IsPickingStartedAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default);


    }
}
