using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.ProductNature)]
    public class ProductNature
    {
        [Key]
        public int ProductNatureId { get; set; }
        public string Code { get; set; }
        public string Label { get; set; }
        public int Priority { get; set; }
    }
}
