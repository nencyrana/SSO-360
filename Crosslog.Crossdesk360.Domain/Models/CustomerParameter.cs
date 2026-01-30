using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.CustomerParameter)]
    public partial class CustomerParameter
    {
        [Key]
        public int CustomerParameterId { get; set; }
        public int? ApplicationType { get; set; }
        public int CustomerParameterCategoryId { get; set; }
        public string TypeCode { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int OrderNature { get; set; }
        public int IsIntValue { get; set; }
        public int Administrator { get; set; }
        public string DefaultValueWarehouse { get; set; }
        public string DefaultValueShipping { get; set; }

        public virtual ICollection<CustomerParameterSetting> CustomerParameterSettings { get; set; }
    }
}
