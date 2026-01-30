using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.ListeModele.PrelevementModele.GetPrelevementModeleList
{
    public class GetPrelevementModeleListQuery : IRequest<Result>
    {
        public int BurstModelId { get; set; }
    }
}
