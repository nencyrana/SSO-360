using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.TriRamasse.AffectationMeuble.RafaleTextChange
{
    public class RafaleTextChangeCommand : IRequest<Result>
    {
        public string Meuble { get; set; }
        public int Rafale { get; set; }
        public int BurstType { get; set; }
    }
}
