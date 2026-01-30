using Crosslog.Crossdesk360.Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Product)]
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        public int CustomerId { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductCodeSecondary { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int TvaCode { get; set; } = 0;
        public string? BarCode { get; set; } = string.Empty;
        public string? ProductName { get; set; } = string.Empty;
        [Precision(8, 3)]
        public decimal? UnitPriceIncludingTva { get; set; }
        public string? Supplier { get; set; }
        public string? Department { get; set; }
        public string? Family { get; set; }
        public string? SubFamily { get; set; }
        public int Quantity { get; set; } 
        public int ReservedQuantity { get; set; } 
        public string? Description { get; set; }
        [Precision(8, 3)]
        public decimal? Weight { get; set; } 
        public char? Type { get; set; } = 'P';
        public int AlertThreshold { get; set; } = 0;
        public char? Nature { get; set; } = '0';
        public string? WarehouseCode { get; set; } = string.Empty;
        public int RubbishQuantity { get; set; } = 0;
        public string ExternalCode { get; set; } = string.Empty;
        public char ReceiptFlag { get; set; } = '0';
        public int SerialNumberManagement { get; set; } = 0;
        public string? PictureUrl { get; set; } = string.Empty;
        [Precision(8, 3)]
        public decimal? CalculatedWeight { get; set; } = 0.000m;
        public string? Comment { get; set; }
        [Precision(8, 3)]
        public decimal? UnitPurchasePrice { get; set; } = 0.00m;
        [Precision(8, 3)]
        public decimal? Volume { get; set; } = 0.000m;
        [Precision(8, 3)]
        public decimal? Length { get; set; } = 0.000m;
        [Precision(8, 3)]
        public decimal? Width { get; set; } = 0.000m;
        [Precision(8, 3)]
        public decimal? Height { get; set; } = 0.000m;
        public int AvailabilityTypeCode { get; set; } = 0;
        public string ProductLifeCycleCode { get; set; } = string.Empty;
        [Precision(8, 3)]
        public decimal? WeeeAmount { get; set; }
        public int CategoryTypeCode { get; set; } = 0;
        public string? GaugeUnit { get; set; }
        public int? LotManaged { get; set; }
        public string? BarCodeInternal { get; set; }
        public int ReceiptQuantity { get; set; } = 0;
        public int ReceiptReserveQuantity { get; set; } = 0;
        public int ReceiptRubbishQuantity { get; set; } = 0;
        public int ReceiptTransfertQuantity { get; set; } = 0;
        public int ResupplyThreshold { get; set; } = 0;
        public int PickingQuantity { get; set; } = 0;
        public string? PackingTypeCode { get; set; }
        public string? ProductCodeInformation { get; set; }
        public string? DefaultLocationType { get; set; }
        public DateTime? LastPickingDate { get; set; }
        public char PickingType { get; set; } = 'P';
        public int? ExpiredDay { get; set; }
        public int? ProductBillingTypeId { get; set; }
        public int MultiPack { get; set; } = 0;
        public string? Model { get; set; }
        public string? Size { get; set; }
        public string? Color { get; set; }
        public int Reconditioning { get; set; } = 0;
        [Precision(8, 3)]
        public decimal? StockRatio { get; set; }
        public int SerialNumber { get; set; } = 0;
        [Precision(8, 3)]
        public decimal GasVolume { get; set; } = 0.000m;
        [Precision(8, 3)]
        public decimal AlcoholVolume { get; set; } = 0.000m;
        public string? PickingSector { get; set; }
        public string? CustomsNomenclature { get; set; }
        public string? OriginCountry { get; set; }
        public int? ProductAssortmentId { get; set; }
        public int PreparationInstruction { get; set; } = 0;
        public int? SecurityQuantity { get; set; } 
        public string? DangerousIdentificationNumber { get; set; }
        public string? DangerousRiskSymbol { get; set; }
        public string? DangerousTechnicalName { get; set; }
        public string? DangerousPackingInstruction { get; set; }
        public int? ProductSupplierId { get; set; }
        public string? MidFactory { get; set; }
        [NotMapped]
        public virtual ProductAssortment? ProductAssortment { get; set; }

        [NotMapped]
        public virtual ProductBillingType? ProductBillingType { get; set; }

        [NotMapped]
        public virtual ProductSupplier? ProductSupplier { get; set; }
    }

}
