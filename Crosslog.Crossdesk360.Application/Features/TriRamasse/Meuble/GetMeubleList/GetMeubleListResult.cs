using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Features.TriRamasse.Meuble.GetMeubleList
{
    public class GetMeubleResults
    {
        public List<WarehouseListResult> WarehouseList { get; set; }
        public List<GetMeubleList> GetMeubleList { get; set; }
    }
    public class GetMeubleList
    {
        public string? FurnitureCode { get; set; }
        public string? CustomerCode { get; set; }
        public int? BurstId { get; set; }
        public int? BoxCount { get; set; }
        public int? Percent { get; set; }
        public string? Login { get; set; }
        public string? CustomerGroupNames { get; set; }
    }
}
