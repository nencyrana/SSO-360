using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.CreateEnsemble;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.DecreaseQuantity;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GenerateCustomerReturn;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetCustomerOrder;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetOrderReturnsForCustomer;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.UpdateOrderReturn;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.ValidateOrderReturn;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.ValidateRetour;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;
using static Crosslog.Crossdesk360.Domain.RequestModels.ReturnRequests;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IReturnService
    {
        Task<Result> GetOrderReturnAsync(string returnNumber, int customerId, CancellationToken cancellationToken = default);
        Task<IEnumerable<RetourRechercheResult>> GetCustomerOrderAsync(GetCustomerOrderQuery query, int customerId, CancellationToken cancellationToken = default);
        Task<IEnumerable<OrderReturnMotiveResult>> GetOrderReturnMotiveAsync(int customerId, bool getMotiveActive = false, CancellationToken cancellationToken = default);
        Task<IEnumerable<OrderReturnProductQualityResult>> GetOrderReturnQualityAsync(int customerId, CancellationToken cancellationToken = default);
        Task<bool> UpdateOrderReturnAsync(UpdateOrderReturnCommand command, CancellationToken cancellationToken = default);
        Task<string> GenerateCustomerReturnAsync(GenerateCustomerReturnCommand command, CancellationToken cancellationToken = default);
        Task<Result> ValidateOrderReturnAsync(ValidateOrderReturnCommand command, CancellationToken cancellationToken = default);
        Task<bool> DecreaseQuantityAsync(DecreaseQuantityCommand command, CancellationToken cancellationToken = default);
        Task<string> CreateEnsembleAsync(CreateEnsembleCommand command, CancellationToken cancellationToken = default);
        Task CreateEnsembleAsync(OrderingGroupEntity orderingGroupEntity, CancellationToken cancellationToken, bool saveChanges = true);
        Task<Result> ValidateRetourAsync(ValidateRetourCommand command, CancellationToken cancellationToken = default);
        Task<string> GetCustomerCodeByIdAsync(int customerId);
        Task<ProductEntity?> ToolsGetProductRetailAsync(int customerId, string productCode, CancellationToken cancellationToken = default);
        Task<List<GetOrdersResult.OrderLineResult>> GetOrderRetailsAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default);
        Task<Order?> GetOrderForReturnByOrderReferenceAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default);
        Task<Result> CreateCustomerReturnAsync(OrderReturnResult orderReturnResult, int customerId, string login, CancellationToken cancellationToken = default);
        Task<List<OrderReturnResult>> GetOrderReturnsForCustomerAsync(GetOrderReturnsForCustomerQuery query, CancellationToken cancellationToken);
        Task<StandardListResult[]> GetRetourMotifAsync(bool getMotiveActive, CancellationToken cancellationToken = default);
        Task DeleteRetourAsync(int orderReturnId, CancellationToken cancellationToken = default);
        Task UpdateCustomerReturnAsync(OrderReturnResult orderReturnResult, string login, CancellationToken cancellationToken = default);
        Task ReopenCustomerReturnAsync(string returnNumber, string login, CancellationToken cancellationToken = default);
        Task<byte[]> DownloadInvoiceReturnAsync(string returnNumber, string orderNumber, CancellationToken cancellationToken = default);
        Task<List<LocationMobileResult>> GetLocationsForProductCodeAsync(int customerId, string productCode, bool exceptRebus, bool customsDeclarationOnly, CancellationToken cancellationToken = default);
        Task<int> ToolsCreateStockVerificationAsync(StockVerificationResult stockVerificationResult, bool forceCreate, string login, int origin, CancellationToken cancellationToken = default);
        Task CreateStockVerificationAsync(int customerId, string productCode, int type, int groupNumber, string login, int origin, CancellationToken cancellationToken = default);
        Task<bool> UpdateProductQuantityReceiptAsync(int customerId, string productCode, int quantityPicking, int quantityReserve, int quantityRebut, int quantityTransfert, CancellationToken cancellationToken, bool saveChanegs = true);
        Task UpdateProductLotQuantityReceiptAsync(string productCode, string productLotCode, int customerId, int quantityPicking, int quantityReserve, int quantityRebut, int quantityTransfert, CancellationToken cancellationToken = default);
        Task<Result> CreateSortingVerificationForProductCodeAsync(string productCode, int type, int origin, CancellationToken cancellationToken = default);
        Task CreateProductLotsAsync(List<ProductLot> addProductLots, CancellationToken cancellationToken, bool saveChanges = true);
        Task<string> GetNewGroupNumberAsync(GetNewGroupNumberRequest request, LigneCommandeFournisseurEntity currentLigneCommandeFournisseur, CancellationToken cancellationToken);
        Task<bool> UpdateEnsembleAsync(OrderingGroupEntity orderingGroupEntity, CancellationToken cancellationToken, bool saveChanges = true);
    }
}
