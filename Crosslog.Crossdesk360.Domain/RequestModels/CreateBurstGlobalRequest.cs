using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Domain.RequestModels
{
    public class CreateBurstGlobalRequest
    {
        public int WarehouseId { get; set; }
        public BurstRetailResult BurstRetailEntity { get; set; }
        public bool IsDoubloon { get; set; }
        public int CustomerId { get; set; }
        public int BurstGlobalGroupId { get; set; }
        public int PickingBlocked { get; set; }
        public string Login { get; set; }
    }
}
