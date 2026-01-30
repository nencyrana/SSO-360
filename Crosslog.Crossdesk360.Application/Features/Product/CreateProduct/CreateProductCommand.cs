using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Product.CreateProduct
{
    public class CreateProductCommand : ProductResult, IRequest<Result>
    {
      
    }
}
