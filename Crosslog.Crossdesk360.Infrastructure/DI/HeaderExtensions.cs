using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Shared;
using Microsoft.AspNetCore.Http;

namespace Crosslog.Crossdesk360.Infrastructure.DI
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
            string? headerValue = headers.Get(AppConsts.Headers.CustomerId);

            if (string.IsNullOrEmpty(headerValue))
            {
                throw new CustomException("CustomerId header is missing.", (int)emCustomErrorCode.CustomerIdMissing);
            }

            return int.TryParse(headerValue, out int id)
                ? id
                : throw new CustomException("Invalid CustomerId.", (int)emCustomErrorCode.InvalidCustomerId);
        }
    }
}
