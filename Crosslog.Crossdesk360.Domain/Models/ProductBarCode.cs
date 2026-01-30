using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.ProductBarCode)]
    public class ProductBarCode
    {
        public int ProductBarCodeId { get; set; }
        public int ProductId { get; set; }
        public string BarCode { get; set; }
    }
}
