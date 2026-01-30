using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Domain.RequestModels.PreparationAutoRequestModels
{
    public class AutomaticBurstRequest
    {
        public int BurstId { get; set; }
        public string Login { get; set; }
        public string PackageType { get; set; }
        public string PrinterDocumentUrl { get; set; }
        public string PrinterParcelName { get; set; }
        public string PrintDocumentName { get; set; }
        public string PrinterParcelFormat { get; set; }
        public int CustomerId { get; set; }
    }

    public class ReprintRequest
    {
        public int Rafale { get; set; }
        public string PrinterDocumentUrl { get; set; }
        public string PrinterParcelName { get; set; }
        public string PrintDocumentName { get; set; }
    }

    public class CreatePackRequest
    {
        public string Login { get; set; }
        public string PrinterDocumentUrl { get; set; }
        public string PrinterParcelName { get; set; }
        public string PrinterDocumentName { get; set; }
        public string PrinterParcelFormat { get; set; }
        public CustomerInfoResult Customer { get; set; }
        public string OrderNumber { get; set; }
    }

    public class PrintDocumentRequest
    {
        public string PrinterDocumentUrl { get; set; }
        public string PrinterParcelName { get; set; }
        public string PrintDocumentName { get; set; }
        public int CustomerId { get; set; }
        public string OrderNumber { get; set; }
        public string PrinterDocumentSpeciauxName { get; set; }
        public bool AlertGiftCard { get; set; }
        public bool PrintPackDocuments { get; set; }
        public bool? DetectedAsPrintableOrder { get; set; }
        public int IsDigitInvoice { get; set; }
    }

    public class AddQuantityPickedSortedToBurstRequestModel
    {
        public int? BurstId { get; set; }
        public string? ProductCode { get; set; }
        public string? OrderNumber { get; set; }
        public int Quantity { get; set; }
        public int? LocationId { get; set; }
        public string? Login { get; set; }
    }

    public class OrderProductResult
    {
        public List<string> OrderProductCodes { get; set; }
        public List<string> OrderProductNames { get; set; }
        public List<string> OrderProductQuantities { get; set; }
    }
    public class ProcessBurstStockAdjustmentsRequest
    {
        public int CustomerId { get; set; }
        public int BurstCustomerId { get; set; }
        public string CustomerCode { get; set; }
        public List<string> OrderNumbers { get; set; } = new List<string>();
        public List<BurstRetail> BurstRetails { get; set; } = new List<BurstRetail>();
        public string Login { get; set; } = string.Empty;
        public int Rafale { get; set; }
    }

    public class ProcessParcelPreparationRequest
    {
        public AutomaticBurstRequest AutoRequest { get; set; } = default!;
        public int BurstCustomerId { get; set; } = default!;
        public CustomerInfoResult Customer { get; set; } = default!;
        public List<Product> Products { get; set; } = new();
        public OrderProductResult ProdData { get; set; } = default!;
        public List<string> OrderNumbers { get; set; } = new();
    }

    public class HaveLockRecordRequest
    {
        public int CustomerId { get; set; }
        public string Login { get; set; }
        public string LockType { get; set; }
        public string Identifiant { get; set; }
        public int Delay { get; set; }
    }

    public class PreparationDocumentRequestModel
    {
        public string PrinterUrl { get; set; }
        public string printerName { get; set; }
        public List<string> Quantities { get; set; }
        public List<string> ProductCodes { get; set; }
        public List<string> ProductLabels { get; set; }
        public int BurstId { get; set; }
        public string OrderCount { get; set; }
        public int ParcelCount { get; set; }
    }

    public class PrintDocumentInstructionReqModel
    {
        public string PrinterUrl { get; set; }
        public string PrinterName { get; set; }
        public string PackNumber { get; set; }
        public string OrderNumber { get; set; }
        public string CustomerCode { get; set; }
        public string Instruction { get; set; }
        public DateTime DateColisage { get; set; }
        public int TemporaryPackId { get; set; }
        public string PageNumber { get; set; }
    }
}
