using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class CustomerParameterService(IGlobalCustomerService globalCustomerService) : ICustomerParameterService
    {
        public async Task<bool> IsModeGestionStockAsync(int customerId, CancellationToken cancellationToken)
            => await globalCustomerService.GetParameterValueAsync(customerId,
                    AppConsts.OrderConsts.MODE_GESTION_STOCK,
                    cancellationToken) == "1";
        public async Task<string> GetDefaultProductCodeAsync(int customerId, CancellationToken cancellationToken)
            => await globalCustomerService.GetParameterValueAsync(customerId,
                    AppConsts.OrderConsts.DEFAULT_PRODUCT,
                    cancellationToken);

        public async Task<string> GetEmailErrorIntegrationAsync(int customerId, CancellationToken cancellationToken)
            => await globalCustomerService.GetParameterValueAsync(customerId,
                    AppConsts.OrderConsts.MAIL_ERREUR_INTEGRATION,
                    cancellationToken);
        public async Task<bool> UseTransportPLANV2Async(int customerId, CancellationToken cancellationToken)
            => await globalCustomerService.GetParameterValueAsync(customerId,
                    AppConsts.OrderConsts.USE_TRANSPORTPLANV2,
                    cancellationToken) == "1";
    }
}
