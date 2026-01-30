#region Using directives
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Accueil.GetDashboard;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Models.GlobalTools;
using Crosslog.Crossdesk360.Infrastructure.SqlQueries;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Globalization;
#endregion
namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class AccueilService(IGlobalCustomerRepository repository, IUserContext userContext) : IAccueilService
    {
        public async Task<DashBoardResult> GetDashBoardAsync(GetDashboardQuery query, CancellationToken cancellationToken = default)
        {
            DashBoardResult dashBoard = new DashBoardResult();

            dashBoard.OrdersCreated = await GetDashBoardOrdersForStateForDayAsync(" and OrderState=10 ", query.ActivityDate, cancellationToken);

            dashBoard.OrdersShipped = await GetDashBoardOrdersForStateForDayAsync(" and OrderState=102 ", query.ActivityDate, cancellationToken);

            dashBoard.OrdersReturned = await GetDashBoardOrdersForStateForDayAsync(" and OrderState in (73,75) ", query.ActivityDate, cancellationToken);

            int firstStockEventId = await GetDashBoardFirstStockIndexAsync(query.ActivityDate, cancellationToken);

            if (firstStockEventId > 0)
            {
                dashBoard.ProductsReceived = await GetDashBoardProductDetailAsync(10, firstStockEventId, query.ActivityDate, cancellationToken);
                dashBoard.ProductsReceivedCount = await GetDashBoardProductCountAsync(10, firstStockEventId, query.ActivityDate, cancellationToken);

                dashBoard.ProductsShipped = await GetDashBoardProductDetailAsync(30, firstStockEventId, query.ActivityDate, cancellationToken);
                dashBoard.ProductsShippedCount = await GetDashBoardProductCountAsync(30, firstStockEventId, query.ActivityDate, cancellationToken);

                dashBoard.ProductsReturned = await GetDashBoardProductDetailAsync(20, firstStockEventId, query.ActivityDate, cancellationToken);
                dashBoard.ProductsReturnedCount = await GetDashBoardProductCountAsync(20, firstStockEventId, query.ActivityDate, cancellationToken);
            }
            else
            {
                dashBoard.ProductsReceived = [];
                dashBoard.ProductsShipped = [];
                dashBoard.ProductsReturned = [];
            }

            dashBoard.ClaimDeclared = await GetDashBoardClaimForStateAsync("INI", query.ActivityDate, cancellationToken);

            dashBoard.ClaimMovement = await GetDashBoardClaimForStateAsync("ETT", query.ActivityDate, cancellationToken);

            dashBoard.ClaimClosed = await GetDashBoardClaimForStateAsync("CLO", query.ActivityDate, cancellationToken);

            dashBoard.CfCreated = await GetDashBoardCfForStateAsync(" and supplierorderevent.State=10 ", query.ActivityDate, cancellationToken);

            dashBoard.CfReceived = await GetDashBoardCfForStateAsync(" and (supplierorderevent.State=21 or supplierorderevent.State=30) ", query.ActivityDate, cancellationToken);

            dashBoard.CfTidied = await GetDashBoardCfForStateAsync(" and (supplierorderevent.State=31 or supplierorderevent.State=40) ", query.ActivityDate, cancellationToken);

            dashBoard.OrderIncomplete = await GetDashBoardOrdersForStateAsync("10", cancellationToken);

            dashBoard.ProductNeed = await GetDashBoardMissingProductsAsync(cancellationToken);

            dashBoard.SupplierArrivalProbleme = await GetDashBoardArrivalAlertAsync(cancellationToken);

            dashBoard.IncidentAlert = await GetDashBoardIncidentAlertAsync(cancellationToken);

            dashBoard.ProductFinStock = await GetDashBoardStockEndingAlertAsync(cancellationToken);

            return dashBoard;
        }
        public async Task<List<DashBoardOrderResult>> GetDashBoardOrdersForStateForDayAsync(string state, DateTime activityDate, CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;
            int languageId = userContext.Language == "en" ? 2 : 1;
            DateTime EndTime = activityDate.AddDays(1);
            string queryTemplate = AccueilQueries.SQL_ORDERS_FOR_STATE_FOR_DAY_GET;
            string query = string.Format(CultureInfo.InvariantCulture, queryTemplate, state, languageId);

            List<DashBoardOrderResult> dashBoardOrderResults = await repository.GetSqlQuery<DashBoardOrderResult>(query,
                new MySqlParameter("CustomerId", customerId),
                new MySqlParameter("StartDate", activityDate),
                new MySqlParameter("endDate", EndTime)).ToListAsync(ctx);

            return dashBoardOrderResults;
        }
        public async Task<List<DashBoardItemResult>> GetDashBoardProductDetailAsync(int stateCode, int stockEventId, DateTime activityDate, CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;
            DateTime exactDate = new DateTime(activityDate.Year, activityDate.Month, activityDate.Day, 0, 0, 0, DateTimeKind.Local);
            var results = (await repository
                .GetSqlQuery<EFQueryProductDetail>(
                    AccueilQueries.SQL_PRODUCTS_DETAIL_GET,
                    new MySqlParameter("customerId", customerId),
                    new MySqlParameter("stateCode", stateCode),
                    new MySqlParameter("stockEventId", stockEventId),
                    new MySqlParameter("startDate", exactDate),
                    new MySqlParameter("endDate", exactDate.AddDays(1)))
                .Select(r => new DashBoardItemResult
                {
                    Code = r.Code,
                    Label = r.Label,
                    Quantity = r.Quantity,
                    Cost = (int)r.Cost
                })
                .OrderByDescending(x => x.Quantity)
                .ToListAsync(ctx));

            return results;
        }

        public async Task<int> GetDashBoardFirstStockIndexAsync(DateTime activityDate, CancellationToken cancellationToken)
        => await repository
                .GetQuery<StockEvent>()
                .Where(se => se.CustomerId == userContext.CustomerId
                          && se.Date == activityDate)
                .OrderBy(se => se.StockEventId)
                .Select(se => se.StockEventId)
                .FirstOrDefaultAsync(cancellationToken);

        public async Task<List<DashBoardItemResult>> GetDashBoardClaimForStateAsync(string treatmentCode, DateTime activityDate, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;

            var results = (await repository
                        .GetSqlQuery<ClaimMovementEFQueryResult>(
                            AccueilQueries.SQL_CLAIM_FOR_MOVEMENTCODE_GET,
                            new MySqlParameter("customerId", customerId),
                            new MySqlParameter("treatmentCode", treatmentCode),
                            new MySqlParameter("startDate", activityDate),
                            new MySqlParameter("endDate", activityDate.AddDays(1)))
                        .Select(r => new DashBoardItemResult
                        {
                            ClaimId = r.ClaimId,
                            Comment = r.Comment,
                            StateDate = r.StateDate,
                            Label = r.Label
                        }).ToListAsync(cancellationToken));

            results.ForEach(r =>
            {
                if (!string.IsNullOrEmpty(r.Comment) && r.Comment.Length > 60)
                    r.Comment = $"{r.Comment[..60]}...";
            });

            return results;
        }
        public async Task<List<DashBoardItemResult>> GetDashBoardCfForStateAsync(string state, DateTime activityDate, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            var results = (await repository
                            .GetSqlQuery<CfForStateEFQueryResult>(
                                string.Format(AccueilQueries.SQL_CF_FOR_STATE_GET, state),
                                new MySqlParameter("customerId", customerId),
                                new MySqlParameter("startDate", activityDate),
                                new MySqlParameter("endDate", activityDate.AddDays(1)))
                            .Select(r => new DashBoardItemResult
                            {
                                OrderNumber = r.OrderNumber,
                                SupplierName = r.SupplierName,
                                TotalReference = r.TotalReference,
                                TotalQuantity = r.TotalQuantity,
                                ReceiptQuantity = r.ReceiptQuantity
                            }).ToListAsync(cancellationToken));
            return results;
        }
        public async Task<List<DashBoardOrderResult>> GetDashBoardOrdersForStateAsync(string stateCode, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            var results = (await repository
                .GetSqlQuery<OrderForStateEFQueryResult>(
                    AccueilQueries.SQL_ORDERS_FOR_STATE_GET,
                    new MySqlParameter("customerId", customerId),
                    new MySqlParameter("stateCode", stateCode))
                .Select(r => new DashBoardOrderResult
                {
                    StateCode = stateCode,
                    OrderNumber = r.OrderNumber,
                    OrderDate = r.OrderDate,
                    Total = r.Total,
                    CarrierName = r.CarrierName,
                    ClientName = r.ClientName,
                })
                .OrderBy(x => x.OrderDate)
                .ToListAsync(cancellationToken));

            return results;
        }
        public async Task<List<DashBoardItemResult>> GetDashBoardMissingProductsAsync(CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;

            var results = (await repository
                .GetSqlQuery<MissingProductEFQueryResult>(
                    AccueilQueries.SQL_DASHBOARD_PRODUCT_MISSING_GET,
                    new MySqlParameter("customerId", customerId))
                .Select(r => new DashBoardItemResult
                {
                    Code = r.Code,
                    Label = r.Label,
                    TotalDecimal = r.TotalDecimal
                }).ToListAsync(cancellationToken));

            return results;
        }

        public async Task<List<DashBoardItemResult>> GetDashBoardArrivalAlertAsync(CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;

            var results = (await repository
                .GetSqlQuery<ArrivalAlertEFQueryResult>(
                    AccueilQueries.SQL_ARRIVAL_ALERT_GET,
                    new MySqlParameter("customerId", customerId))
                .Select(r => new DashBoardItemResult
                {
                    Id = r.SupplierArrivalRetailId.ToString(CultureInfo.InvariantCulture),
                    ActionDate = r.ActionDate,
                    Message = r.Message
                }).ToListAsync(cancellationToken));

            return results;
        }

        public async Task<List<DashBoardItemResult>> GetDashBoardIncidentAlertAsync(CancellationToken cancellationToken = default)
        {
            int[] IncidentAlertStateCodes = { 0, 1, 2, 3, 12, 15, 20, 21 };
            int customerId = userContext.CustomerId;
            List<DashBoardItemResult> results = await repository
                    .GetQuery<Claim>()
                    .AsNoTracking()
                    .Where(c => c.CustomerId == customerId
                             && c.State == 1
                             && IncidentAlertStateCodes.Contains(c.StateCode))
                    .Select(c => new DashBoardItemResult
                    {
                        ClaimId = c.ClaimId,
                        StateDate = c.UpdatedDate,
                        Label = c.Comment
                    })
                    .ToListAsync(cancellationToken);

            return results;
        }
        public async Task<List<DashBoardItemResult>> GetDashBoardStockEndingAlertAsync(CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;

            List<DashBoardItemResult> results = (await repository
                .GetSqlQuery<StockEndingEFQueryResult>(
                    AccueilQueries.SQL_STOCK_ENDING_GET,
                    new MySqlParameter("customerId", customerId))
                .Select(r => new DashBoardItemResult
                {
                    Code = r.Code,
                    Quantity = r.Quantity,
                    Label = r.Label
                })
                .ToListAsync(cancellationToken));

            return results;
        }
        public async Task<int> GetDashBoardProductCountAsync(int stateCode, int stockEventId, DateTime activityDate, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            DateTime exactDate = new DateTime(activityDate.Year, activityDate.Month, activityDate.Day, 0, 0, 0, DateTimeKind.Local);
            int total = await repository
                .GetQuery<StockEvent>()
                .Where(se => se.CustomerId == customerId
                          && se.MovementCode == stateCode.ToString(CultureInfo.InvariantCulture)
                          && se.StockEventId >= stockEventId
                          && se.Date == exactDate)
                .SumAsync(se => se.QuantityMovement, cancellationToken);

            return total;
        }
    }
}
