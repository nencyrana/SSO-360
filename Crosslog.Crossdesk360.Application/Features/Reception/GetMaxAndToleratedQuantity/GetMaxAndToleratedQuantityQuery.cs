using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Reception.GetMaxAndToleratedQuantity
{
    public class GetMaxAndToleratedQuantityQuery: IRequest<Result>
    {
        public int Ordered { get; set; }
        public int Current { get; set; }
    }
}
