using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.GetProductLotRetail
{
    public class GetProductLotRetailQuery : IRequest<Result>
    {        public int ProductLotId { get; set; }
    }
}
