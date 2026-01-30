using Crosslog.Crossdesk360.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Restock)]
    public class Restock
    {
        public int RestockId { get; set; }          
        public int WarehouseId { get; set; }        
        public int CustomerId { get; set; }         
        public string ProductCode { get; set; } = string.Empty;  
        public string? Login { get; set; }          
        public DateTime CreatedDate { get; set; }   
        public int State { get; set; }              
        public DateTime? LastModifDate { get; set; }
    }
}
