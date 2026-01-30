using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Prelevment.CloseBurst
{
    public class CloseBurstCommand : IRequest<Result>
    {
        public int BurstId { get; set; }
    }
}
