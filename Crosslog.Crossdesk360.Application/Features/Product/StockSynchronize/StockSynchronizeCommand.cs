using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Product.StockSynchronize
{
    public class StockSynchronizeCommand : IRequest<Result>
    {
        public string SaleName { get; set; }
    }
}
