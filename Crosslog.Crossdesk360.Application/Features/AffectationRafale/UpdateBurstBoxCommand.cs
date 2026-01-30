using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.AffectationRafale
{
    public class UpdateBurstBoxCommand : IRequest<Result>
    {
        public int BurstId { get; set; }
        public string BoxNumber { get; set; }
    }
}
