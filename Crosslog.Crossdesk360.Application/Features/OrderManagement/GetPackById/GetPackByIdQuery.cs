using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.GetPackById
{
    public class GetPackByIdQuery: IRequest<Result>
    {
        public int PackId { get; set; }
    }
}
