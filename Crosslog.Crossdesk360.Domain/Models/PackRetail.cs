using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.PackRetail)]
    public class PackRetail
    {
        [Key]
        public int PackRetailId { get; set; }
        public int CustomerId { get; set; }
        public string PackNumber { get; set; }
        public string ProductCode { get; set; }
        public int Quantity { get; set; }
        public int? OrderLineNumber { get; set; }
        public string? CustomsNomenclature { get; set; }
        public string? OriginCountry { get; set; }
        public decimal? UnitWeight { get; set; }
    }

}
