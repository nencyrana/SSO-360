using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class OrderReturnForCustomerEFQueryResult
    {
        public string? ReturnNumber { get; set; } 
        public string? OrderNumber { get; set; } 
        public int CustomerId { get; set; }

        public string? MotiveLabel { get; set; } 
        public string? CustomerName { get; set; } 
        public string StateLabel { get; set; } 

        public string? Comment { get; set; } 
        public string? MotiveCode { get; set; } 
        public int State { get; set; } 

        public DateTime? CreatedDate { get; set; }  
        public string? SaleCode { get; set; } 
    }
}

