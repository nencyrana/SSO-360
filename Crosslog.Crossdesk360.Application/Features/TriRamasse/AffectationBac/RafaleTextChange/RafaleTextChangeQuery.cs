using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.TriRamasse.AffectationBac.RafaleTextChange
{
    public class RafaleTextChangeQuery : IRequest<Result>
    {
        public int Rafale { get; set; }
        public int BurstType { get; set; }
    }
}
