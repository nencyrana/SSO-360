namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class CustomerOrderEFQueryResult
    {
        public int LockCode { get; set; }
        public int CustomerId { get; set; }
        public int OrderId { get; set; }
        public string PickupPointPassword { get; set; }
        public string ExternalNumber { get; set; }
        public string CarrierCode { get; set; }
        public string CarrierName { get; set; }
        public string ServiceCode { get; set; }
        public string OrderNumber { get; set; }
        public string OrderNumberMother { get; set; }
        public string StateCode { get; set; }
        public string StateText { get; set; }
        public string BrandCode { get; set; }
        public int BrandId { get; set; }
        public string Language { get; set; }
        public string FinalCustomerNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public string Nature { get; set; }
        public int Priority { get; set; }
        public string ShippingBillTypeCode { get; set; }

        public decimal TotalItems { get; set; }
        public decimal TotalOrder { get; set; }
        public decimal CodAmount { get; set; }
        public string BillType { get; set; }
        public string DdpFlag { get; set; }
        public int CarrierTvaCode { get; set; }
        public decimal ShipmentPriceTaxRate { get; set; }
        public string Currency { get; set; }
        public int CustomerBillNumber { get; set; }
        public decimal Discount { get; set; }
        public string DiscountTvaCode { get; set; }
        public decimal ShipmentPrice { get; set; }
        public decimal TotalItemsDiscount { get; set; }
        public decimal TotalWeee { get; set; }

        public string CommercialMessage { get; set; }
        public string GiftMessage { get; set; }
        public string GiftFlag { get; set; }
        public int GiftPackageType { get; set; }
        public int PackagingInstructionId { get; set; }

        // DeliveryAddress (flattened)
        public string Address1 { get; set; }
        public string City { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MobilePhone { get; set; }
        public string Phone1 { get; set; }
        public string ZipCode { get; set; }
        public string Country { get; set; }
        public string Province { get; set; }
        public string Comments { get; set; }
        public string IdentityCardNumber { get; set; }
        public string Siret { get; set; }
        public string CorporateName { get; set; }
        public decimal Gauge { get; set; }
        public string PickupPointNumber { get; set; }

        // Optional/nullable fields
        public DateTime? AppointmentDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string CarrierOptionCode { get; set; }
        public DateTime? RunLogisticDate { get; set; }
        public short? RunLogisticPriority { get; set; }

        public string AuthorizationNumber { get; set; }
        public string AuthorizationNumberPallet { get; set; }
        public string SaleCode { get; set; }
    }
}
