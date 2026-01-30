using Crosslog.Crossdesk360.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.ProductBillingType)]
    public class ProductBillingType
    {
        [Key]
        public int ProductBillingTypeId { get; set; }

        [Required]
        [StringLength(20)]
        public string Label { get; set; } = null!;
    }
}
