using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Toolbar.GlobalOrderSearch;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels.PreparationAutoRequestModels;
using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IToolsService
    {
        Task<Tuple<string, string>> HaveLockRecordAsync(HaveLockRecordRequest request, CancellationToken cancellationToken = default);
        Task<string> GetProductCodeAsync(int customerId, string productCode, CancellationToken cancellationToken = default);
        Task<List<Product>> GetProductionInformationByCodeAsync(int customerId, string productCode, CancellationToken cancellationToken = default);
        Task<List<string>> GetProductCodesAsync(List<Product> productsInformations, CancellationToken cancellationToken = default);
        Task CreateLogAsync(
            int customerId,
            int type,
            int action,
            string entityCode,
            int state,
            string message,
            string entityXml,
            string login);

        Task<Trace?> GetTheLastTraceByInformationsAsync(Trace trace, CancellationToken ctx = default);
        Task<ProductResult> GetProductInformationAsync(int customerId, string productCode, CancellationToken cancellationToken = default);
        Task<RecordLock?> GetLockRecordAsync(int customerId, string lockType, string? identifiant, string login = "¤NoUser¤", CancellationToken cancellationToken = default);
        Task<MappingImportResult?> GetMappingAsync(int mappingImportId, CancellationToken ctx = default);
        Task<List<MappingImportRetailResult>> GetMappingRetailAsync(int mappingImportId, CancellationToken ctx = default);
        Task<List<MappingImportCarrierResult>> GetMappingCarrierAsync(int customerId, int mappingImportId, CancellationToken ctx = default);
        Task<int> GetCounterAsync(int? warehouseId, int? customerId, string code, bool increment, CancellationToken cancellationToken = default);
        Task<string> GetMailAddressAsync(string login, CancellationToken cancellationToken);
        Task<List<int>> GetCustomersIdOfWarehouseAsync(int warehouseId, bool internalCustomers, int? customerGroupId = null, CancellationToken cancellationToken = default);
        Task<int?> GetInvoiceNumberAsync(int customerId, string reprintDocumentsName, CancellationToken cancellationToken);
        Task<string?> GetOrderNatureForPrinterDocumentsAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default);
        Task<List<string>> GetOrderPackNumbersAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default);
        Task<List<GlobalOrderSearchResult>> GlobalOrderSearchAsync(GlobalOrderSearchQuery request, CancellationToken cancellationToken);
        Task<string> ReadLotDateAsync(int customerId, string lotDate, CancellationToken cancellationToken);
        Task<string?> GetProductTypeAsync(int customerId, string productCode, CancellationToken cancellationToken);
        Task UnLockRecordAsync(int customerId, string lockType, string? identifiant, CancellationToken cancellationToken);
        Task<ReadLotCodeResult> ReadLotCodeAsync(int customerId, string lotCode, string lotDate, CancellationToken cancellationToken);
        Task<string> ReadProductCodeAsync(int customerId, string productCode, CancellationToken ctx = default);
        Task<string> GetPackagingInstructionAsync(int customerId, int presentPackageType, CancellationToken cancellationToken);
        Task<PackagingInstruction?> IsThereAPackagingInstructionForProductInOrderAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default);
    }
}

