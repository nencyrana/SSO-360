using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetOrders
{
    public class GetOrdersResult
    {
        public int OrderId
        {
            get; set;
        }
        public List<OrderLineResult> LinesFull
        {
            get; set;
        }
        public List<ProductResult> Products { get; set; }
        public List<ProductBundleResult> ProductBundles
        {
            get; set;
        }
        public string OrderNumber
        {
            get; set;
        }
        public string ExternalNumber
        {
            get; set;
        }
        public string OrderNumberMother
        {
            get; set;
        }
        public DateTime? OrderDate
        {
            get; set;
        }
        public DateTime? AppointmentDate
        {
            get; set;
        }
        public DateTime? PreparationDate
        {
            get; set;
        }
        public string OrderGroupId
        {
            get; set;
        }
        public string CarrierCode
        {
            get; set;
        }
        public string? CarrierName
        {
            get; set;
        }
        public string ExternalCarrierCode
        {
            get; set;
        }
        public string ServiceCode
        {
            get; set;
        }
        public string CarrierOptionCode
        {
            get; set;
        }

        public string StateCode
        {
            get; set;
        }
        public string StateText
        {
            get; set;
        }
        public string OrderState
        {
            get; set;
        }
        public string StateGlobalCode
        {
            get; set;
        }
        public string DocumentUrl
        {
            get; set;
        }
        public int LockCode
        {
            get; set;
        }

        public int CustomerId
        {
            get; set;
        }

        public string CustomerCode
        {
            get; set;
        }
        public string FinalCustomerNumber
        {
            get; set;
        }
        public string GaugeUnit
        {
            get; set;
        }
        public decimal Gauge
        {
            get; set;
        }
        public string BrandCode
        {
            get; set;
        }
        public int BrandId
        {
            get; set;
        }
        public string BrandName
        {
            get; set;
        }
        public string Language
        {
            get; set;
        }
        public string CommercialMessage
        {
            get; set;
        }
        public int GiftFlag
        {
            get; set;
        }
        public string GiftMessage
        {
            get; set;
        }
        public int GiftPackageType
        {
            get; set;
        }
        public int PackagingInstructionId
        {
            get; set;
        }
        public string Comment
        {
            get; set;
        }

        public string Nature
        {
            get; set;
        }
        public string DocumentsPrinted
        {
            get; set;
        }
        public string OrigineCode
        {
            get; set;
        }
        public string Service1
        {
            get; set;
        }
        public int AuthenticationUserId
        {
            get; set;
        }
        public DateTime CreatedDate
        {
            get; set;
        }
        public DateTime DeliveryDate
        {
            get; set;
        }
        public string PickupPointPassword
        {
            get; set;
        }
        public int DangerousGoods
        {
            get; set;
        }
        public int Priority
        {
            get; set;
        }
        public int? MonitorState
        {
            get; set;
        }

        public string Channel
        {
            get; set;
        }
        public int PlanningBlocked
        {
            get; set;
        }
        public DateTime? RunLogisticDate
        {
            get; set;
        }
        public int? RunLogisticPriority
        {
            get; set;
        }
        public int PartialExpedition
        {
            get; set;
        }

        public string ShippingBillTypeCode
        {
            get; set;
        }

        public string AuthorizationNumber
        {
            get; set;
        }
        public string AuthorizationNumberPallet
        {
            get; set;
        }
        public DeliveryAddressResult DeliveryAddress
        {
            get; set;
        }
        public BillingAddressResult BillingAddress
        {
            get; set;
        }
        public BillingAttributeResult BillingAttribute
        {
            get; set;
        }
        public ExpeditorResult Expeditor
        {
            get; set;
        }
        public string EstimatedDelay
        {
            get; set;
        }
        public List<OrderLineResult> Lines
        {
            get; set;
        }

        public List<EventResult> Events
        {
            get; set;
        }

        public List<PackResult> Packs
        {
            get; set;
        }
        public int PacksNumber
        {
            get; set;
        }
        public List<LitigeResult> Litiges
        {
            get; set;
        }
        //public CarrierPlateform.PickupPoint PickupPoint
        //{
        //    get; set;
        //}
        public List<DocumentGridResult> Documents
        {
            get; set;
        }
        public List<ParameterResult> Parameters
        {
            get; set;
        }
        public List<ItemListResult> CustomerCarrierParameters
        {
            get; set;
        }
        public GetOrdersResult[] LinkedOrders
        {
            get; set;
        }
        public List<LogisticProcedureResult> LogisticProcedures
        {
            get; set;
        }
        public string SaleCode
        {
            get; set;
        }
        public string IsDocumentUrlInvoice
        {
            get; set;
        }
        public string? ZipCode { get; set; }
        public string? LastName { get; set; }
        public string? CorporateName { get; set; }
        public GetOrdersResult()
        {
            DeliveryAddress = new DeliveryAddressResult();
            BillingAddress = new BillingAddressResult();
            BillingAttribute = new BillingAttributeResult();
        }

        public class ExpeditorResult
        {
            public string CompagnyName
            {
                get; set;
            }
            public string Name
            {
                get; set;
            }
            public int Type
            {
                get; set;
            }
            public string LastName
            {
                get; set;
            }
            public string Address
            {
                get; set;
            }
            public string Address2
            {
                get; set;
            }
            public string Address3
            {
                get; set;
            }
            public string ZipCode
            {
                get; set;
            }
            public string City
            {
                get; set;
            }
            public string Province
            {
                get; set;
            }
            public string Country
            {
                get; set;
            }
            public string PhoneNumber
            {
                get; set;
            }
        }

        public class ParameterResult
        {
            public string Key
            {
                get; set;
            }
            public string Value
            {
                get; set;
            }
            public string Group
            {
                get; set;
            }
        }

        public class BillingAttributeResult
        {
            public decimal TotalItems
            {
                get; set;
            }
            public decimal TotalItemsHT
            {
                get; set;
            }
            public decimal TotalItemsDiscount
            {
                get; set;
            }
            public decimal TotalItemsDiscountHT
            {
                get; set;
            }
            public string DiscountTvaCode
            {
                get; set;
            }
            public decimal Discount
            {
                get; set;
            }
            public decimal DiscountHT
            {
                get; set;
            }
            public decimal? DiscountTaxRate
            {
                get; set;
            }
            public string CarrierTvaCode
            {
                get; set;
            }
            public decimal ShipmentPrice
            {
                get; set;
            }
            public decimal ShipmentPriceHT
            {
                get; set;
            }
            public decimal? ShipmentPriceTaxRate
            {
                get; set;
            }
            public decimal TotalOrder
            {
                get; set;
            }
            public decimal TotalOrderHT
            {
                get; set;
            }
            public string Currency
            {
                get; set;
            }
            public int CustomerBillNumber
            {
                get; set;
            }
            public decimal TotalWeee
            {
                get; set;
            }
            public string BillType
            {
                get; set;
            }
            public decimal CodAmount
            {
                get; set;
            }
            public string DdpFlag
            {
                get; set;
            }
        }

        public class DeliveryAddressResult : AddressResult
        {

            public int DeliveryAddressId
            {
                get; set;
            }
            public string DoorEntryCode
            {
                get; set;
            }
            public string Floor
            {
                get; set;
            }
            public string Comments
            {
                get; set;
            }
            public string Stairwell
            {
                get; set;
            }
            public string PickupPointNumber
            {
                get; set;
            }
            public string PickupPointName
            {
                get; set;
            }
            public string PickupPointAddress1
            {
                get; set;
            }
            public string PickupPointAddress2
            {
                get; set;
            }
            public string PickupPointZipCode
            {
                get; set;
            }
            public string PickupPointCity
            {
                get; set;
            }
            public string PickupPointCountry
            {
                get; set;
            }
            public string IdentityCardNumber
            {
                get; set;
            }
            public string Siret
            {
                get; set;
            }
            public int FlagCompany
            {
                get; set;
            }
            public decimal InsuranceValue
            {
                get; set;
            }
        }

        public class BillingAddressResult : AddressResult
        {

            public int BillingAddressId
            {
                get; set;
            }
        }

        public class AddressResult
        {
            public string LastName
            {
                get; set;
            }
            public string FirstName
            {
                get; set;
            }
            public string Address1
            {
                get; set;
            }
            public string Address2
            {
                get; set;
            }
            public string Address3
            {
                get; set;
            }
            public string ZipCode
            {
                get; set;
            }
            public string City
            {
                get; set;
            }
            public string Province
            {
                get; set;
            }
            public string Country
            {
                get; set;
            }
            public string Email
            {
                get; set;
            }
            public string Phone1
            {
                get; set;
            }
            public string Phone2
            {
                get; set;
            }
            public string Phone3
            {
                get; set;
            }
            public string MobilePhone
            {
                get; set;
            }
            public string CorporateName
            {
                get; set;
            }
        }

        public class OrderLineResult
        {
            public long OrderLineId
            {
                get; set;
            }
            public int OriginalQuantity
            {
                get; set;
            }
            public int OriginalBundleQuantity
            {
                get; set;
            }
            public int OriginalReservedQuantity
            {
                get; set;
            }
            public int ProductId
            {
                get; set;
            }
            public string Code
            {
                get; set;
            }
            public string BarCode
            {
                get; set;
            }
            public string Label
            {
                get; set;
            }
            public string ProductType
            {
                get; set;
            }
            public string ProductFamily
            {
                get; set;
            }
            public int Quantity
            {
                get; set;
            }
            public int InitialQuantity
            {
                get; set;
            }
            public int ReservedQuantity
            {
                get; set;
            }
            public int ReturnQuantity
            {
                get; set;
            }
            public int SentQuantity
            {
                get; set;
            }
            public int BundleQuantity
            {
                get; set;
            }
            public int Preparation
            {
                get; set;
            }
            public int BoxPreparation
            {
                get; set;
            }
            public int SequentialNumber
            {
                get; set;
            }
            public decimal Price
            {
                get; set;
            }
            public List<LocationMobileResult> Locations
            {
                get; set;
            }
            public decimal UnitPriceTTC
            {
                get; set;
            }
            public decimal UnitPriceHT
            {
                get; set;
            }
            public decimal? DiscountedUnitPriceTTC
            {
                get; set;
            }
            public decimal? DiscountedUnitPriceHT
            {
                get; set;
            }
            public decimal? TvaRate
            {
                get; set;
            }
            public int? CodeTVA
            {
                get; set;
            }
            public decimal WeeeAmount
            {
                get; set;
            }
            public decimal? UnitWeight
            {
                get; set;
            }
            public int LotManaged
            {
                get; set;
            }
            public string Instruction
            {
                get; set;
            }
            public string Nature
            {
                get; set;
            }
            public string ExternalCode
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

            public int Serial
            {
                get; set;
            }

            public int EcartQuantity
            {
                get
                {
                    return InitialQuantity - Quantity;
                }
            }
            public int CurrentQuantity { get; set; }
            public string? ProductCode { get; set; }

            public Domain.Models.Product ProductInformation
            {
                get; set;
            }

            public List<OrderLineComplement> OrderlineComplements
            {
                get; set;
            }

            public List<OrderLineLotResult> OrderLineLotResult
            {
                get; set;
            }

            //public GlobalCustomer.Orderserialnumber[] Orderserialnumbers
            //{
            //    get; set;
            //}

            //public GlobalCustomer.Pickinglot[] PickingLots
            //{
            //    get; set;
            //}
        }
        public class OrderLineLotResult
        {
            public int ProductLotId
            {
                get; set;
            }
            public string LotNumber
            {
                get; set;
            }
            public int Quantity
            {
                get; set;
            }
            public DateTime? ExpirationDate
            {
                get; set;
            }
            public string Location
            {
                get; set;
            }
        }

        public class EventResult
        {
            public int Id
            {
                get; set;
            }
            public string Code
            {
                get; set;
            }
            public string OrderNumber
            {
                get; set;
            }
            public DateTime Date
            {
                get; set;
            }
            public string State
            {
                get; set;
            }
            public string StateGlobal
            {
                get; set;
            }
            public string LabelState
            {
                get; set;
            }
            public string Comment
            {
                get; set;
            }
            public string Login
            {
                get; set;
            }
            public int NotificationSms
            {
                get; set;
            }
            public int NotificationEmail
            {
                get; set;
            }
            public string LockCode
            {
                get; set;
            }
        }

        public class PackResult
        {
            public string PackNumber
            {
                get; set;
            }
            public string TrackingNumber
            {
                get; set;
            }
            public string? TrackingNumberLink
            {
                get; set;
            }
            public string? PackStateLabel
            {
                get; set;
            }
            public string? TrackingUrl
            {
                get; set;
            }
            public string? CarrierName
            {
                get; set;
            }
            public Guid? ParcelId
            {
                get; set;
            }
            public string? ParcelIdText
            {
                get; set;
            }
            public string? ParcelBarCode
            {
                get; set;
            }
            public string? State
            {
                get; set;
            }
            public decimal? Poids
            {
                get; set;
            }
            public decimal? PoidsTransporteur
            {
                get; set;
            }
            public decimal? PackAmount
            {
                get; set;
            }
            public decimal InsuranceValue
            {
                get; set;
            }
            public int MasterPackId
            {
                get; set;
            }
            public int TruckId
            {
                get; set;
            }

            public int Counter
            {
                get; set;
            }
            public DateTime? ShippingDate
            {
                get; set;
            }
            public string ShippingMode
            {
                get; set;
            }
            public string ShippingName
            {
                get; set;
            }
            public int? HouseAirWaybillId
            {
                get; set;
            }
            public int? CustomsState
            {
                get; set;
            }
            public int? MasterAirWaybillId
            {
                get; set;
            }
            public string? MasterAirWaybillCode
            {
                get; set;
            }
            public string? HouseAirWaybillCode
            {
                get; set;
            }
            public string? HouseAirWaybillBookingNumber
            {
                get; set;
            }
            public string? PackInformation1
            {
                get; set;
            }
            public string? PackInformation2
            {
                get; set;
            }
            public string? PackInformation3
            {
                get; set;
            }
            public DateTime? ReturnCreatedDate
            {
                get; set;
            }
            public DateTime? ReturnUsageDate
            {
                get; set;
            }
            public int PackId
            {
                get; set;
            }
            public string? Pod
            {
                get; set;
            }
            public DateTime? ReturnDeliveryDate
            {
                get; set;
            }
            public List<PackRetailResult> PackRetailEntities
            {
                get; set;
            }

            public class PackRetailResult
            {
                public string ProductCode
                {
                    get; set;
                }
                public int Quantity
                {
                    get; set;
                }
                public string ProductBarCode
                {
                    get; set;
                }
            }
        }

        public class LitigeResult
        {
            public int? ClaimId
            {
                get; set;
            }
            public DateTime? CreatedDate
            {
                get; set;
            }
            public DateTime? UpdatedDate
            {
                get; set;
            }
            public string? PackNumber
            {
                get; set;
            }
            public string? State
            {
                get; set;
            }
            public string? Login
            {
                get; set;
            }
            public string? Comment
            {
                get; set;
            }
            public int? Number
            {
                get; set;
            }
        }

        public class PickUpPointAddressResult
        {
            public string OrderNumber
            {
                get; set;
            }
            public string Number
            {
                get; set;
            }
            public string Name
            {
                get; set;
            }
            public string Address1
            {
                get; set;
            }
            public string Address2
            {
                get; set;
            }
            public string Address3
            {
                get; set;
            }
            public string ZipCode
            {
                get; set;
            }
            public string City
            {
                get; set;
            }
            public string Country
            {
                get; set;
            }
            public string Group
            {
                get; set;
            }
            public string Agency
            {
                get; set;
            }
            public string Shuttle
            {
                get; set;
            }
        }

        public class ProductBundleResult
        {
            public ProductResult ProductBundle { get; set; }
            public List<BundleCompositionResult> BundleComposition { get; set; }
            public class BundleCompositionResult
            {
                public string ProductCode { get; set; }
                public int Quantity { get; set; }
            }
        }
        public class DocumentGridResult
        {
            public Guid DocumentId
            {
                get; set;
            }
            public string Type
            {
                get; set;
            }
            public int Copies
            {
                get; set;
            }
            public string TemporaryPackId
            {
                get; set;
            }
            public string Name
            {
                get; set;
            }

            public DocumentGridResult()
            {

            }
        }
        public class ItemListResult
        {
            public string Id { get; set; }
            public string Label { get; set; }

            public ItemListResult()
            {
            }

            public ItemListResult(string txt, string value)
            {
                Id = value;
                Label = txt;
            }
        }
        public class LogisticProcedureResult
        {
            public string Code
            {
                get; set;
            }
            public string Label
            {
                get; set;
            }
            public string Description
            {
                get; set;
            }
            public string Type
            {
                get; set;
            }
        }

    }
    public class BrandResult
    {
        public int BrandId
        {
            get; set;
        }
        public Guid BrandGuid
        {
            get; set;
        }
        public int Active
        {
            get; set;
        }
        public int CustomerId
        {
            get; set;
        }
        public Guid CustomerGuid
        {
            get; set;
        }
        public Guid EstablishmentBackId
        {
            get; set;
        }
        public string Address
        {
            get; set;
        }
        public string ZipCode
        {
            get; set;
        }
        public string City
        {
            get; set;
        }
        public string PhoneNumber
        {
            get; set;
        }
        public int LanguageId
        {
            get; set;
        }
        public string Code
        {
            get; set;
        }
        public string Label
        {
            get; set;
        }
        public string WebSiteUrl
        {
            get; set;
        }
        public string InvoiceCounterId
        {
            get; set;
        }
        public string LogoFileName
        {
            get; set;
        }
        public string LogoFileExtension
        {
            get; set;
        }
        public string DocumentDistributionText
        {
            get; set;
        }
        public string DocumentLegalText
        {
            get; set;
        }
        public string DocumentFooterText
        {
            get; set;
        }
        public string GiftCardFontName
        {
            get; set;
        }
        public int? GiftCardFontSize
        {
            get; set;
        }
        public int? GiftCardTextPositionLeft
        {
            get; set;
        }
        public int? GiftCardTextPositionTop
        {
            get; set;
        }
        public string GiftCardWidth
        {
            get; set;
        }
        public string GiftCardHeight
        {
            get; set;
        }
        public string ReturnMailTitle
        {
            get; set;
        }
        public string ReturnMailSignature
        {
            get; set;
        }
        public string EmailNotification
        {
            get; set;
        }
        public int CarrierCollectId
        {
            get; set;
        }
    }
    public class StandardListResult
    {
        public string Id { get; set; }
        public string Label { get; set; }
        public string Information { get; set; }
        [NotMapped]
        public string ShippingDate { get; set; }
    }
    public class ProductResult
    {
        public int ProductId { get; set; }
        public int CustomerId { get; set; }
        public string? ProductCode { get; set; }
        public string? SubFamily { get; set; }
        public int Quantity { get; set; }
        public int QuantityReserve { get; set; }
        public int QuantityReceipt { get; set; }
        public int QuantityRebut { get; set; }
        public int? SecurityQuantity { get; set; }
        public bool SerialNumber
        {
            get; set;
        }
        public int? ProductAssortmentId
        {
            get; set;
        }
        public int? ProductBillingType
        {
            get; set;
        }
        public int? ProductBillingTypeId
        {
            get; set;
        }
        public int PreparationInstruction { get; set; }
        public decimal UnitPriceTTC { get; set; }
        public int CodeTVA { get; set; }
        public string? BarCode { get; set; }
        public string? Color { get; set; }
        public string? Description { get; set; }
        public decimal AlcoholVolume
        {
            get; set;
        }
        public decimal GasVolume
        {
            get; set;
        }
        public int AlertThreshold
        {
            get; set;
        }
        public string? Comment
        {
            get; set;
        }
        public int? ExpiredDay
        {
            get; set;
        }
        public string? MidFactory
        {
            get; set;
        }
        public string? Title { get; set; }
        public string? ProductType { get; set; }
        public string? PictureUrl { get; set; }
        public string? Nature { get; set; }
        [NotMapped]
        public bool HaveLot { get; set; }
        public decimal? Weight { get; set; }
        public string? Size { get; set; }
        public decimal? CalculatedWeight { get; set; }
        public string? ProductTypeCategory { get; set; }
        public string? Family { get; set; }
        public string? CustomsNomenclature { get; set; }
        public string? OriginCountry { get; set; }
        public decimal WeeeAmount { get; set; }
        public decimal? TvaRate { get; set; }
        public string? ProductCodeSecondary { get; set; }
        public string? BarCodeInternal { get; set; }
        public string? ProductCodeExternal { get; set; }
        public string? ProductName { get; set; }
        public string? ProductLifeCycleCode { get; set; }
        public string? CategoryTypeCode { get; set; }
        public decimal? UnitPurchasePrice { get; set; }
        [NotMapped]
        public bool ForceLotManagementUpdate { get; set; }
        public bool? ProductCustomerHaveLot { get; set; }
        public string? DangerousIdentificationNumber { get; set; }
        public string? DangerousRiskSymbol { get; set; }
        public string? DangerousTechnicalName { get; set; }
        public string? DangerousPackingInstruction { get; set; }
        public string? SupplierCountryCode { get; set; }
        public string? SupplierProvinceCode { get; set; }
        public int? ProductSupplierId { get; set; }
        public int Reconditioning
        {
            get; set;
        }
        public string? SupplierCode { get; set; }
        public string? SupplierName { get; set; }
        public string? SupplierAddress1 { get; set; }
        public string? SupplierAddress2 { get; set; }
        public string? SupplierAddress3 { get; set; }
        public string? SupplierZipCode { get; set; }
        public string? SupplierCity { get; set; }
        public bool? MultiPack
        {
            get; set;
        }
        public string? Model
        {
            get; set;
        }
        public decimal? Height
        {
            get; set;
        }
        public decimal? Width
        {
            get; set;
        }
        public decimal? Length
        {
            get; set;
        }
        public int Besoin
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
        public string? PackageCode
        {
            get; set;
        }
        public string PickingSector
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
        public string ProductLocationType
        {
            get; set;
        }
        public int PickingQuantity
        {
            get; set;
        }
        [NotMapped]
        public List<ProductBundle>? ProductBundles { get; set; } = new List<ProductBundle>();
        [NotMapped]
        public List<ProductVariant>? ProductVariants { get; set; } = new List<ProductVariant>();
        public List<LocationMobileResult> LocationMobileResult { get; set; } = new List<LocationMobileResult>();
        public List<ProductComponentResult> ProductComponents { get; set; }
        public string? MultiBarCodes { get; set; }
        public string? Variants { get; set; }
        public List<string> SerialNumbers { get; set; }
        public List<ParcellingPickingLotEntity> Pickinglots { get; set; }

    }
    public class XLFlowPackResult
    {
        public class PackRetailResult
        {
            public string ProductCode
            {
                get;
                set;
            }
            public int ProductQuantity
            {
                get;
                set;
            }
            public string ProductCustomsNomenclature
            {
                get;
                set;
            }
            public string ProductOriginCountry
            {
                get;
                set;
            }
            [DataMember(IsRequired = false)]
            [DefaultValue(typeof(System.Decimal), "0")]
            public decimal ProductUnitWeight
            {
                get; set;
            }
        }
        public decimal Weight
        {
            get; set;
        }
        public decimal InsuranceAmount
        {
            get; set;
        }
        public string PackageInformation1
        {
            get; set;
        }
        public string PackageInformation2
        {
            get; set;
        }
        public List<PackRetailResult> Retails
        {
            get;
            set;
        }
    }
    public class PrintData
    {
        public PrintData(string PrinterUrl, string PrinterName)
        {
            DoPrint = true;
            this.PrinterUrl = PrinterUrl;
            this.PrinterName = PrinterName;
        }
        public bool DoPrint;
        public string PrinterUrl;
        public string PrinterName;
    }
    public class ProductComponentResult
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
}
