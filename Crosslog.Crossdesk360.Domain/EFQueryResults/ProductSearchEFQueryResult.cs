using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class ProductSearchEFQueryResult
    {
        // Product table fields
        public int ProductId { get; set; }
        public int CustomerId { get; set; }
        public string ProductCode { get; set; }
        public string? ProductCodeSecondary { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int TvaCode { get; set; }
        public string? BarCode { get; set; }
        public string ProductName { get; set; }
        public decimal? UnitPriceIncludingTva { get; set; }
        public string? Supplier { get; set; }
        public string Department { get; set; }
        public string? Family { get; set; }
        public string? SubFamily { get; set; }
        public int Quantity { get; set; }
        public int ReservedQuantity { get; set; }
        public string? Description { get; set; }
        public decimal Weight { get; set; }
        public string Type { get; set; }
        public int AlertThreshold { get; set; }
        public string Nature { get; set; }
        public string WarehouseCode { get; set; }
        public int RubbishQuantity { get; set; }
        public string? ExternalCode { get; set; }
        public string? ReceiptFlag { get; set; }
        public int SerialNumberManagement { get; set; }
        public string? PictureUrl { get; set; }
        public decimal CalculatedWeight { get; set; }
        public string? Comment { get; set; }
        public decimal UnitPurchasePrice { get; set; }
        public decimal Volume { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public int AvailabilityTypeCode { get; set; }
        public string? ProductLifeCycleCode { get; set; }
        public decimal? WeeeAmount { get; set; }
        public int CategoryTypeCode { get; set; }
        public string? GaugeUnit { get; set; }
        public int? LotManaged { get; set; }
        public string? BarCodeInternal { get; set; }
        public int ReceiptQuantity { get; set; }
        public int ReceiptReserveQuantity { get; set; }
        public int ReceiptRubbishQuantity { get; set; }
        public int ReceiptTransfertQuantity { get; set; }
        public int ResupplyThreshold { get; set; }
        public int PickingQuantity { get; set; }
        public string? PackingTypeCode { get; set; }
        public string? ProductCodeInformation { get; set; }
        public string? DefaultLocationType { get; set; }
        public DateTime? LastPickingDate { get; set; }
        public string PickingType { get; set; }
        public int? ExpiredDay { get; set; }
        public int? ProductBillingTypeId { get; set; }
        public int MultiPack { get; set; }
        public string? Model { get; set; }
        public string? Size { get; set; }
        public string? Color { get; set; }
        public int Reconditioning { get; set; }
        public decimal? StockRatio { get; set; }
        public int SerialNumber { get; set; }
        public decimal GasVolume { get; set; }
        public decimal AlcoholVolume { get; set; }
        public string? PickingSector { get; set; }
        public string? CustomsNomenclature { get; set; }
        public string? OriginCountry { get; set; }
        public int? ProductAssortmentId { get; set; }
        public int PreparationInstruction { get; set; }
        public int? SecurityQuantity { get; set; }
        public string? DangerousIdentificationNumber { get; set; }
        public string? DangerousRiskSymbol { get; set; }
        public string? DangerousTechnicalName { get; set; }
        public string? DangerousPackingInstruction { get; set; }
        public int? ProductSupplierId { get; set; }
        public string? MidFactory { get; set; }

        // Joined labels
        public string? ProductBillingType { get; set; }
        public string? ProductNature { get; set; }
    }

}
