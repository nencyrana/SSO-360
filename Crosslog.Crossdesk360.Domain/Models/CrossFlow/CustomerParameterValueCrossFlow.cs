using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models.CrossFlow
{
    [Table(AppConsts.Tables.CustomerParameterValue, Schema = AppConsts.Schema.Dbo)]
    public class CustomerParameterValueCrossFlow
    {
        [Key]
        public Guid CustomerParameterValueId { get; set; }

        [Required]
        public Guid CustomerParameterId { get; set; }

        [Required]
        public Guid CustomerId { get; set; }

        public Guid? BrandId { get; set; }

        [Required]
        public string Value { get; set; } = string.Empty;

        public Guid? ShopId { get; set; }
        [ForeignKey(nameof(CustomerParameterId))]
        public virtual CustomerParameterCrossFlow? CustomerParameter { get; set; }
    }
}
