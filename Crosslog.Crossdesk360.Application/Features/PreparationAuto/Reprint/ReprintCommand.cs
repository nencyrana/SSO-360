using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.PreparationAuto.Reprint
{
    public class ReprintCommand : IRequest<Result>
    {
        public int Rafale { get; set; }
        public string PrintDocument { get; set; }
    }
}
