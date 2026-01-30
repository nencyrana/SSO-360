using Crosslog.Crossdesk360.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.ProductVariantAction)]
    public class ProductVariantAction
    {
        public int ProductVariantActionId { get; set; }

        public int CustomerId { get; set; }

        public string? ProductCode { get; set; }

        public int Quantity { get; set; }
    }

}
