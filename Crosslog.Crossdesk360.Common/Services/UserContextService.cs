using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.DI;
using Crosslog.Crossdesk360.Common.Shared;
using Microsoft.AspNetCore.Http;
using System.Globalization;
using static Crosslog.Crossdesk360.Common.Shared.Consts;

namespace Crosslog.Crossdesk360.Common.Services
{
    public class UserContextService : IUserContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserContextService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public bool IsAuthenticated => _httpContextAccessor
            .HttpContext?
            .User
            .Identity?
            .IsAuthenticated ?? false;

        public int UserId => _httpContextAccessor
            .HttpContext?
            .User
            .GetUserId() ?? 0;

        public string Email => _httpContextAccessor
            .HttpContext?
            .User
            .GetUserDataOf(Consts.ClaimTypes.Email) ?? string.Empty;

        public bool IsSuperAdmin => _httpContextAccessor
            .HttpContext?
            .User
            .GetUserDataOf(Consts.ClaimTypes.IsSuperAdmin) == "1";

        public string UserName => _httpContextAccessor
            .HttpContext?
            .User
            .GetUserDataOf(Consts.ClaimTypes.UserName) ?? string.Empty;

        public string UserFullName => _httpContextAccessor
            .HttpContext?
            .User
            .GetUserDataOf(Consts.ClaimTypes.UserFullName) ?? string.Empty;

        public DateTime? ExpirationTime
        {
            get
            {
                var expirationClaim = _httpContextAccessor.HttpContext?
                    .User
                    .FindFirst("exp");

                if (expirationClaim != null && long.TryParse(expirationClaim.Value, out long expUnixTime))
                {
                    return DateTimeOffset.FromUnixTimeSeconds(expUnixTime).DateTime;
                }

                return null;
            }
        }

        public string AccessToken => _httpContextAccessor.HttpContext?
            .Request
            .Headers
            .GetAuthToken(Consts.Headers.AccessToken) ?? string.Empty;

        public string RefreshToken => _httpContextAccessor.HttpContext?
            .Request
            .Headers
            .GetAuthToken(Consts.Headers.RefreshToken) ?? string.Empty;

        public string Language => _httpContextAccessor.HttpContext?
            .Request
            .Headers
            .Get(Consts.Headers.Language) ?? string.Empty;

        public string PrinterParcelName => _httpContextAccessor.HttpContext?
            .Request
            .Headers
            .Get(Consts.Headers.PrinterParcelName) ?? string.Empty;

        public string PrinterSpecialName => _httpContextAccessor.HttpContext?
            .Request
            .Headers
            .Get(Consts.Headers.PrinterSpecialName) ?? string.Empty;

        public string PrinterDocumentName => _httpContextAccessor.HttpContext?
            .Request
            .Headers
            .Get(Consts.Headers.PrinterDocumentName) ?? string.Empty;

        public int CustomerId => _httpContextAccessor.HttpContext?
            .Request
            .Headers
            .GetCustomerId() ?? 0;
        public int DefaultCustomerId => _httpContextAccessor.HttpContext?
            .Request
            .Headers
            .GetOrDefaultCustomerId() ?? 0;

        public Guid CustomerGuid
        {
            get
            {
                var id = _httpContextAccessor?.HttpContext?
                         .Request
                         .Headers
                         .GetCustomerGuid();

                if (id == null)
                {
                    throw new CustomException("Invalid CustomerId.", (int)emCustomErrorCode.InvalidCustomerGuid);
                }

                return id.Value;
            }
        }

        public List<string> UserRoles => _httpContextAccessor.HttpContext?
            .User
            .GetRoles(DefaultCustomerId) ?? new List<string>();

        public bool HasRole(string name, int? customerId = null)
        {
            if (IsSuperAdmin) return true;

            if (!customerId.HasValue)
            {
                customerId = DefaultCustomerId;
            }
            var roles = _httpContextAccessor.HttpContext?.User.GetRoles(Convert.ToInt32(customerId, CultureInfo.InvariantCulture)) ?? [];

            return roles.Contains(name);
        }

        public bool HasPermission(string name, int? customerId = null)
        {
            if (IsSuperAdmin) return true;

            if (!customerId.HasValue)
            {
                customerId = DefaultCustomerId;
            }
            var permissions = _httpContextAccessor.HttpContext?.User.GetPermissions(Convert.ToInt32(customerId, CultureInfo.InvariantCulture)) ?? [];

            return permissions.Contains(name);
        }

        public List<string> GetRoles(int? customerId = null)
        {
            if (!customerId.HasValue)
            {
                customerId = DefaultCustomerId;
            }
            return _httpContextAccessor.HttpContext?.User.GetRoles(Convert.ToInt32(customerId, CultureInfo.InvariantCulture)) ?? [];
        }

        public List<string> Permissions => _httpContextAccessor.HttpContext?
            .User
            .GetPermissions(DefaultCustomerId) ?? [];

        public List<string> GetPermission(int? customerId = null)
        {
            if (!customerId.HasValue)
            {
                customerId = DefaultCustomerId;
            }
            return _httpContextAccessor.HttpContext?.User.GetPermissions(Convert.ToInt32(customerId, CultureInfo.InvariantCulture)) ?? [];
        }

        public string SelectedApplication => _httpContextAccessor.HttpContext?
            .Request
            .Headers
            .Get(Consts.Headers.SelectedApplication) ?? string.Empty;
    }
}
