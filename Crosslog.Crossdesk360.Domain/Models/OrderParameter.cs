using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.OrderParameter)]
    public class OrderParameter
    {
        [Key]
        public int OrderParameterId { get; set; }

        public int? CustomerId { get; set; }

        [MaxLength(20)]
        public string? OrderNumber { get; set; }

        [StringLength(2)]
        public string? ParameterGroup { get; set; }

        [MaxLength(20)]
        public string? ParameterName { get; set; }

        [MaxLength(200)]
        public string? ParameterValue { get; set; }
    }

}
