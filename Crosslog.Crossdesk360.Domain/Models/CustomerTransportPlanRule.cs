using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.CustomerTransportPlanRule)]
    public class CustomerTransportPlanRule
    {
        [Key]
        public int CustomerTransportPlanRuleId { get; set; }
        public int CustomerId { get; set; }
        public string Content { get; set; }
    }
}
