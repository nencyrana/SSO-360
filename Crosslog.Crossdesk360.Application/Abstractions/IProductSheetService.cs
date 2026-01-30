using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.GetProductSheetDDL;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleEmplacementCibleTextChanged;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleEmplacementSourceTextChange;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleEmplacementTextChange;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleLotTextChangeProductVerify;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleProductTextChange;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.ProductCodeTextChangeProductVerify;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.TerminateSortingVerification;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Domain.Models;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IProductSheetService
    {
        Task<ProductSheetDDLResponse> ProductSheetDDLAsync(CancellationToken cancellationToken);
        
        Task<ProductTextChangeResponse> handleProductTextChangeAsync(string productCode, bool historique, CancellationToken cancellationToken);
        
        Task<EmplacementTextChangeResponse> HandleEmplacementTextChangeAsync(string locationText, string productCode, CancellationToken cancellationToken = default);
        
        Task<int> AddQuantiteRebusAsync(string productCode, string location, int quantity, CancellationToken cancellationToken=default);
        
        Task<int> RemoveQuantiteRebusAsync(string productCode, string location, int quantity, CancellationToken cancellationToken=default);
        
        Task DestructQuantiteRebusAsync(string productCode, string location, int quantity, CancellationToken cancellationToken=default);
        
        Task<HandleEmplacementSourceTextChangeResponse> HandleEmplacementSourceTextChangeAsync(string locationText, string productCode, CancellationToken cancellationToken=default);
        
        Task<HandleEmplacementCibleTextChangedResponse> HandleEmplacementCibleTextChanged(HandleEmplacementCibleTextChangedCommand handleEmplacementCibleTextChangedCommand, CancellationToken cancellationToken);
        
        Task<string> GetVerificationGroupForProductAsync(string productCode, CancellationToken cancellationToken = default);
        
        Task<ProductCodeTextChangeProductVerifyResponse> ProductCodeTextChangeProductVerifyAsync(string productCode, CancellationToken cancellationToken);
        
        Task<List<StockVerificationResult>> GetStockVerificationListAsync(int groupNumber, CancellationToken cancellationToken = default);
        
        Task<List<StockVerificationResult>> ValidateProductVerification(
            List<StockVerificationResult> stockVerificationResult,
            string productCodeText,
            string locationText,
            int quantityVariant,
            int productVariantId,
            int quantityText,
            string lotText,
            string dateText,
            CancellationToken cancellationToken = default);

        Task TerminateSortingVerificationAsync(int groupNumber, string comment,CancellationToken cancellationToken = default);

        Task<LocationProductVerifyResponse> HandleLocationTextChangeProductVerifyAsync(int groupNumber,
            string locationText, string productCodeText, CancellationToken ctx);

        Task<HandleLotTextChangeProductVerifyResponse> HandleLotTextChangeProductVerifyAsync(string lotText, string? dateLotText, string productCode, CancellationToken ctx);

        Task<List<ItemListResult>> GetCustomersForWarehouse(int warehouseId, CancellationToken cancellationToken = default);
        
        Task<List<StockVerificationResult>> GetVerificationGroupAsync(int selectedWarhehouseId, int selectedCustomerId, CancellationToken cancellationToken = default);
        
        Task UpdateProductForProductSheet(ProductResult productResult, CancellationToken cancellationToken = default);

        Task<List<StockVerificationResult>> IsProductOpenAsync(int groupNumber, CancellationToken cancellationToken);

        Task<string> UpdateProductLotAsync(int productLotId, string productLotCode, DateTime productLotDate, CancellationToken cancellationToken = default);

        Task<StandardListResult> GetProductLotRetailAsync(int productLotId, CancellationToken cancellationToken = default);

        Task OpenFreeLocationGlobalAsync(int? locationId, bool saveChanges, CancellationToken cancellationToken);

        Task DeleteBurstAsync(int customerId, bool saveChanges = true, CancellationToken cancellationToken=default);
        
        Task DeleteBurstGlobalAsync(int customerId, string orderNumber, bool saveChanges = true, CancellationToken cancellationToken = default);
        Task<Location> GetLocationGlobalQuantityAsync(int? locationId, CancellationToken cancellationToken = default);
        Task<int> GetProductQuantityAsync(int customerId, string productCode, CancellationToken cancellationToken = default);
        Task UpdateProductPackageCodeAsync(int customerId, string productCode, string packageCode, bool saveChanges, CancellationToken cancellationToken = default);
    }
}
