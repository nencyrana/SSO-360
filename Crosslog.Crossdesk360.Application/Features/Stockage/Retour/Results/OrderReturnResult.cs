using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results
{
    public class OrderReturnResult
    {
        public int OrderReturnId { get; set; }
        public int CustomerId { get; set; }
        public string ReturnNumber { get; set; } //
        public string MotiveCode { get; set; } //
        public string OrderNumber { get; set; } //Facultatif
        public int State { get; set; }
        public string MotiveLabel { get; set; }
        public string? StateLabel { get; set; }
        public string CustomerTrigram { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string Comment { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string SaleCode { get; set; }
        public List<LineResult> Lines { get; set; }
        public List<EventEntity> Events { get; set; }
        public PackReturnEntity[] PackReturns { get; set; }

        public class LineResult
        {
            public int OrderReturnRetailId { get; set; }
            public string Code { get; set; }
            public string? BarCode { get; set; }
            public string? BarCodeInternal { get; set; }
            public string? ExternalCode { get; set; }
            public string Label { get; set; }
            public string? BtnDecreaseQty { get; set; }
            public int InitialQuantity { get; set; } // Qt - returned + Rubbish
            public int CurrentQuantity { get; set; }
            public bool NewProduct { get; set; }
            public List<LineInformationResult> LineInformations { get; set; }
            public string? LineInformationTable { get; set; }
            public string? QualityCode { get; set; }
            public string? QualityLabel { get; set; }

            public class LineInformationResult
            {
                public string? QualityCode { get; set; }
                public string? QualityLabel { get; set; }
                public string? Comment { get; set; }
                public string? LotCode { get; set; }
                public string? ExpiredDate { get; set; }
                public bool NewInformation { get; set; }

            }
        }

        public class ReturnFlatLineEntity
        {
            public int OrderReturnRetailId { get; set; }
            public string Code { get; set; }
            public string BarCode { get; set; }
            public string BarCodeInternal { get; set; }
            public string ExternalCode { get; set; }
            public string Label { get; set; }
            public int InitialQuantity { get; set; }
            public int CurrentQuantity { get; set; }
            //public bool NewProduct { get; set; }
            //public string LineInformationTable { get; set; }
            public string? QualityCode { get; set; }
            public string? QualityLabel { get; set; }
            public string? Comment { get; set; }
            //public string LotCode { get; set; }
            //public string ExpiredDate { get; set; }
            //public bool NewInformation { get; set; }
        }
        public class EventEntity
        {
            public int OrderReturnId { get; set; }
            public DateTime Date { get; set; }
            public int State { get; set; }
            public string? Login { get; set; }
            public string? StateLabel { get; set; }
        }
        public class PackReturnEntity
        {
            public string TrackingNumber { get; set; }
            public string CarrierCode { get; set; }
        }
    }
    public class ReturnLineInformationEntity
    {
        public int OrderReturnRetailInformationId { get; set; }
        public int OrderReturnRetailId { get; set; }
        public string QualityCode { get; set; }
        public string QualityLabel { get; set; }
        public string Comment { get; set; }
        public string LotCode { get; set; }
        public string ExpiredDate { get; set; }
        public bool NewInformation { get; set; }

    }
    //public class OrderingGroupEntity
    //{
    //    #region Propriété
    //    public int OrderingGroupId
    //    {
    //        get; set;
    //    }
    //    public int GroupNumber
    //    {
    //        get; set;
    //    }
    //    public int CustomerId
    //    {
    //        get; set;
    //    }
    //    public int? LocationIdSource
    //    {
    //        get; set;
    //    }
    //    public string CustomerCode
    //    {
    //        get; set;
    //    }
    //    public int EventStock
    //    {
    //        get; set;
    //    }
    //    public int CustomsDeclarationId
    //    {
    //        get; set;
    //    }
    //    public int SupplierArrivalRetailId
    //    {
    //        get; set;
    //    }
    //    public string ProductCode
    //    {
    //        get; set;
    //    }
    //    public string BarCode
    //    {
    //        get; set;
    //    }
    //    public string BarCodeInternal
    //    {
    //        get; set;
    //    }
    //    public string ExternalCode
    //    {
    //        get; set;
    //    }
    //    public string ProductLotCode
    //    {
    //        get; set;
    //    }
    //    public string ProductVariantCode
    //    {
    //        get; set;
    //    }
    //    public string EventSource
    //    {
    //        get; set;
    //    }
    //    public int QuantityPicking
    //    {
    //        get; set;
    //    }
    //    public int QuantityReserve
    //    {
    //        get; set;
    //    }
    //    public int QuantityReserved
    //    {
    //        get; set;
    //    }
    //    public int QuantityRebut
    //    {
    //        get; set;
    //    }
    //    public int NbReference
    //    {
    //        get; set;
    //    }
    //    public int QuantityTransfert
    //    {
    //        get; set;
    //    }
    //    public string Login
    //    {
    //        get; set;
    //    }
    //    public DateTime CreatedDate
    //    {
    //        get; set;
    //    }
    //    public DateTime ReceiptTime
    //    {
    //        get; set;
    //    }
    //    public string ReceiptLogin
    //    {
    //        get; set;
    //    }
    //    public DateTime OrderedTime
    //    {
    //        get; set;
    //    }
    //    public DateTime? SupplierArrivalRetailDate
    //    {
    //        get; set;
    //    }
    //    public string OrderedLogin
    //    {
    //        get; set;
    //    }
    //    public string Sector
    //    {
    //        get; set;
    //    }
    //    public string CustomerGroupNames
    //    {
    //        get; set;
    //    }
    //    #endregion
    //}
    public class LigneCommandeFournisseurEntity
    {
        #region Propriété
        public string Number
        {
            get; set;
        }
        public int SupplierOrderRetailId
        {
            get; set;
        }
        public string ProductCode
        {
            get; set;
        }
        public string ProductLotCode
        {
            get; set;
        }
        public DateTime ExpiredDate
        {
            get; set;
        }
        public string ProductCodeInfo
        {
            get; set;
        }
        public int Quantity
        {
            get; set;
        }
        public int CurrentQuantity
        {
            get; set;
        }
        public int CrossdockingQuantity
        {
            get; set;
        }
        public int PickingQuantity
        {
            get; set;
        }
        public int ResupplyThreshold
        {
            get; set;
        }
        public int ReceptionReserveQuantity
        {
            get; set;
        }
        public int ReceptionQuantity
        {
            get; set;
        }
        public string ProductLabel
        {
            get; set;
        }
        public string PickingSector
        {
            get; set;
        }
        public int? ProductAssortmentId
        {
            get; set;
        }
        public string ProductUrl
        {
            get; set;
        }
        public List<LocationMobileResult> Locations
        {
            get; set;
        }
        public decimal ProductStockRatio
        {
            get; set;
        }
        public decimal? ProductWeight
        {
            get; set;
        }
        public decimal ProductWeightCustomer
        {
            get; set;
        }
        public string ProductBarCode
        {
            get; set;
        }
        public string ProductExternalCode
        {
            get; set;
        }
        public string ProductBarInternalCode
        {
            get; set;
        }
        public string Description
        {
            get; set;
        }
        public bool ProductHaveLot
        {
            get; set;
        }
        public string ProductCategory
        {
            get; set;
        }
        public string ProductLocationType
        {
            get; set;
        }
        public string ProductBillingType
        {
            get; set;
        }
        #endregion

        #region Constructeur
        public LigneCommandeFournisseurEntity()
        {
            Number = string.Empty;
            ProductCode = string.Empty;
            ProductLabel = string.Empty;
            ProductUrl = string.Empty;
            Quantity = -1;
            CurrentQuantity = -1;
            Locations = new List<LocationMobileResult>();
            ProductWeight = -1;
            ProductBarCode = string.Empty;
            ProductExternalCode = string.Empty;
            ProductBarInternalCode = string.Empty;
            ProductHaveLot = false;
        }
        #endregion
    }
    public class ProductEntity
    {
        public int ProductId
        {
            get; set;
        }
        public int CustomerId { get; set; }
        public int? ProductAssortmentId
        {
            get; set;
        }
        public string ProductCode
        {
            get; set;
        }
        public string ProductCodeSecondary
        {
            get; set;
        }
        public string NatureLabel
        {
            get; set;
        }
        public string BarCode
        {
            get; set;
        }
        public string Title
        {
            get; set;
        }
        public string SupplierName
        {
            get; set;
        }
        public string BarCodeInternal
        {
            get; set;
        }
        public string ProductCodeExternal
        {
            get; set;
        }
        public string ProductTypeCategory
        {
            get; set;
        }
        public string ProductLocationType
        {
            get; set;
        }
        public int Quantity
        {
            get; set;
        }
        public int QuantityNeeded
        {
            get; set;
        }
        public int? SecurityQuantity
        {
            get; set;
        }
        public int QuantityRebut
        {
            get; set;
        }
        public int QuantityReserve
        {
            get; set;
        }
        public int QuantityReceipt
        {
            get; set;
        }
        public int QuantityRebutReceipt
        {
            get; set;
        }
        public int QuantityTransfertReceipt
        {
            get; set;
        }
        public int QuantityReserveReceipt
        {
            get; set;
        }
        public string Family
        {
            get; set;
        }
        public string SubFamily
        {
            get; set;
        }
        public string Model
        {
            get; set;
        }
        public string Size
        {
            get; set;
        }
        public string Color
        {
            get; set;
        }
        public bool? HaveLot
        {
            get; set;
        }
        public bool? ProductCustomerHaveLot
        {
            get; set;
        }

        public bool ForceLotManagementUpdate { get; set; } = false;

        public bool? MultiPack
        {
            get; set;
        }
        public bool SerialNumber
        {
            get; set;
        }
        public int MaxPicking
        {
            get; set;
        }
        public int ResupplyThreshold
        {
            get; set;
        }
        public string PickingSector
        {
            get; set;
        }
        public decimal? Weight
        {
            get; set;
        }
        public decimal CalculatedWeight
        {
            get; set;
        }
        public decimal UnitPriceTTC
        {
            get; set;
        }
        public decimal UnitPurchasePrice
        {
            get; set;
        }
        public decimal WeeeAmount
        {
            get; set;
        }
        public decimal Height
        {
            get; set;
        }
        public decimal Width
        {
            get; set;
        }
        public decimal Length
        {
            get; set;
        }
        public decimal TvaRate
        {
            get; set;
        }
        public string PackageCode
        {
            get; set;
        }
        public string PictureUrl
        {
            get; set;
        }
        public int CodeTVA
        {
            get; set;
        }
        public string Nature
        {
            get; set;
        }
        public string ProductType
        {
            get; set;
        }
        public int? ProductBillingTypeId
        {
            get; set;
        }
        public int? ProductBillingType
        {
            get; set;
        }
        public string ProductLifeCycleCode
        {
            get; set;
        }
        public string GaugeUnit
        {
            get; set;
        }
        public string CategoryTypeCode
        {
            get; set;
        }
        public string Comment
        {
            get; set;
        }
        public string CustomsNomenclature
        {
            get; set;
        }
        public string OriginCountry
        {
            get; set;
        }
        public int AlertThreshold
        {
            get; set;
        }
        public int? ExpiredDay
        {
            get; set;
        }
        public int TaxRateCode
        {
            get; set;
        }
        public int Reconditioning
        {
            get; set;
        }
        public int PreparationInstruction
        {
            get; set;
        }
        public decimal GasVolume
        {
            get; set;
        }
        public decimal AlcoholVolume
        {
            get; set;
        }
        public string DangerousIdentificationNumber
        {
            get; set;
        }
        public string DangerousRiskSymbol
        {
            get; set;
        }
        public string DangerousTechnicalName
        {
            get; set;
        }
        public string DangerousPackingInstruction
        {
            get; set;
        }

        public List<ProductComponent> ProductComponents
        {
            get; set;
        }
        public List<ProductSerial> ProductSerials
        {
            get; set;
        }
        public bool ComponentsControled
        {
            get; set;
        }

        public DateTime LastPickingDate
        {
            get; set;
        }
        public int PickingQuantity
        {
            get; set;
        }
        public List<LocationMobileResult> LocationMobileResult { get; set; }
        //public GlobalCustomer.Pickinglot[] Pickinglots;
        //public GlobalCustomer.Productbundle[] Productbundles;
        //public GlobalCustomer.Productvariant[] Productvariants;
        public List<StockEvent> StockEventEntities { get; set; }
        public ProductLot[] ProductLots { get; set; }

        public class ProductLot
        {
            public string LotNumber
            {
                get; set;
            }

            public DateTime ExpiredDate
            {
                get; set;
            }

            public int Quantity
            {
                get; set;
            }
        }

        public class StockEvent
        {
            public int StockEventId
            {
                get; set;
            }
            public string Code
            {
                get; set;
            }
            public int Quantity
            {
                get; set;
            }
            public DateTime Date
            {
                get; set;
            }
            public string Comment
            {
                get; set;
            }
            public string MovementId
            {
                get; set;
            }
            public string Login
            {
                get; set;
            }
            public string Operation
            {
                get; set;
            }
        }

        public class ProductComponent
        {
            public string ComponentCode
            {
                get; set;
            }
            public int Quantity
            {
                get; set;
            }
            public int CurrentQuantity
            {
                get; set;
            }
        }

        public class ProductSerial
        {
            public string SerialNumber
            {
                get; set;
            }
        }


        public string SupplierCode
        {
            get; set;
        }

        public string SupplierAddress1
        {
            get; set;
        }

        public string SupplierAddress2
        {
            get; set;
        }

        public string SupplierAddress3
        {
            get; set;
        }

        public string SupplierZipCode
        {
            get; set;
        }

        public string SupplierCity
        {
            get; set;
        }

        public string SupplierCountryCode
        {
            get; set;
        }

        public string SupplierProvinceCode
        {
            get; set;
        }

        public int? ProductSupplierId
        {
            get; set;
        }
        public string MidFactory
        {
            get; set;
        }
        public string MultiBarCodes { get; set; }
        public string Variants { get; set; }
    }
}
