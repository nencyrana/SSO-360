using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.TracingGeneric)]
    public class TracingGeneric
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TracingGenericId { get; set; }

        public int TracingGenericTypeId { get; set; }

        public int CustomerId { get; set; }

        [MaxLength(70)]
        public string EntityId { get; set; }

        [MaxLength(50)]
        public string EntityFieldName { get; set; }

        public string StackTrace { get; set; } 

        public string TracingText { get; set; } 

        [MaxLength(20)]
        public string Login { get; set; }

        public DateTime TracingDate { get; set; }

        [MaxLength(100)]
        public string Environment { get; set; }
    }
}
