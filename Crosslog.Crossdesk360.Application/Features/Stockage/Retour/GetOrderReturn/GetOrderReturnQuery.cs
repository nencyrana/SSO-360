using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetOrderReturn
{
    public class GetOrderReturnQuery : IRequest<Result>
    {
        public string ReturnNumber { get; set; }
    }
}
