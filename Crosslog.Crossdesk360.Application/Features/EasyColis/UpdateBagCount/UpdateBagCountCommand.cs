using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.UpdateBagCount
{
    public class UpdateBagCountCommand : IRequest<Result>
    {
        public short Quantity { get; set; }
    }
}
