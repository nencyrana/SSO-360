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
    [Table(AppConsts.Tables.ProductSerialNumber)]
    public class ProductSerialNumber
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductSerialNumberId { get; set; }
        public int ProductId { get; set; }
        public string SerialNumber { get; set; }
        public int SupplierOrderId { get; set; }
        public int StockStateId { get; set; }
        public int SerialNumberInternalStateId { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedLogin { get; set; }
        public DateTime? LastModifDate { get; set; }
        public string? LastModifLogin { get; set; }
    }

}
