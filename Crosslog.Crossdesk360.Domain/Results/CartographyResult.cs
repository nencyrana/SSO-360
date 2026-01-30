namespace Crosslog.Crossdesk360.Domain.Results
{
    public class CartographyResult
    {
        public class DeliveryAddress
        {
            public int DeliveryAddressId { get; set; }
            public int? CustomerId { get; set; }
            public string CustomerNumber { get; set; }
            public string OrderNumber { get; set; }
            public string Address1 { get; set; }
            public string City { get; set; }
            public string ZipCode { get; set; }
            public string LastName { get; set; }
            public string FirstName { get; set; }
            public string Address2 { get; set; }
            public string Address3 { get; set; }
            public string Country { get; set; }
            public string Phone1 { get; set; }
            public string Phone2 { get; set; }
            public string Phone3 { get; set; }
            public string Email { get; set; }
            public string CorporateName { get; set; }
            public string DoorEntryCode { get; set; }
            public string Stairwell { get; set; }
            public string Floor { get; set; }
            public string Date { get; set; }
            public string TimeSlot { get; set; }
            public string Comments { get; set; }
            public string Province { get; set; }
            public string FlagCompany { get; set; }
            public string TourName { get; set; }
            public string MobilePhone { get; set; }
            public string PickupPointNumber { get; set; }
            public string PickupPointNumberInitial { get; set; }
            public string IdentityCardNumber { get; set; }
            public string Siret { get; set; }
        }

        public class PickupPointSelectionBusinessResult
        {
            public string Code { get; set; }
            public string PickupPointNumber { get; set; }
            public string CarrierCode { get; set; }
            public string Name { get; set; }
            public string Address1 { get; set; }
            public string Address2 { get; set; }
            public string Address3 { get; set; }
            public string Address4 { get; set; }
            public string PostalCode { get; set; }
            public string City { get; set; }
            public string State { get; set; }
            public string CountryCode { get; set; }
            public string PositionX { get; set; }
            public string PositionY { get; set; }
            public string CashOnDelivery { get; set; }
            public string Type { get; set; }
        }

    }
}
