using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.CustomerParameterValue)]
    public class CustomerParameterValue
    {
        [Key]
        public int CustomerParameterValueId { get; set; }
        public int CustomerParameterId { get; set; }
        public string Description { get; set; }
        public string Value { get; set; }
    }
}
