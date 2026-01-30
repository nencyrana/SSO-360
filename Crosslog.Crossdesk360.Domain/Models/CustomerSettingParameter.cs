using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.CustomerParameterSetting)]
    public partial class CustomerParameterSetting
    {
        [Key]
        public int CustomerParameterSettingId { get; set; }
        public int CustomerParameterId { get; set; }
        public int CustomerId { get; set; }
        public int? OrderNatureId { get; set; }
        public string Value { get; set; }
        public string UpdatedLogin { get; set; }
        [ForeignKey(nameof(CustomerParameterId))]
        public virtual CustomerParameter CustomerParameter { get; set; }
        [ForeignKey(nameof(OrderNatureId))]
        public virtual OrderNature OrderNature { get; set; }
    }
}
