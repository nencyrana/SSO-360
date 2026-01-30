using Crosslog.Crossdesk360.Application.Features.Reception.GetCommandeFournisseurList;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.CancelSupplierOrder;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.CloseSupplierOrder;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.CreatedSupplierOrder;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplieOrderStorage;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrderDetail;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrderLines;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrderMovements;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrders;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.SupplierOrderState;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.UpdateSupplierOrder;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using static Crosslog.Crossdesk360.Domain.RequestModels.SupplierOrderRequests;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface ISupplierOrderService
    {
        Task<List<GetSupplierOrdersResult>> GetSupplerOrdersAsync(GetSupplierOrdersQuery query, CancellationToken token);
        Task<GetSupplierOrdersResult> GetSupplierOrderDetailAsync(SupplierOrderDetailQuery query, CancellationToken token);
        Task<List<GetSupplierOrderLinesResult>> GetSupplierOrderLinesAsync(GetSupplierOrderLinesQuery query, CancellationToken token);
        Task<List<GetSupplierOrderMovementsResult>> GetSupplierOrderMovementsAsync(GetSupplierOrderMovementsQuery query, CancellationToken token);
        Task<List<GetSupplierOrderStorageResult>> GetSupplierOrderStorageAsync(GetSupplierOrderStorageQuery query, CancellationToken token);
        Task<bool> CloseSupplierOrderAsync(CloseSupplierOrderQuery command, CancellationToken token);
        Task<bool> CancelSupplierOrderAsync(CancelSupplierOrderQuery query, CancellationToken token);
        Task<Result> CreateSupplierOrderAsync(CreateSupplierOrderCommand command, CancellationToken token);
        Task<bool> UpdateSupplierOrderAsync(UpdateSupplierOrderCommand command, CancellationToken token);
        Task<List<SupplierOrderStateResult>> GetSupplierOrderStateAsync(CancellationToken token);
        Task<DateTime?> GetSupplierOrderArrivalDateAsync(int customerId, string supplierOrderNumber, CancellationToken cancellationToken);
        Task UpdateSupplierOrderArrivalDateAsync(int customerId, string supplierOrderNumber, DateTime supplierArrivalRetailDate, CancellationToken cancellationToken);
        Task<List<LigneCommandeFournisseurEntity>> GetSupplierOrderRetailAsync(int customerId, string supplierOrderNumber, CancellationToken cancellationToken);
        Task ValidateSupplierOrderRetailQuantityAsync(int customerId, string supplierOrderNumber, string productCode, int quantity, CancellationToken cancellationToken);
        Task UpdateCommandeFournisseurStateAsync(int customerId, string supplierOrderNumber, string state, CancellationToken cancellationToken, bool saveChanges = true);
        Task UpdateCommandeFournisseurOrderingGroupNumberAsync(int customerId, string supplierOrderNumber, int orderingGroupNumber, CancellationToken cancellationToken);
        Task CreateSupplierOrderEventAsync(SupplierOrderEventRequest request, CancellationToken token, bool saveChanges = true);
        Task<List<ReceptionResults.CommandeFournisseurResult>> GetSupplierOrdersListAsync(int customerId, GetCommandeFournisseurListCommand commandeFournisseurRechercheResult, CancellationToken cancellationToken);
        Task<List<LigneCommandeFournisseurEntity>> GetSupplierOrdersRetailsAsync(int customerId, string productCode, string productLabel, string supplierOrderNumber, CancellationToken cancellationToken);
        Task<bool> SupplierOrderIsInitializedAsync(int customerId, string supplierOrderNumber, CancellationToken cancellationToken = default);
    }
}
