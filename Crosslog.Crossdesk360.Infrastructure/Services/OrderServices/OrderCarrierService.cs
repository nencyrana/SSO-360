using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.Order.CreateOrder;
using Crosslog.Crossdesk360.Application.Features.Order.GetCarrierIncoterms;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace Crosslog.Crossdesk360.Infrastructure.Services.OrderServices
{
    public class OrderCarrierService(IGlobalCustomerRepository repository,
        IMessageService messageService,
        IUserContext userContext,
        ICustomExceptionService customExceptionService) : IOrderCarrierService
    {
        public async Task<bool> CheckCarrierIfManagedByCustomerAsync(
                        int customerId,
                        CreateOrderCommand customerOrder,
                        bool newOrder,
                        CancellationToken cancellationToken)
        {
            bool isDocumentInstruction = customerOrder.Parameters?
                .FirstOrDefault(p => p.Key == AppConsts.OrderConsts.DOCUMENT_INSTRUCTION)?.Value == "1";

            if (!newOrder)
            {
                var order = await repository.GetQuery<Order>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        o => o.CustomerId == customerId && o.OrderNumber == customerOrder.OrderNumber,
                        cancellationToken);

                if (order is null)
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderNotFound, cancellationToken);

                isDocumentInstruction = order!.InstructionDocumentsBlocking != 0;
            }

            if (!isDocumentInstruction &&
                await IsCarrierServiceManagedByClientAsync(customerId, customerOrder.CarrierCode, cancellationToken))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ErrorCustomerOrderCreate, cancellationToken);
            }

            return true;
        }

        public async Task<bool> UpdateOrderCarrierAsync(int customerId, string orderNumber, string carrierCode, decimal orderGauge, CancellationToken cancellationToken)
        {
            int affectedRows = await repository.GetQuery<Order>()
                                .Where(o => o.CustomerId == customerId && o.OrderNumber == orderNumber)
                                .ExecuteUpdateAsync(setters => setters
                                    .SetProperty(o => o.CarrierCode, o => carrierCode)
                                    .SetProperty(o => o.Gauge, o => orderGauge),
                                    cancellationToken);

            if (affectedRows == 0)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderNotFoundForCustomer, cancellationToken);

            return affectedRows > 0;
        }

        public async Task<bool> IsCarrierPlanningBlockedAsync(string carrierCode, CancellationToken cancellationToken = default)
            => await repository
               .GetQuery<Carrier>()
               .Where(c => c.CarrierCode == carrierCode && c.PlanningBlocked == 1)
               .AnyAsync(cancellationToken);

        public async Task<bool> IsCarrierPickupPointAsync(string carrierCode, CancellationToken cancellationToken = default)
        {
            int? isPickup = await repository.GetQuery<Carrier>()
                .Where(c => c.CarrierCode == carrierCode)
                .Select(c => (int?)c.PickupPoint)
                .FirstOrDefaultAsync(cancellationToken);

            return isPickup == 1;
        }

        public async Task<Carrier?> GetCarrierByCodeAsync(string carrierCode, CancellationToken cancellationToken = default)
         => await repository.GetQuery<Carrier>()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CarrierCode == carrierCode, cancellationToken: cancellationToken);

        public async Task<Result> GetCarrierIncotermsAsync(GetCarrierIncotermsQuery query, CancellationToken cancellationToken = default)
        {
            bool countryExists = await repository.GetQuery<Country>()
                .AsNoTracking()
                .AnyAsync(c => c.Code == query.CountryCode, cancellationToken: cancellationToken);

            if (!countryExists)
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.CountryCodeNotFound, cancellationToken));

            Carrier? carrier = await GetCarrierByCodeAsync(query.CarrierCode, cancellationToken);

            if (carrier == null)
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.CarrierCodeNotFound, cancellationToken));

            List<GetCarrierIncotermsResult> incoterms = await repository.GetQuery<CarrierIncoterm>()
                .AsNoTracking()
                .Where(ci => ci.CarrierId == carrier.CarrierId)
                .OrderBy(ci => ci.Name)
                .Select(ci => new GetCarrierIncotermsResult
                {
                    CarrierIncotermId = ci.CarrierIncotermId,
                    CarrierId = ci.CarrierId,
                    IncotermInternal = ci.IncotermInternal,
                    Name = ci.Name,
                    IncotermCarrier = ci.IncotermCarrier
                })
                .ToListAsync(cancellationToken: cancellationToken);

            return Result.Success(incoterms);
        }

        public async Task DeleteCarrierServiceErrorAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
         =>   await repository.GetQuery<CarrierServiceError>()
                .Where(x => x.CustomerId == customerId && x.OrderNumber == orderNumber)
                .ExecuteDeleteAsync(cancellationToken: cancellationToken);

        public async Task CreateCarrierServiceErrorAsync(int customerId, string carrierCode, string orderNumber, CancellationToken cancellationToken)
        => await repository.AddAsync(new CarrierServiceError()
            {
                CustomerId = customerId,
                CarrierServiceCode = carrierCode,
                OrderNumber = orderNumber
            }, cancellationToken: cancellationToken);

        public async Task<bool> ExistCarrierServiceCodeAsync(int customerId, string carrierCode, CancellationToken cancellationToken = default)
            => await repository.GetQuery<CarrierService>().AnyAsync(x => x.CustomerId == customerId && x.Code == carrierCode, cancellationToken);

        public async Task<bool> ExistCarrierServiceErrorAsync(int customerId, string carrierCode, string orderNumber, CancellationToken cancellationToken = default)
            => await repository
                .GetQuery<CarrierServiceError>()
                .AnyAsync(x => x.CustomerId == customerId && x.CarrierServiceCode == carrierCode && x.OrderNumber == orderNumber, cancellationToken);

        public async Task<string> GetCarrierCountryIncotermAsync(int customerId,
            int countryId,
            int carrierId,
            CancellationToken cancellationToken = default)
        => await repository
                .GetQuery<CountryIncoterm>()
                .Where(ci => ci.CustomerId == customerId && ci.CountryId == countryId && (ci.CarrierId == carrierId || ci.CarrierId == null))
                .OrderBy(ci => ci.CarrierId == null)
                .Select(ci => ci.Incoterm)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        public async Task<List<StandardListResult>> GetCarrierReturnAsync(string countryCode, CancellationToken cancellationToken = default)
        => await repository.GetSqlQuery<StandardListResult>(OrderQueries.SQL_CARRIERSRETURN_GET,
                new MySqlParameter("CustomerId", userContext.CustomerId),
                new MySqlParameter("CountryCode", countryCode))
            .ToListAsync(cancellationToken);

        public async Task<string?> GetIncotermInternalAsync(
            GetOrdersResult customerOrder,
            CancellationToken cancellationToken)
            => await repository.GetQuery<CarrierIncoterm>()
                .AsNoTracking()
                .Include(x => x.Carrier)
                .Where(x =>
                    x.Carrier.CarrierCode == customerOrder.CarrierCode &&
                    x.IncotermCarrier == customerOrder.BillingAttribute!.DdpFlag)
                .Select(x => x.IncotermInternal)
                .FirstOrDefaultAsync(cancellationToken);

        private async Task<bool> IsCarrierServiceManagedByClientAsync(int customerId,
            string carrierCode,
            CancellationToken cancellationToken = default)
            => await repository.GetQuery<CarrierService>()
                .AnyAsync(cs => cs.CustomerId == customerId
                                && cs.CarrierCode.Contains(carrierCode)
                                && cs.CustomerCarrier == 1, cancellationToken);

    }
}
