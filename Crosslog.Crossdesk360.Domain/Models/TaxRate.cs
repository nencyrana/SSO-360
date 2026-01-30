using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.TaxRate)]
    public class TaxRate
    {
        public int TaxRateId { get; set; }
        public string Code { get; set; }
        public decimal DefaultRate { get; set; }
        public int ShowOrder { get; set; }
    }

}
