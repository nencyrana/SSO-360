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
    [Table(AppConsts.Tables.OrderBox)]
    public class OrderBox
    {
        [Key]
        public int OrderBoxId { get; set; }
        [MaxLength(30)]
        public string BoxNumber { get; set; }

        [MaxLength(20)]
        public string OrderNumber { get; set; }

        public int CustomerId { get; set; }

        public DateTime CreatedDate { get; set; }

        public int State { get; set; }

        public int ControlState { get; set; }

        public DateTime? ControlTime { get; set; }

        [MaxLength(50)]
        public string? ControlLogin { get; set; }
    }
}
