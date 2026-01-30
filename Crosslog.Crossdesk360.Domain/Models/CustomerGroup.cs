using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.CustomerGroup)]
    public class CustomerGroup
    {
        public int CustomerGroupId { get; set; }
        public int CustomerGroupTypeId { get; set; }
        public string Name { get; set; } = string.Empty;
        //public CustomerGroupType CustomerGroupType { get; set; } = null!;

        public ICollection<CustomerGroupCustomer> CustomerGroupCustomers { get; set; }
    }

}
