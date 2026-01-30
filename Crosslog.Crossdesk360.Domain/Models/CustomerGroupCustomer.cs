using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.CustomerGroupCustomer)]
    public class CustomerGroupCustomer
    {
        public int CustomerGroupCustomerId { get; set; }
        public int CustomerGroupId { get; set; }
        public int CustomerId { get; set; }
        public int? OrderNatureId { get; set; }
        [ForeignKey(nameof(CustomerGroupId))]
        public CustomerGroup CustomerGroup { get; set; } = null!;
        [ForeignKey(nameof(CustomerId))]
        public Customer Customer { get; set; } = null!;
        [ForeignKey(nameof(OrderNatureId))]
        public OrderNature? OrderNature { get; set; }
    }

}
