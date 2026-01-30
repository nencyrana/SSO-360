using Crosslog.Crossdesk360.Domain.Models;
using System.Text.Json.Serialization;

namespace Crosslog.Crossdesk360.Domain.Results
{
    public class ParcelBusinessResult
    {
        public string TrackingNumber { get; set; }
        public string TrackingUrl { get; set; }
        public string PackNumber { get; set; }
        public string AccountCode { get; set; }
        public Guid DocumentId { get; set; }
        [System.Xml.Serialization.XmlElement(DataType = "base64Binary")]
        public byte[] DocumentContent { get; set; }
        public string BarCode { get; set; }
        public int PackCounter { get; set; }
        public string SecondaryTrackingNumber { get; set; }
        public string CarrierServiceCode { get; set; }
        public OrderDocument[] OrderDocuments { get; set; }
        public Documents[] Documents { get; set; }
    }

    public class Documents
    {
        public Guid DocumentId { get; set; }
        public string DocumentType { get; set; }
    }

    public class DocumentResult
    {
        public Guid Id { get; set; }
        public Guid? DocumentTypeId { get; set; }
        public Guid? DocumentFormatId { get; set; }
        public byte[] Content { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsTemporary { get; set; }
        public string Subject { get; set; }
    }

    public class FinalCustomerResult
    {
        public string Code { get; set; }
        public string CompanyName { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }
        public string AccessCode { get; set; }
        public string Comment { get; set; }
        public string PickupPointNumber { get; set; }
    }

    public class XLCarrierFinalCustomerBusinessResult
    {
        public string CustomerCode { get; set; }
        public string CompanyName { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }
        public string AccessCode { get; set; }
        public string Comment { get; set; }
        public string PickupPointCode { get; set; }
    }
    public class XLCarrierCustomerOrderBusinessResult
    {
        public BillingCustomerBusinessResult BillingCustomer { get; set; }
        public string OrderNumber { get; set; }
        public string OrderNumberMother { get; set; }
        public string CustomerBillNumber { get; set; }
        public string BillingTypeCode { get; set; }
        public string Brand { get; set; }
        public string EORINumber { get; set; }
        public string VATNumber { get; set; }
        public string Language { get; set; }
        public string Currency { get; set; }
        public decimal OrderWeight { get; set; }
        public decimal DiscountTaxRate { get; set; }
        public decimal DiscountAmountExcludingTax { get; set; }
        public decimal FreightTaxRate { get; set; }
        public decimal FreightAmountExcludingTax { get; set; }
        public decimal TotalAmountExcludingTax { get; set; }
        public int PackCount { get; set; }
        public XLCarrierFinalCustomerBusinessResult FinalCustomer { get; set; }
        public string CustomerCode { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime OrderShipmentDate { get; set; }
        public DateTime? AppointmentDate { get; set; }
        public DateTime? AppointmentDateMax { get; set; }
        public XLCarrierExpeditorBusinessResult Expeditor { get; set; }
        public string Description { get; set; }
        public Guid? InvoiceDocumentId { get; set; }
        public List<XLParameterBusinessResult> Parameters { get; set; }
        public Guid? EstablishmentBackId { get; set; }
        public string ExternalNumber { get; set; }
    }

