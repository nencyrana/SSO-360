using Crosslog.Crossdesk360.Domain.Models;

namespace Crosslog.Crossdesk360.Application.Features.Parcel.Get
{
    public class GetParcelingOrderInformationResult
    {
        public string OrderNumber { get; set; }
        public string CarrierName { get; set; }
        public string CarrierCode { get; set; }
        public string CollectName { get; set; }
        public string OrderNature { get; set; }
        public decimal? Gauge { get; set; }
        public int? BurstGlobalId { get; set; }
        public int? TemporaryPackId { get; set; }
        public ParcelingCustomerEntity Customer { get; set; }
        public List<OrderLines> OrderLines { get; set; }
        public List<CarrierList> CarrierList { get; set; }

        public GetParcelingOrderInformationResult()
        {
            OrderLines = new List<OrderLines>();
        }
    }
    public class LockRecord
    {
        public int CustomerId { get; set; }
        public string Login { get; set; }
        public string LockType { get; set; }
        public string Identifiant { get; set; }
        public bool IsCritical { get; set; } = false;
    }

    public class GetAllRolesResult
    {

        public string Id { get; set; }
        public string Name { get; set; }
    }
    public class CarrierList
    {
        public string CarrierCode { get; set; }
        public string Name { get; set; }
        public string CollectName { get; set; }
    }

}
