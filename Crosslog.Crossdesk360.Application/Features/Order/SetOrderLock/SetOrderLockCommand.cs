using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.SetOrderLock
{
    public class SetOrderLockCommand : IRequest<Result>
    {
        public string LockCode { get; set; }
        public string OrderNumber { get; set; }
    }
}
