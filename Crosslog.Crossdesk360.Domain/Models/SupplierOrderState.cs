using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.SupplierOrderState)]
    public class SupplierOrderState
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? SupplierOrderStateId { get; set; }
        public string? Code { get; set; } 
        public string? Label { get; set; }
        public string? TreatmentCode { get; set; }
        public int? Rank { get; set; }
    }
}
