using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Product.AddProductBarCodes;
using Crosslog.Crossdesk360.Application.Features.Product.AddProductVariant;
using Crosslog.Crossdesk360.Application.Features.Product.DeleteProductVariant;
using Crosslog.Crossdesk360.Application.Features.Product.GetBundleContent;
using Crosslog.Crossdesk360.Application.Features.Product.GetDataForSubstitution;
using Crosslog.Crossdesk360.Application.Features.Product.GetOrdersPicking;
using Crosslog.Crossdesk360.Application.Features.Product.GetProductDropdownData;
using Crosslog.Crossdesk360.Application.Features.Product.GetProductLines;
using Crosslog.Crossdesk360.Application.Features.Product.GetProductList;
using Crosslog.Crossdesk360.Application.Features.Product.GetProductLotCode;
using Crosslog.Crossdesk360.Application.Features.Product.GetStatistics;
using Crosslog.Crossdesk360.Application.Features.Product.GetStockMovement;
using Crosslog.Crossdesk360.Application.Features.Product.GetStockMovementExport;
using Crosslog.Crossdesk360.Application.Features.Product.SubstituteProduct;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IProductService
    {
       
        int GetDangerousGoodsByProductNature(string productNature, int currentDangerousGoods);
        Task<Product> GetProductByIdAsync(int productId);
        Task<GetProductDropdownResult> GetProductDropdownDataAsync(CancellationToken ctx = default);
        Task AddProductVariantAsync(AddProductVariantCommand command, CancellationToken ctx = default);
        Task<bool> DeleteProductVariantAsync(DeleteProductVariantQuery query, CancellationToken cancellationToken = default);
        Task UpdateProductAsync(ProductResult product, bool userInterface, CancellationToken ctx = default);
        public Task ValidateIdentifiantAsync(string identifiant);
        public Task<int?> GetTvaCodeByTvaRateAsync(decimal? tvaRate, CancellationToken cancellationToken = default);
        public Task PrepareProductAsync(int customerId, ProductResult productResult, ProductResult originalProductResult, CancellationToken cancellationToken = default);
        public Task<ProductResult?> GetProductByProductCodeAsync(string productCode, int customerId, CancellationToken cancellationToken = default);
        Task<List<ProductSearchEFQueryResult>> GetProductListAsync(GetProductListQuery query, CancellationToken cancellationToken = default);
        Task<GetProductTabsInformationResult> GetProductTabsInformationAsync(GetProductTabsInformationQuery query, CancellationToken cancellationToken = default);
        Task<bool> CreateProductAsync(int customerId, ProductResult productResult, CancellationToken ctx = default);
        Task<byte[]?> GetStockMovementExportAsync(int customerId, GetStockMovementExportQuery query, CancellationToken cancellationToken);
        Task<int> StockSynchronizeAsync(Guid customerGuid, int customerId, string saleName, CancellationToken cancellationToken);
        Task<List<GetStockMovementResult>> GetStockMovementsAsync(int customerId,
            string productCode,
            CancellationToken cancellationToken);

        Task<List<DropdownResult>> GetOrdersPickingAsync(int customerId,
            GetOrdersPickingQuery request,
            CancellationToken cancellationToken);

        Task<List<GetProductStatisticsResult>> GetStatisticsAsync(int customerId,
            string productCode,
            CancellationToken cancellationToken);

        Task<List<GetProductLotsResult>> GetProductLotsAsync(int customerId,
            string productCode,
            CancellationToken cancellationToken);

        Task<List<DropdownResult>> GetProductBarCodesAsync(int customerId,
            string productCode,
            CancellationToken cancellationToken);

        Task<List<DropdownResult>> AddProductBarCodesAsync(int customerId,
            AddProductBarCodesCommand command,
            CancellationToken cancellationToken);

        Task DeleteProductBarCodeAsync(int productBarCodeId, CancellationToken cancellationToken);

        Task<GetDataForSubstitutionResult> GetDataForSubstitutionAsync(int customerId,
            string productCode,
            CancellationToken cancellationToken);

        Task<Result> SubstituteProductAsync(int customerId,
            SubstituteProductCommand command,
            CancellationToken cancellationToken);
        Task<List<ProductLineResult>> GetProductLinesAsync(string productAnyCode, CancellationToken ctx);
        Task<OrderLineResult?> GetProductByCodeAsync(string productCode, CancellationToken ctx);
        		
        Task<List<Product>> GetProductsByCodesAsync(int customerId,
            IReadOnlyList<string> productCodes,
            CancellationToken cancellationToken = default);
        Task UpdateProductReceiptQuantityAsync(int customerId, string productCode, int quantity, CancellationToken cancellationToken);
    }
}
