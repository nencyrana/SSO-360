using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.PrelevementProduct.ListeModele.RafaleTextChange
{
    public class ListeModeleRafaleChangeCommand : IRequest<Result>
    {
        public int BurstId { get; set; }
    }
}
