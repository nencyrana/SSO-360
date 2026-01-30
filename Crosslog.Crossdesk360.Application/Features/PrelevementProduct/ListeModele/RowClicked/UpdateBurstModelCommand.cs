using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.PrelevementProduct.ListeModele.RowClicked
{
    public class UpdateBurstModelCommand : IRequest<Result>
    {
        public int BurstModelId { get; set; }
    }
}
