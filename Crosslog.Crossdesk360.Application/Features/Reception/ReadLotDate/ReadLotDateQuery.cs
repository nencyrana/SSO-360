using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Reception.ReadLotDate
{
    public class ReadLotDateQuery: IRequest<Result>
    {
        public string LotDate { get; set; }
    }
}
