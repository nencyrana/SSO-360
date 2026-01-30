using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.PrelevementProduct.ListeModele.CloseBurst
{
    public class ListeModeleCloseBurstCommand : IRequest<Result>
    {
        public int BurstId { get; set; }
    }
}
