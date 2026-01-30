using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.ValidatePickupRequest
{
    public class ValidatePickupRequestCommand : IRequest<Result>
    {
        public Guid CollectTemporaryId { get; set; }
    }
}
