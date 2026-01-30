using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.AddOrderLine
{
    public class GetProductsByLabelQuery : IRequest<Result>
    {
        public string SearchString { get; set; }
    }
}
