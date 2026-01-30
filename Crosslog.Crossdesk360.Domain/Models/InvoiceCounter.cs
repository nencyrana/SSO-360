using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.InvoiceCounter)]
    public class InvoiceCounter
    {
        [Key]
        public int InvoiceCounterId { get; set; }
        public int CustomerId { get; set; }
        public int Counter {  get; set; }
        public string Name { get; set; }
    }
}
