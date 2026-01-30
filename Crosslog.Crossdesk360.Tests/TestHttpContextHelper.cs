using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Moq;
using Crosslog.Crossdesk360.Domain.Helpers;
using System.Security.Claims;
using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Tests
{
    public static class TestHttpContextHelper
    {
        public static void SetCustomerIdHeader(int customerId)
        {
            var context = new DefaultHttpContext();
            context.Request.Headers["Customerid"] = new StringValues(customerId.ToString());

            SetContext(context);
        }

        public static void SetLanguageAndRoles(string language, List<string> roles)
        {
            var context = new DefaultHttpContext();
            context.Request.Headers["X-Language"] = new StringValues(language);
            context.User = BuildUserWithRoles(roles);

            SetContext(context);
        }

        private static ClaimsPrincipal BuildUserWithRoles(List<string> roles)
        {
            var claims = new List<Claim>();
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var identity = new ClaimsIdentity(claims, "TestAuthType");
            return new ClaimsPrincipal(identity);
        }

        private static void SetContext(DefaultHttpContext context)
        {
            var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            httpContextAccessorMock.Setup(_ => _.HttpContext).Returns(context);

            ResourceManager.SetHttpContextAccessor(httpContextAccessorMock.Object);
        }

        public static void SetUserId(int userId)
        {
            var context = new DefaultHttpContext();
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString())
            };
            var identity = new ClaimsIdentity(claims);
            context.User = new ClaimsPrincipal(identity);

            SetContext(context);
        }

        public static void SetUserName(string userName)
        {
            var context = new DefaultHttpContext();
            var claims = new List<Claim>
    {
        new Claim(AppConsts.ClaimTypes.UserName, userName)
    };
            var identity = new ClaimsIdentity(claims, "TestAuthType");
            context.User = new ClaimsPrincipal(identity);

            SetContext(context);
        }

    }
}
