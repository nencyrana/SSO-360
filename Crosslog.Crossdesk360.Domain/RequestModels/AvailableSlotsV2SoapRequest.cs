namespace Crosslog.Crossdesk360.Domain.RequestModels
{
    public class AvailableSlotsV2SoapRequest
    {
        public string CarrierCode
        {
            get;
            set;
        }

        public DateTime PickupDate
        {
            get;
            set;
        }

        public int TotalQuantity
        {
            get;
            set;
        }

        public decimal TotalWeight
        {
            get;
            set;
        }

        public string SpecialInstruction
        {
            get;
            set;
        }

        public Guid BrandId
        {
            get;
            set;
        }
    }
}
