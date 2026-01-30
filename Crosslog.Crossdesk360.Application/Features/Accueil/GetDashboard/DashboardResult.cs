using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Accueil.GetDashboard
{
    public class DashBoardResult
    {
        // GRAPHS
        public List<DashBoardItemResult> OrdersGraph { get; set; }
        public List<DashBoardItemResult> CarriersGraph { get; set; }

        // Grilles Alertes
        public List<DashBoardItemResult> SupplierArrivalProbleme { get; set; }

        public List<DashBoardItemResult> ProductNeed { get; set; }

        public List<DashBoardItemResult> IncidentAlert { get; set; }

        public List<DashBoardOrderResult> OrderIncomplete { get; set; }

        public List<DashBoardOrderResult> Orderlate { get; set; }

        public List<DashBoardItemResult> ProductFinStock { get; set; }

        // Grilles Today
        public int ProductsReceivedCount { get; set; }
        public int ProductsShippedCount { get; set; }
        public int ProductsReturnedCount { get; set; }
        public List<DashBoardItemResult> ProductsReceived { get; set; }
        public List<DashBoardItemResult> ProductsShipped { get; set; }
        public List<DashBoardItemResult> ProductsReturned { get; set; }

        public List<DashBoardOrderResult> OrdersCreated { get; set; }
        public List<DashBoardOrderResult> OrdersShipped { get; set; }
        public List<DashBoardOrderResult> OrdersReturned { get; set; }

        public List<DashBoardItemResult> ClaimDeclared { get; set; }
        public List<DashBoardItemResult> ClaimMovement { get; set; }
        public List<DashBoardItemResult> ClaimClosed { get; set; }

        public List<DashBoardItemResult> CfCreated { get; set; }
        public List<DashBoardItemResult> CfReceived { get; set; }
        public List<DashBoardItemResult> CfTidied { get; set; }
    }

    public class DashBoardItemResult
    {
        public int? Quantity { get; set; }
        public int? StateCode { get; set; }
        public string? State { get; set; }
        public DateTime StateDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public long Total { get; set; }
        public decimal TotalDecimal { get; set; }
        public int Cost { get; set; }
        public string? Label { get; set; }
        public string? TreatmentCode { get; set; }
        public string? Code { get; set; }
        public string? Id { get; set; }
        public int ClaimId { get; set; }
        public string? OrderNumber { get; set; }
        public string? SupplierName { get; set; }
        public string? Comment { get; set; }
        public int TotalReference { get; set; }
        public int TotalQuantity { get; set; }
        public int ReceiptQuantity { get; set; }
        public int SupplierArrivalRetailId { get; set; }
        public DateTime? ActionDate { get; set; }
        public string? Message { get; set; }
        public int StockEventId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TraceId { get; set; }
    }

   

    public class DashBoardOrderResult
    {
        public string? StateCode { get; set; }
        public string? OrderNumber { get; set; }
        public DateTime? OrderDate { get; set; }
        public string? ClientName { get; set; }
        public string? CarrierName { get; set; }
        public string? Country { get; set; }
        public decimal? Total { get; set; }
    }

   
}
