namespace Crosslog.Crossdesk360.Domain.RequestModels
{
    public class RepartitionRequests
    {
        public class CreateAutomaticTruckRequest
        {
            public int WarehouseId { get; set; }
            public string CollectName { get; set; } = string.Empty;
            public string PrinterUrl { get; set; } = string.Empty;
            public string PrinterName { get; set; } = string.Empty;
            public string Login { get; set; } = string.Empty;
            public int CustomerIdFiltered { get; set; }
            public string Brand { get; set; } = string.Empty;
        }

        public class DeclareTruckRequest
        {
            public int TruckId { get; set; }
            public string LicensePlate { get; set; } = string.Empty;
            public string SealNumber { get; set; } = string.Empty;
            public string PrinterUrl { get; set; } = string.Empty;
            public string PrinterName { get; set; } = string.Empty;
            public int CustomerId { get; set; }
        }

    }
}
