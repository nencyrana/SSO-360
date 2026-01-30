using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductAssortment;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductBillingType;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductCategory;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductLocationType;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductStockRatio;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IProductCategoriesService
    {
        Task<List<StandardListResult>> GetProductCategoriesAsync(CancellationToken cancellationToken);
        Task<List<ProductAssortment>> GetProductAssortmentAsync(CancellationToken cancellationToken);
        Task<List<StandardListResult>> GetProductLocationTypesAsync(CancellationToken cancellationToken);
        Task<List<ItemListResult>> GetProductBillingTypesAsync(CancellationToken cancellationToken);
        Task<List<ProductVariantResult>> GetProductVariantAsync(string productCode, CancellationToken cancellationToken);
        Task UpdateProductCategoryAsync(UpdateProductCategoryCommand command, CancellationToken cancellationToken);
        Task UpdateProductLocationTypesAsync(UpdateProductLocationTypeCommand command, CancellationToken cancellationToken);
        Task UpdateProductBillingTypeAsync(UpdateProductBillingTypeCommand command, CancellationToken cancellationToken);
        Task UpdateProductStockRatioAsync(UpdateProductStockRatioCommand command, CancellationToken cancellationToken);
        Task<string> UpdateProductAssortmentAsync(UpdateProductAssortmentCommand command, CancellationToken cancellationToken);
        Task UpdateProductWeightAsync(int customerId, string productCode, decimal productWeight, CancellationToken cancellationToken);
    }
}
