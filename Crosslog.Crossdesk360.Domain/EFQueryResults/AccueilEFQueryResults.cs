using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class EFQueryProductDetail
    {
        public string Code { get; set; }
        public string Label { get; set; }
        public int Quantity { get; set; }
        public decimal Cost { get; set; }
    }
    public class ClaimMovementEFQueryResult
    {
        public int ClaimId { get; set; }
        public string Comment { get; set; }
        public DateTime StateDate { get; set; }
        public string Label { get; set; }
    }
    public class CfForStateEFQueryResult
    {
        public string OrderNumber { get; set; }
        public string SupplierName { get; set; }
        public int TotalReference { get; set; }
        public int TotalQuantity { get; set; }
        public int ReceiptQuantity { get; set; }
    }
    public class OrderForStateEFQueryResult
    {
        public string? OrderNumber { get; set; }
        public DateTime? OrderDate { get; set; }
        public decimal? Total { get; set; }
        public string? CarrierName { get; set; }
        public string? ClientName { get; set; }
    }
    public class MissingProductEFQueryResult
    {
        public string Code { get; set; }
        public string Label { get; set; }
        public int TotalDecimal { get; set; }
    }
    public class ArrivalAlertEFQueryResult
    {
        public int SupplierArrivalRetailId { get; set; }
        public DateTime ActionDate { get; set; }
        public string Message { get; set; }
    }
    public class StockEndingEFQueryResult
    {
        public string Code { get; set; }
        public int Quantity { get; set; }
        public string Label { get; set; }
    }
}
