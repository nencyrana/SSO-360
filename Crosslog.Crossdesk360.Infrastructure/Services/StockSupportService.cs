using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Crosslog.Crossdesk360.Infrastructure.Utilities;
using Crosslog.Crossdesk360.Resources.Resources;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class StockSupportService(IGlobalCustomerRepository repository,
        IPrinterService printerService,
        IProductService productService,
        ICustomExceptionService customExceptionService,
        IGlobalCustomerService globalCustomerService) : IStockSupportService
    {
        public async Task<List<StockSupport>> CreateStockSupportsAsync(IReadOnlyList<StockSupport> stockSupports, PrintData? printData, CancellationToken cancellationToken = default)
        {
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            foreach (StockSupport stockSupport in stockSupports)
            {
                stockSupport.StockSupportStateId = (int)Domain.Shared.StockSupportState.Created;
                stockSupport.Deleted = false;
                stockSupport.CreatedLogin = login;
                stockSupport.LastModifLogin = login;
            }
            List<StockSupport> createdStockSupports = await CreateStockSupportsAsync(stockSupports);
            if (printData?.DoPrint ?? false)
            {
                await PrintStockSupportsLabels(createdStockSupports, printData);
            }
            return createdStockSupports;
        }

        private async Task<List<StockSupport>> CreateStockSupportsAsync(IReadOnlyList<StockSupport> stockSupports)
        {
            string valuesClause = string.Join(",", stockSupports.Select(x =>
        $"({x.StockSupportTypeId}, {x.StockSupportStateId}, '{SqlQueryTools.EscapeString(x.CreatedLogin!)}', {(x.Deleted ? 1 : 0)}, '{SqlQueryTools.EscapeString(x.LastModifLogin!)}')"));

            string fullQuery = string.Format(null, CompositeFormat.Parse(OrderQueries.SQL_STOCK_SUPPORT_CREATE), valuesClause);

            IQueryable<StockSupport> query = repository.GetSqlQuery<StockSupport>(fullQuery);
            return await query.ToListAsync();
        }

        private async Task<List<StockSupportType>> GetStockSupportTypesAsync(CancellationToken ctx = default)
        => await repository
                .GetQuery<StockSupportType>()
                .AsNoTracking()
                .ToListAsync(ctx);

        public async Task<StockSupportType?> GetTheTypeOfAStockSupportAsync(int stockSupportTypeId)
        {
            List<StockSupportType> allStockSupportTypes = await GetStockSupportTypesAsync();
            return allStockSupportTypes.FirstOrDefault(x => x.StockSupportTypeId == stockSupportTypeId);
        }

        public async Task SetStockSupportStateAsync(StockSupport updatedStockSupport, CancellationToken cancellationToken = default)
        {
            StockSupport? stockSupport = await repository.GetQuery<StockSupport>()
                .FirstOrDefaultAsync(x => x.StockSupportId == updatedStockSupport.StockSupportId, cancellationToken);

            if (stockSupport == null)
                return;

            if (stockSupport.StockSupportStateId != updatedStockSupport?.StockSupportStateId)
            {
                string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
                stockSupport.StockSupportStateId = updatedStockSupport!.StockSupportStateId;
                stockSupport.LastModifLogin = login;
                stockSupport.LastModifDate = DateTime.Now;

                await repository.UpdateAsync(stockSupport, saveChanges: true, cancellationToken);
            }
        }

        private async Task PrintStockSupportsLabels(List<StockSupport> createdStockSupports, PrintData printData)
        {
            foreach (StockSupport createdStockSupport in createdStockSupports)
            {
                string content = PrinterResourceZpl.StockSupportLabel;
                StockSupportType? stockSupportType = await GetTheTypeOfAStockSupportAsync(createdStockSupport.StockSupportTypeId);
                Dictionary<string, string> values = new Dictionary<string, string>
                {
                    { "$StockSupportId",  stockSupportType?.TypePrefixCode + createdStockSupport.StockSupportId.ToString(CultureInfo.InvariantCulture).PadLeft(7, '0')},
                    { "$StockSupportType", ToolsHelper.TextToHexForZpl(stockSupportType?.ShortTypeName!) },
                    { "$CreationDate",  DateTime.Now.ToString("dd/MM/yyy", CultureInfo.InvariantCulture)}
                };

                await printerService.PrintDocumentAsync(printData.PrinterUrl, printData.PrinterName, content, values, 1);
            }
        }

        public async Task<int> CreateOrUpdateQuantityStockSupportProductAsync(StockSupportProduct stockSupportProduct, CancellationToken cancellationToken = default)
        {
            await ManageUniqueIdentifierStockSupportProductAsync(stockSupportProduct, cancellationToken);
            StockSupportProduct? existingStockSupportProduct = await GetStockSupportProductAsync(stockSupportProduct, true, cancellationToken);
            if (existingStockSupportProduct != null)
            {
                if (existingStockSupportProduct.ProductLotId != stockSupportProduct.ProductLotId)
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BundleAlreadyPresent, cancellationToken);

                int stocSupportProductId = await ManageUpdateExistingStockSupportProductQuantityAsync(stockSupportProduct, existingStockSupportProduct, cancellationToken);
                return stocSupportProductId;
            }
            else return await ManageInsertNewStockSupportProductAsync(stockSupportProduct, cancellationToken);
        }

        private async Task<int> ManageInsertNewStockSupportProductAsync(StockSupportProduct stockSupportProduct, CancellationToken cancellationToken = default)
        {
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            stockSupportProduct.CreatedLogin = login;
            stockSupportProduct.LastModifLogin = login;

            await repository.AddAsync(stockSupportProduct, saveChanges: true, cancellationToken);
            return stockSupportProduct.StockSupportProductId;
        }

        private async Task<int> ManageUpdateExistingStockSupportProductQuantityAsync(StockSupportProduct stockSupportProduct, StockSupportProduct existingStockSupportProduct, CancellationToken cancellationToken = default)
        {
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            stockSupportProduct.LastModifLogin = login;
            stockSupportProduct.StockSupportProductId = existingStockSupportProduct.StockSupportProductId;
            stockSupportProduct.Quantity += existingStockSupportProduct.Quantity;

            if (stockSupportProduct.Quantity < 0)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.QuantityCannotBeNegative, cancellationToken);

            await repository.UpdateAsync(stockSupportProduct, saveChanges: true, cancellationToken);
            return stockSupportProduct.StockSupportProductId;
        }

        private async Task ManageUniqueIdentifierStockSupportProductAsync(StockSupportProduct stockSupportProduct, CancellationToken cancellationToken = default)
        {
            StockSupport? stocksupport = await GetStockSupportAsync(stockSupportProduct.StockSupportId, cancellationToken: cancellationToken);

            if (stocksupport == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.StockSupportNotFound, cancellationToken);

            switch (stocksupport!.StockSupportTypeId)
            {
                case (int)Domain.Shared.StockSupportType.RamasseMono:
                    Product product = await productService.GetProductByIdAsync(stockSupportProduct.ProductId);
                    stockSupportProduct.UniqueIdentifier = $"S={stocksupport.StockSupportId}¤P={product.ProductCode}";
                    break;
                default:
                    stockSupportProduct.UniqueIdentifier = null;
                    break;
            }
        }

        private async Task<StockSupport?> GetStockSupportAsync(int stockSupportId, bool validateAndThrowException = true, CancellationToken cancellationToken = default)
        {
            StockSupport? stockSupport = await repository.GetQuery<StockSupport>()
                .FirstOrDefaultAsync(x => x.StockSupportId == stockSupportId, cancellationToken: cancellationToken);

            if (stockSupport != null && validateAndThrowException && stockSupport.Deleted)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.StorageMediaDeleted, cancellationToken);

            return stockSupport;
        }

        public async Task<StockSupportProduct?> GetStockSupportProductAsync(StockSupportProduct stockSupportProduct, bool exclusiveRead = false, CancellationToken cancellationToken = default)
        {
            if (stockSupportProduct == null)
                return null;

            string whereClause = stockSupportProduct.ProductLotId.HasValue
                ? " and stocksupportproduct.ProductLotId = @ProductLotId "
                : string.Empty;

            string forUpdate = exclusiveRead ? "FOR UPDATE" : string.Empty;

            string sql = string.Format(null, CompositeFormat.Parse(OrderQueries.SQL_EXISTING_STOCK_SUPPORT_PRODUCT_GET), whereClause, forUpdate);

            StockSupportProduct? result = await repository
                .GetSqlQuery<StockSupportProduct>(sql, new
                {
                    stockSupportProduct.StockSupportId,
                    stockSupportProduct.ProductId,
                    stockSupportProduct.ProductLotId
                })
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }
    }
}
