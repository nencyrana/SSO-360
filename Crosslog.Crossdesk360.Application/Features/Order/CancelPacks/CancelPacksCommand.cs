using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.CancelPacks
{
    public class CancelPacksCommand : IRequest<Result>
    {
        public string OrderNumber { get; set; }
    }
}
