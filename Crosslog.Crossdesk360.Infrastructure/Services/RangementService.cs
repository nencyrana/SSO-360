using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductReserve;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class RangementService(IToolsService toolsService, IUserContext userContext, IGlobalCustomerRepository repository) : IRangementService
    {
        public async Task UpdateProductReserveAsync(UpdateProductReserveCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            string productCodeInternal = await toolsService.GetProductCodeAsync(customerId, command.ProductCode, cancellationToken);
            command.QuantitePicking = string.IsNullOrEmpty(command.QuantitePicking) ? "0" : command.QuantitePicking;
            command.SeuilReapro = string.IsNullOrEmpty(command.SeuilReapro) ? "0" : command.SeuilReapro;

            await UpdateProductPickingQuantityAndResupplyThresholdAsync(customerId, productCodeInternal, int.Parse(command.QuantitePicking, CultureInfo.InvariantCulture), int.Parse(command.SeuilReapro, CultureInfo.InvariantCulture), cancellationToken);
        }

        private async Task UpdateProductPickingQuantityAndResupplyThresholdAsync(int customerId, string productCodeInternal, int quantitePicking, int seuilReapro, CancellationToken cancellationToken)
        {
            await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == customerId && p.ProductCode == productCodeInternal)
                .ExecuteUpdateAsync(p => p
                .SetProperty(p => p.PickingQuantity, quantitePicking)
                .SetProperty(p => p.ResupplyThreshold, seuilReapro), 
                cancellationToken);
        }
    }
}
