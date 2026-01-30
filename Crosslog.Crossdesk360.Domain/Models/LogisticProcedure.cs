using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.LogisticProcedure)]
    public class LogisticProcedure
    {
        [Key]
        public int LogisticProcedureId { get; set; }
        public int LogisticProcedureTypeId { get; set; }
        public int CustomerId { get; set; }
        public string Code { get; set; }
        public string Label { get; set; }
        public string Description { get; set; }
        public string Javascript { get; set; }

    }
}
