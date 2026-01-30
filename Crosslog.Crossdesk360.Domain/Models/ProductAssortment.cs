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
    [Table(AppConsts.Tables.ProductAssortment)]
    public class ProductAssortment
    {
        [Key]
        public int ProductAssortmentId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        [StringLength(20)]
        public string Name { get; set; } = null!;

        // Navigation property to Customer (assuming you have a Customer entity)
        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; } = null!;
    }
}
