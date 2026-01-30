using Crosslog.Crossdesk360.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.BurstDocking)]
    public class BurstDocking
    {
        public int BurstDockingId { get; set; }  
        public int WarehouseId { get; set; }   
        public int CustomerId { get; set; }      
        public string SupplyOrderNumber { get; set; } = string.Empty; 
        public string OrderNumber { get; set; } = string.Empty;      
        public string? ProductCode { get; set; }    
        public string? BarCode { get; set; }           
        public string? ExternalCode { get; set; }      
        public string? BarCodeInternal { get; set; }   
        public DateTime CreatedDate { get; set; }      
        public int State { get; set; }                 
        public int Doubloon { get; set; }              
        public int Stock { get; set; }                 
    }

}
