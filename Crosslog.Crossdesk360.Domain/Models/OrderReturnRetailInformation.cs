using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.OrderReturnRetailInformation)]
    public class OrderReturnRetailInformation
    {
        [Key]
        public int OrderReturnRetailInformationId { get; set; }
        [ForeignKey(nameof(OrderReturnRetail))]
        public int OrderReturnRetailId { get; set; }
        public string QualityCode { get; set; }
        public string Comment { get; set; }
        public virtual OrderReturnRetail OrderReturnRetail { get; set; }
    }
}
