#region Using Directives
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Extensions;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
#endregion

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class GlobalCustomerService(ICacheService cacheService,
        IUserContext userContext, ICustomExceptionService customExceptionService,
        IGlobalCustomerRepository repository, ILogger<GlobalCustomerService> logger) : IGlobalCustomerService
    {
        public async Task<UserInfoResult> GetCurrentUserAsync(CancellationToken ctx = default)
        {
            int userId = userContext.UserId;
            string key = AppConsts.CacheKeys.GetUserInfoKey(userId);
            UserInfoResult? user = await cacheService.GetOrSetAsync<UserInfoResult?>(key, async token => await GetAuthenticationUserAsync(token), token: ctx);
            if (user == null)
            {
                string userEmail = userContext.Email;
                logger.LogError("User not found. ID: {UserId}, Email: {Email}", userId, userEmail);
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.AccessDeniedToUser, ctx);
            }
            return user;
        }

        public async Task<string> GetCurrentUserLoginAsync(CancellationToken ctx = default)
        {
            UserInfoResult? user = await GetCurrentUserAsync(ctx);
            if (user == null) return userContext.UserName.GetCustomSubsring(30);

            return user.Login;
        }

        public async Task<CustomerInfoResult?> GetCustomerByIdAsync(int customerId, CancellationToken cancellationToken = default)
        {
            List<CustomerInfoResult> customers = await GetCustomersCacheAsync(cancellationToken);
            return customers.Find(x => x.CustomerId == customerId);
        }

        public async Task<List<CustomerInfoResult>> GetCustomersCacheAsync(CancellationToken ctx = default)
                    => await cacheService.GetOrSetAsync<List<CustomerInfoResult>>(AppConsts.CacheKeys.Customers,
                    async token => await GetCustomersAsync(token), token: ctx) ?? [];

        public async Task<List<CustomerInfoResult>> GetCustomersAsync(CancellationToken ctx)
           => await repository.GetQuery<Customer>()
                            .AsNoTracking()
                            .Select(x => new CustomerInfoResult
                            {
                                CustomerId = x.CustomerId,
                                Name = x.Name,
                                Monitoring = x.Monitoring,
                                CustomerType = x.Type,
                                Code = x.Code,
                                WarehouseId = x.WarehouseId,
                                Username = x.ShipmentUser!,
                                Password = x.ShipmentPassword!,
                                CustomerEmail = x.CustomerMail,
                                ShipmentPassword = x.ShipmentPassword,
                                ShipmentUser = x.ShipmentUser,
                                Guid = x.Guid,
                                IsActive = x.IsActive == 1
                            }).ToListAsync(ctx);

        private async Task<UserInfoResult?> GetAuthenticationUserAsync(CancellationToken ctx = default)
                        => await repository.GetQuery<AuthenticationUser>()
                                   .AsNoTracking()
                                   .Where(x => x.Email == userContext.Email)
                                   .Select(x => new UserInfoResult
                                   {
                                       AuthenticationUserId = x.AuthenticationUserId,
                                       Login = x.Login,
                                       TraceFlow = x.TraceFlow == 1,
                                       Brand = x.Brand
                                   })
                                  .FirstOrDefaultAsync(ctx);

        public async Task<string> GetParameterValueAsync(int customerId, string parameterName, CancellationToken cancellationToken, string? orderNature = null)
        {
            Dictionary<string, string> paramDict = await GetParameterValuesInternalAsync(customerId, new[] { parameterName }, orderNature, cancellationToken);
            return paramDict.TryGetValue(parameterName, out string? value) ? value : string.Empty;
        }

        public async Task<Dictionary<string, string>> GetParametersValueAsync(int customerId, string parameterNames, CancellationToken cancellationToken, string? orderNature = null)
        {
            string[] names = parameterNames.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (names.Length == 0) return new();

            return await GetParameterValuesInternalAsync(customerId, names, orderNature, cancellationToken);
        }

        private async Task<Dictionary<string, string>> GetParameterValuesInternalAsync(int customerId,
                                                                                  IEnumerable<string> parameterNames,
                                                                                  string? orderNature,
                                                                                  CancellationToken cancellationToken)
        {
            const string key = AppConsts.CacheKeys.CustomerParameters;
            string[] names = parameterNames.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            Dictionary<string, string> result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            List<CustomerParametersResult> customerParameters = await cacheService
                .GetOrDefaultAsync<List<CustomerParametersResult>>(key, cancellationToken) ?? new();

            List<CustomerParametersResult> matchingParameters = customerParameters
                .Where(x => x.CustomerId == customerId && names.Contains(x.Code, StringComparer.OrdinalIgnoreCase))
                .ToList();

            List<string> missingNames = names.Except(matchingParameters.Select(x => x.Code), StringComparer.OrdinalIgnoreCase).ToList();

            if (missingNames.Count > 0)
            {
                List<CustomerParametersResult> dbParameters = await repository.GetQuery<CustomerParameterSetting>()
                    .AsNoTracking()
                    .Include(x => x.CustomerParameter)
                    .Include(x => x.OrderNature)
                    .Where(x => x.CustomerId == customerId)
                    .Select(x => new CustomerParametersResult
                    {
                        CustomerId = x.CustomerId,
                        Code = x.CustomerParameter.Code,
                        Value = x.Value,
                        OrderNature = x.OrderNature.Code,
                        CustomerParameterId = x.CustomerParameterId
                    })
                    .ToListAsync(cancellationToken);

                if (dbParameters.Count > 0)
                {
                    customerParameters.AddRange(dbParameters);
                    await cacheService.SetAsync(key, customerParameters, cancellationToken);

                    List<CustomerParametersResult> dbMatches = dbParameters
                        .Where(x => missingNames.Contains(x.Code, StringComparer.OrdinalIgnoreCase))
                        .ToList();

                    matchingParameters.AddRange(dbMatches);
                }
            }

            foreach (string? name in names)
            {
                string value = GetParameterValueFromList(matchingParameters.Where(x => x.Code.Equals(name, StringComparison.OrdinalIgnoreCase)),
                    orderNature
                );
                result[name] = value;
            }

            return result;
        }
        private static string GetParameterValueFromList(IEnumerable<CustomerParametersResult> parameters, string? orderNature)
        {
            if (!string.IsNullOrWhiteSpace(orderNature))
            {
                return parameters.FirstOrDefault(x => x.OrderNature == orderNature)?.Value ?? string.Empty;
            }
            return parameters.FirstOrDefault()?.Value ?? string.Empty;
        }

    }
}
