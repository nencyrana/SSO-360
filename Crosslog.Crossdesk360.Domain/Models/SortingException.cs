using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.SortingException)]
    public class SortingExceptionRecord
    {
        [Key]
        public int SortingExceptionId { get; set; }

        [StringLength(20)]
        public string OrderNumber { get; set; }
        public int CustomerId { get; set; }

        [StringLength(30)]
        public string? BoxNumber { get; set; }
    }
}
