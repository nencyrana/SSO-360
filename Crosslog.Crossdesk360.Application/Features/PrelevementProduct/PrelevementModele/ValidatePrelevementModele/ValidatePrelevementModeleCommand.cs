using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.ListeModele.PrelevementModele.ValidatePrelevementModele
{
    public class ValidatePrelevementModeleCommand : IRequest<Result>
    {
        public int BurstId { get; set; }
        public string ProductCode { get; set; }
        public string OrderNumber { get; set; }
        public int LocationId { get; set; }
        public int Quantity { get; set; }
        public string Location { get; set; }
    }
}
