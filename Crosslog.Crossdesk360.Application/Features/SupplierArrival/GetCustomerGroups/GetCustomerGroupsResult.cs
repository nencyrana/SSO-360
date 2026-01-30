namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetCustomerGroups
{
    public class GetCustomerGroupsResult
    {
        public int CustomerGroupId { get; set; }
        public string CustomerGroupName { get; set; }
        public int CustomerGroupTypeId { get; set; }
        public string CustomerGroupTypeName { get; set; }
        public sbyte AcceptNature { get; set; }
    }
}
