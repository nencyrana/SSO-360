namespace Crosslog.Crossdesk360.Common.Shared
{
    public static class Consts
    {
        public static class ClaimTypes
        {
            public static readonly string UserIdClaim = "UserId";
            public static readonly string UserName = "UserName";
            public static readonly string Email = "Email";
            public const string IsSuperAdmin = "IsSuperAdmin";
            public static readonly string UserFullName = "UserFullName";
            public const string Permissions = "Permissions";
        }

        public static class Headers
        {
            public static readonly string AccessToken = "Authorization";
            public static readonly string RefreshToken = "RefreshToken";
            public static readonly string Language = "X-Language";
            public static readonly string CustomerId = "Customerid";
            public static readonly string PrinterDocumentName = "FormatA4";
            public static readonly string PrinterParcelName = "Etiquette";
            public static readonly string PrinterSpecialName = "Speciaux";
            public static readonly string CustomerGuid = "Customerguid";
            public static readonly string SelectedApplication = "Selected-application";
        }

        public enum emCustomErrorCode
        {
            CustomerIdMissing = 440,
            InvalidCustomerId = 441,
            CustomerGuidMissing = 442,
            InvalidCustomerGuid = 443
        }
    }
}
