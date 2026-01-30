using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.TracingGenericCustomer)]
    public class TracingGenericCustomer
    {
        [Key]
        public int TracingGenericCustomerId { get; set; }
        public int CustomerId { get; set; }
        public int TracingGenericTypeId { get; set; }
    }
}
