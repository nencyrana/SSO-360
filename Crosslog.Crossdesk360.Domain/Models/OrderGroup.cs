using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.OrderGroup)]
    public class OrderGroup
    {
        [Key]
        [Column("OrderGroupId")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderGroupId { get; set; }

        [Required]
        [Column("Name", TypeName = "varchar(50)")]
        [MaxLength(50)]
        public string Name { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        public int State { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Column("LastReportExecution", TypeName = "text")]
        public string? LastReportExecution { get; set; }

        [Required]
        public int Type { get; set; }
    }
}
