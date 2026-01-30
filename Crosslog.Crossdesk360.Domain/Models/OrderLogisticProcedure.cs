using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.OrderLogisticProcedure)]
    public class OrderLogisticProcedure
    {
        [Key]
        public int OrderLogisticProcedureId { get; set; }
        public int OrderId { get; set; }
        public int LogisticProcedureId { get; set; }
    }
}
