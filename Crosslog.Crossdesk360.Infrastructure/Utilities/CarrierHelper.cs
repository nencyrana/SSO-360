namespace Crosslog.Crossdesk360.Infrastructure.Utilities
{
    public static class CarrierHelper
    {
        public static string GetCarrierCodeOptimized(
                            string carrierCode,
                            string countryCode,
                            string email,
                            string mobilePhone,
                            string pickupPointNumber)
            => (carrierCode is "85" or "86") && !string.IsNullOrWhiteSpace(pickupPointNumber)
                ? "90"
                : carrierCode;

    }
}
