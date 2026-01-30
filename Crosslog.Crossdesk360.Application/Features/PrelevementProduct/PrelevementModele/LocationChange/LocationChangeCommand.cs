using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.ListeModele.PrelevementModele.LocationChange
{
    public class LocationChangeCommand : IRequest<Result>
    {
        public string ProductCode { get; set; }
        public string Location { get; set; }
        public int Quantity { get; set; }
        public int BurstId { get; set; }
        public int BurstModelId { get; set; }
    }
}
