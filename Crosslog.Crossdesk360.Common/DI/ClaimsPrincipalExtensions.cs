using Crosslog.Crossdesk360.Common.Shared;
using System.Security.Claims;

namespace Crosslog.Crossdesk360.Common.DI
{
    internal static class ClaimsPrincipalExtensions
    {
        public static int GetUserId(this ClaimsPrincipal? principal)
        {
            string? userId = principal?.GetUserDataOf(Consts.ClaimTypes.UserIdClaim);

            return int.TryParse(userId, out int parsedUserId) ?
                parsedUserId :
                0;
        }

        public static string GetUserDataOf(this ClaimsPrincipal? principal, string claimTypes)
        {
            string? userData = principal?.FindFirst(claimTypes)?.Value;

            return !string.IsNullOrEmpty(userData) ?
                userData :
                string.Empty;
        }

        public static List<string> GetRoles(this ClaimsPrincipal? principal, int customerId)
        {
            IEnumerable<Claim>? claims = principal?.Claims;

            if (claims == null || customerId == 0)
                return [];

            return claims
            .Where(c => c.Type == $"{ClaimTypes.Role}_{customerId}")
            .Select(c => c.Value)
            .ToList();
        }

        public static List<string> GetPermissions(this ClaimsPrincipal? principal, int customerId)
        {
            IEnumerable<Claim>? claims = principal?.Claims;

            if (claims == null)
                return [];

            return claims
            .Where(c => c.Type == $"{Consts.ClaimTypes.Permissions}_{customerId}")
            .Select(c => c.Value)
            .ToList();
        }
    }
}
