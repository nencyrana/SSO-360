using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Reception.UnLockRecord
{
    public class UnLockRecordCommand : IRequest<Result>
    {
        public string LockType { get; set; }
        public string? Identifiant { get; set; }
    }
}