    public class XLCarrierExpeditorBusinessResult
    {
        public string CompanyName { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string CountryCode { get; set; }
        public string State { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class BillingCustomerBusinessResult
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string CompanyName { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string CountryCode { get; set; }
        public CountryBusinessResult Country { get; set; }
        public string PhoneNumber { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }
    }

    public class CountryBusinessResult
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string CodeIso3Digit { get; set; }
        public string CodeIso3Char { get; set; }
        public string Zone { get; set; }
        public string ZipCodeRegex { get; set; }
        public string DiallingCode { get; set; }
    }

    public class XLCarrierShippingServiceBusinessResult
    {
        public Guid CarrierId { get; set; }
        public Guid CarrierServiceId { get; set; }
        public string CarrierServiceCode { get; set; }
        public string CarrierServiceOptionCode { get; set; }
    }

    public class XLParameterBusinessResult
    {
        public string ParameterName { get; set; }
        public string ParameterValue { get; set; }
    }

    public class XLCarrierPackBusinessResult
    {
        public decimal Weight { get; set; }
        public decimal? WeightTransmittedToCarrier { get; set; }
        public decimal Volume { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public decimal Length { get; set; }
        public decimal InsuranceAmount { get; set; }
        public int DangerousGoods { get; set; }
        public decimal CashOnDeliveryAmount { get; set; }
        public int OrderPackNumber { get; set; }
        public List<XLCarrierPackRetailBusinessResult> PackRetails { get; set; }
    }

    public class XLCarrierPackRetailBusinessResult
    {
        public string Code { get; set; }
        public string Label { get; set; }
        public int Quantity { get; set; }
        public int DangerousGoods { get; set; }
        public string OriginCountry { get; set; }
        public string CustomsNomenclature { get; set; }
        public int OrderLineNumber { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountedUnitPrice { get; set; }
        public decimal TvaRate { get; set; }
        public decimal UnitWeight { get; set; }
        public string DangerousIdentificationNumber { get; set; }
        public string DangerousRiskSymbol { get; set; }
        public string DangerousTechnicalName { get; set; }
        public string DangerousPackingInstruction { get; set; }
    }

    public class TransportPlanEvaluatedResultd
    {
        public int CustomerId { get; set; }
        public string CmsCarrierServiceCode { get; set; }
        public string CrosslogCarrierServiceCode { get; set; }

        public decimal Weight { get; set; }
        public decimal PackWeightMax { get; set; }
        public decimal PackVolumeMax { get; set; }
        public decimal PackCount { get; set; }
        public decimal PackHeightMax { get; set; }
        public decimal PackLengthMax { get; set; }
        public decimal PackWidthMax { get; set; }
        public decimal PackDeveloppedMax { get; set; }
        public decimal Price { get; set; }
        public string Zipcode { get; set; }
        public bool HavePhone { get; set; }
        public string OrderNatureCode { get; set; }
        public string BrandCode { get; set; }
        public string[] PackageTypeLabel { get; set; }
        public string CurrentDayOfWeek { get; set; }
        public string LanguageCode { get; set; }
        public bool HaveMail { get; set; }
        public bool HaveCompany { get; set; }
        public string City { get; set; }
        public string CountryCode { get; set; }
        public string Incoterm { get; set; }
        public string OriginCountryCode { get; set; }
        public string OriginCity { get; set; }
        public string OriginZipCode { get; set; }
        public string[] ProductCodes { get; set; }
        public int OrderLinesCount { get; set; }
        public int ProductsCount { get; set; }
        public string[] ProductCategoryCodes { get; set; }
        public string[] ProductNatureCodes { get; set; }
        public string[] ProductFamilyCodes { get; set; }
        public string[] ProductSizes { get; set; }
        public string TimeOfPacking { get; set; }
        public bool IsManualOrder { get; set; }
        public bool IsNewOder { get; set; }
        public bool IsPacking { get; set; }
    }

    //[Serializable]
    public class TransportplanRuleResult
    {
        [JsonIgnore]
        public int CustomerTransportPlanRuleId { get; set; }
        [JsonIgnore]
        public int CustomerId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public List<TransportplanStructuredCondition> StructuredConditions { get; set; } = new List<TransportplanStructuredCondition>();
        public List<TransportplanAction> Actions { get; set; } = new List<TransportplanAction>();
    }

    //[Serializable]
    public class TransportplanStructuredCondition
    {
        public int StructuredConditionId { get; set; }
        public int CustomerTransportPlanRuleId { get; set; }
        public string PropertyName { get; set; }
        public string Operator { get; set; }
        public object Value { get; set; }
        public string Priority { get; set; }
    }

    //[Serializable]
    public class TransportplanAction
    {
        public int ActionId { get; set; }
        public string Field { get; set; }
        public string Value { get; set; }
    }

    public class PickupPointBusinessResult
    {
        public Guid PickupPointId { get; set; }
        public Guid CarrierId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string Address4 { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public Guid CountryId { get; set; }
        public CountryBusinessResult Country { get; set; }
        public string Comment { get; set; }
        public string PositionX { get; set; }
        public string PositionY { get; set; }
        public string CloseBegin { get; set; }
        public string CloseFinish { get; set; }
        public Guid ScheduleId { get; set; }
        public bool Active { get; set; }
        public bool Updated { get; set; }
    }
}