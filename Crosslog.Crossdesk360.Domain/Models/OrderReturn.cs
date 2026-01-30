using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.OrderReturn)]
    public class OrderReturn
    {
        [Key]
        public int OrderReturnId { get; set; }
        public int CustomerId { get; set; }
        public string ReturnNumber { get; set; }
        public string? OrderNumber { get; set; } 
        public string? OrderReturnMotiveCode { get; set; } 
        public int State { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? Comment { get; set; } 
        public string? Email { get; set; } 

        public virtual ICollection<OrderReturnRetail> OrderReturnRetail {  get; set; }
    }
}
