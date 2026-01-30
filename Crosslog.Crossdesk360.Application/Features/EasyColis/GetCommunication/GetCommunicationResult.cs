using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.GetCommunication
{
    public class GetCommunicationResult
    {
        public List<DropdownResult> Messages { get; set; }
        public List<DropdownResult> Alerts { get; set; }
        public string StateOrderTotal { get; set; }
        public string StateDispatchTotal { get; set; }
        public string IncidentsTotal { get; set; }
    }
}
