using Crosslog.Crossdesk360.Common.Shared;
using Microsoft.AspNetCore.Http;
using static Crosslog.Crossdesk360.Common.Shared.Consts;

namespace Crosslog.Crossdesk360.Common.DI
{
    internal static class HeaderExtensions
    {
        public static string Get(this IHeaderDictionary? headers, string headerName)
        {
            return headers != null && headers.TryGetValue(headerName, out var value)
            ? value.ToString()
            : string.Empty;
        }

        public static string GetAuthToken(this IHeaderDictionary? headers, string headerName)
        {
            string? headerValue = headers.Get(headerName)?.Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase);

            return !string.IsNullOrEmpty(headerValue)
                ? headerValue
                : string.Empty;
        }

        public static int GetCustomerId(this IHeaderDictionary? headers)
        {
            string? headerValue = headers.Get(Consts.Headers.CustomerId);

            if (string.IsNullOrEmpty(headerValue))
            {
                throw new CustomException("CustomerId header is missing.", (int)emCustomErrorCode.CustomerIdMissing);
            }

            return int.TryParse(headerValue, out int id)
                ? id
                : throw new CustomException("Invalid CustomerId.", (int)emCustomErrorCode.InvalidCustomerId);
        }

        public static int GetOrDefaultCustomerId(this IHeaderDictionary? headers)
        {
            string? headerValue = headers.Get(Consts.Headers.CustomerId);

            if (string.IsNullOrEmpty(headerValue))
            {
                return 0;
            }

            return int.TryParse(headerValue, out int id)
                ? id
                : throw new CustomException("Invalid CustomerId.", (int)emCustomErrorCode.InvalidCustomerId);
        }

        public static string? GetSelectedApplication(this IHeaderDictionary? headers)
        {
            string? headerValue = headers.Get(Consts.Headers.SelectedApplication);
            return headerValue;
        }

        public static Guid GetCustomerGuid(this IHeaderDictionary? headers)
        {
            string? headerValue = headers.Get(Consts.Headers.CustomerGuid);

            if (string.IsNullOrEmpty(headerValue))
            {
                throw new CustomException("CustomerGuid header is missing.", (int)emCustomErrorCode.CustomerGuidMissing);
            }

            return Guid.TryParse(headerValue, out Guid guid)
               ? guid
               : throw new CustomException("Invalid CustomerId.", (int)emCustomErrorCode.InvalidCustomerGuid);
        }
    }
}
