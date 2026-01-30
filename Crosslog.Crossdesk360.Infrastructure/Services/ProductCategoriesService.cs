using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Application.Features.Reception.GetProductAssortmentSector;
using Crosslog.Crossdesk360.Application.Features.Reception.GetProductVariant;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductAssortment;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductBillingType;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductCategory;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductLocationType;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductStockRatio;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class ProductCategoriesService(
        IGlobalCustomerRepository repository, 
        IUserContext userContext, 
        IGlobalCustomerService globalCustomerService, 
        IReceptionService receptionService,
        ICustomExceptionService customExceptionService
        ) : IProductCategoriesService
    {
        public async Task<List<StandardListResult>> GetProductCategoriesAsync(CancellationToken cancellationToken)
        {
            IEnumerable<CategoryType> categoryType = await repository.GetAllAsync<CategoryType>(cancellationToken);
            List<StandardListResult> result = categoryType
                .Select(ct => new StandardListResult
                {
                    Id = ct.Code.ToString(CultureInfo.InvariantCulture),
                    Label = ct.Name
                })
                .ToList();

            return result;
        }

        public async Task<List<ProductAssortment>> GetProductAssortmentAsync(CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            return await repository.GetQuery<ProductAssortment>()
                .Where(x => x.CustomerId == customerId)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<StandardListResult>> GetProductLocationTypesAsync(CancellationToken cancellationToken)
        {
            IEnumerable<LocationType> categoryType = await repository.GetAllAsync<LocationType>(cancellationToken);
            List<StandardListResult> result = categoryType
                .Select(ct => new StandardListResult
                {
                    Id = ct.Code.ToString(CultureInfo.InvariantCulture),
                    Label = ct.Label
                })
                .OrderBy(x => x.Label)
                .ToList();

            return result;
        }

        public async Task<List<ItemListResult>> GetProductBillingTypesAsync(CancellationToken cancellationToken)
        {
            List<ItemListResult> results = await repository.GetQuery<ProductBillingType>()
                .OrderBy(x => x.ProductBillingTypeId)
                .Select(x => new ItemListResult
                {
                    Id = x.ProductBillingTypeId.ToString(CultureInfo.InvariantCulture),
                    Label = x.Label
                })
                .ToListAsync(cancellationToken);

            return results;
        }

        public async Task<List<ProductVariantResult>> GetProductVariantAsync(string productCode, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            return await repository.GetQuery<ProductVariant>()
                .Where(pv => pv.CustomerId == customerId && pv.ProductCode == productCode)
                .Select(pv => new ProductVariantResult
                {
                    ProductVariantId = pv.ProductVariantId,
                    Code = pv.ProductVariantCode,
                    Label = pv.Label,
                    Quantity = pv.Quantity
                })
                .ToListAsync(cancellationToken);
        }

        public async Task UpdateProductCategoryAsync(UpdateProductCategoryCommand command, CancellationToken cancellationToken)
        {
            await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == userContext.CustomerId && p.ProductCode == command.ProductCode)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(p => p.CategoryTypeCode, command.ProductCategory),
                    cancellationToken);
        }

        public async Task UpdateProductLocationTypesAsync(UpdateProductLocationTypeCommand command, CancellationToken cancellationToken)
        {
            await repository.GetQuery<Product>()
             .Where(p => p.CustomerId == userContext.CustomerId && p.ProductCode == command.ProductCode)
             .ExecuteUpdateAsync(setters => setters
                 .SetProperty(p => p.DefaultLocationType, !string.IsNullOrWhiteSpace(command.ProductLocationType) ? command.ProductLocationType : null),
                 cancellationToken);
        }

        public async Task UpdateProductBillingTypeAsync(UpdateProductBillingTypeCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            var productData = await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == customerId && p.ProductCode == command.ProductCode)
                .Select(p => new { p.ProductId, p.ProductBillingTypeId })
                .FirstOrDefaultAsync(cancellationToken);

            if (productData == null)
            {
                Dictionary<string, string> errorParams = new()
                {
                    { "{0}", command.ProductCode },
                    { "{1}", customerId.ToString(CultureInfo.InvariantCulture) },
                };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductNotFoundForThisCustomer, errorParams, cancellationToken);
            }

            UserInfoResult user = await globalCustomerService.GetCurrentUserAsync(cancellationToken);

            ProductBillingTypeEvent productBillingTypeEvent = new ProductBillingTypeEvent
            {
                AuthenticationUserId = user.AuthenticationUserId,
                CreatedDate = DateTime.Now,
                ProductId = productData.ProductId,
                ProductBillingTypeIdOrigin = productData.ProductBillingTypeId,
                ProductBillingTypeIdTarget = command.ProductBillingType
            };
            await repository.AddAsync(productBillingTypeEvent, cancellationToken: cancellationToken);

            await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == customerId && p.ProductCode == command.ProductCode)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(p => p.ProductBillingTypeId, command.ProductBillingType),
                    cancellationToken);
        }

        public async Task UpdateProductStockRatioAsync(UpdateProductStockRatioCommand command, CancellationToken cancellationToken)
        {
            await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == userContext.CustomerId && p.ProductCode == command.ProductCode)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(p => p.StockRatio, command.ProductStockRatio > 0 ? command.ProductStockRatio : null),
                    cancellationToken);
        }

        public async Task<string> UpdateProductAssortmentAsync(UpdateProductAssortmentCommand command, CancellationToken cancellationToken)
        {
            await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == userContext.CustomerId && p.ProductCode == command.ProductCode)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(p => p.ProductAssortmentId, command.ProductAssortmentId),
                    cancellationToken);

            string zone = await receptionService.GetProductAssortmentSectorAsync(new GetProductAssortmentSectorQuery
            {
                ProductAssortmentId = command.ProductAssortmentId,
                Quantity = command.Quantity
            }, cancellationToken);

            return zone;
        }

        public async Task UpdateProductWeightAsync(int customerId, string productCode, decimal productWeight, CancellationToken cancellationToken)
        {
            await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == userContext.CustomerId && p.ProductCode == productCode)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(p => p.CalculatedWeight, productWeight),
                    cancellationToken);
        }
    }
}
