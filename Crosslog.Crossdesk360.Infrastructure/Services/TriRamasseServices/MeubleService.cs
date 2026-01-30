using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.TriRamasseServices;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetCustomersOfWarehouse;
using Crosslog.Crossdesk360.Application.Features.TriRamasse.Meuble.GetMeubleList;
using Crosslog.Crossdesk360.Application.SqlQueryBuilders;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;
using Mapster;
using Microsoft.EntityFrameworkCore;
using static Crosslog.Crossdesk360.Domain.Shared.AppConsts;

namespace Crosslog.Crossdesk360.Infrastructure.Services.TriRamasseServices
{
    public class MeubleService(
        IGlobalCustomerRepository repository,
        IQuickAccessService quickAccessService,
        ISupplierArrivalService supplierArrivalService
        ) : IMeubleService
    {
        public async Task<GetMeubleResults> GetMeubleListAsync(GetMeubleListQuery query, CancellationToken cancellationToken)
        {
            List<WarehouseListResult> warehouseList = await quickAccessService.GetAllWarehouseListAsync(cancellationToken);
            if (warehouseList.Count > 1)
            {
                WarehouseListResult warehouse = new()
                {
                    WarehouseId = -1,
                    Name = RapportMeubleConsts.WAREHOUSENAME
                };
                warehouseList.Insert(0, warehouse);
            }
            int warehouseId = query.WarehouseId ?? warehouseList[0].WarehouseId;
            var getList = await GetMeubleReportAsync(warehouseId, query.CustomerGroupId, cancellationToken);

            return new GetMeubleResults
            {
                GetMeubleList = getList,
                WarehouseList = warehouseList
            };
        }
        public async Task<List<GetMeubleList>> GetMeubleReportAsync(int warehouseId, int? customerGroupId, CancellationToken cancellationToken)
        {
            List<GetMeubleList> meubleResults = [];

            var customers = await supplierArrivalService.GetCustomersOfWarehouseAsync(
                new GetCustomersOfWarehouseQuery
                {
                    WarehouseId = warehouseId,
                    ConsiderTestCustomersIfNoCustomerGroupIsSelected = true,
                    CustomerGroupId = customerGroupId,
                    InternalCustomers = true
                },
                cancellationToken
            );
            if (customers != null && customers.Count > 0)
            {
                var orderNatures = new List<OrderNature>();
                if (customerGroupId.HasValue)
                {
                    orderNatures = await GetOrderNaturesOfCustomersAsync(customers, customerGroupId, cancellationToken);
                }
                meubleResults = await GetFurnitureCodesForCustomersAsync(customers, orderNatures, customerGroupId, cancellationToken);
            }
            return meubleResults;
        }
        private async Task<List<OrderNature>> GetOrderNaturesOfCustomersAsync(List<Customer> customers, int? customerGroupId, CancellationToken cancellationToken)
        {
            var customerIds = customers.Select(c => c.CustomerId).ToList();

            SqlBuilder builder = TriRamasseSqlQueryBuilder.GET_ORDER_NATURE_OF_CUSTOMER(customerIds, customerGroupId);
            string sql = builder.ToSql().Replace("`", "", StringComparison.InvariantCulture);
            List<OrderNatureEFQueryResult> result = await repository.GetSqlQuery<OrderNatureEFQueryResult>(sql, builder.GetMySqlParams())
                                .ToListAsync(cancellationToken);

            return result.Adapt<List<OrderNature>>();
        }
        private async Task<List<GetMeubleList>> GetFurnitureCodesForCustomersAsync(List<Customer> customers, List<OrderNature> orderNatures, int? customerGroupId, CancellationToken cancellationToken)
        {
            string sql = TriRamasseSqlQueryBuilder.FurnitureForCustomer(customers, orderNatures, customerGroupId);
            List<GetMeubleList> result = await repository.GetSqlQuery<GetMeubleList>(sql).ToListAsync(cancellationToken);

            return result.Adapt<List<GetMeubleList>>();
        }
    }
}
