#region Using Directives
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Application.Features.Parcel.Get;
using Crosslog.Crossdesk360.Application.Features.Parcel.GetPack;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels.PreparationAutoRequestModels;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;
#endregion

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class ParcelingService(IGlobalCustomerRepository repository,
        IMessageService messageService,
        IFinishParcelingService finishParcelingService,
        IToolsService toolsService,
        ILogger<ParcelingService> logger,
        ICustomExceptionService customExceptionService,
        IGlobalCustomerService globalCustomerService) : IParcelingService
    {
        public async Task<Result> GetParcelingOrderInformationAsync(string identifier, int warehouseId, CancellationToken cancellationToken = default)
        {
            OrderDetail? orderDetail = null;
            GetParcelingOrderInformationResult parcelingResult = new GetParcelingOrderInformationResult();

            StringBuilder sb = new();
            Stopwatch timer = new();
            long elapsedMilliseconds = 0L;

            if (IsIdentifiantBac(identifier))
            {
                timer.Start();
                orderDetail = await GetOrderDetailByBoxNumberAsync(identifier, cancellationToken);
                timer.Stop();
                elapsedMilliseconds = timer.ElapsedMilliseconds;

                sb.Append($" | Time taken by the GetOrderDetailByBoxNumberAsync Method {elapsedMilliseconds}");

                if (orderDetail == null)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TrayIsNotBeingPackedYet, cancellationToken);
                }
            }
            else
            {
                timer.Restart();
                timer.Start();
                List<OrderDetail> lstOrderDetails = await GetOrderDetailByProductCodeAsync(identifier, warehouseId, cancellationToken);
                timer.Stop();

                elapsedMilliseconds = timer.ElapsedMilliseconds;
                sb.Append($" | Time taken by the GetOrderDetailByProductCodeAsync Method {elapsedMilliseconds}");

                if (lstOrderDetails.Count == 0)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductIsNotBeingPacked, cancellationToken);
                }

                timer.Reset();
                timer.Start();
                orderDetail = await GetOrderDetailWithLockAsync(lstOrderDetails, cancellationToken);
                timer.Stop();

                elapsedMilliseconds = timer.ElapsedMilliseconds;
                sb.Append($" | Time taken by the GetOrderDetailWithLockAsync Method {elapsedMilliseconds}");

                if (orderDetail == null)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductIsPackedByUser, cancellationToken);
                }
            }

            if (orderDetail != null)
            {
                timer.Reset();
                timer.Start();
                List<Parceling> parceling = await GetParcelingAsync(orderDetail.OrderNumber, orderDetail.CustomerId, cancellationToken);
                timer.Stop();

                elapsedMilliseconds = timer.ElapsedMilliseconds;
                sb.Append($" | Time taken by the GetParcelingAsync Method {elapsedMilliseconds}");

                parcelingResult.OrderNumber = orderDetail.OrderNumber;
                parcelingResult.CarrierName = orderDetail.CarrierName;
                parcelingResult.CarrierCode = orderDetail.CarrierCode;
                parcelingResult.CollectName = orderDetail.CollectName;
                parcelingResult.OrderNature = orderDetail.OrderNature;
                parcelingResult.Gauge = orderDetail.Gauge;
                parcelingResult.BurstGlobalId = orderDetail.BurstGlobalId;
                parcelingResult.TemporaryPackId = orderDetail.TemporaryPackId;

                timer.Reset();
                timer.Start();
                List<ParcelingCustomer> parcelingCustomers = await GetParcelingCustomerAsync(orderDetail.CustomerId, cancellationToken);
                timer.Stop();

                elapsedMilliseconds = timer.ElapsedMilliseconds;
                sb.Append($" | Time taken by the GetParcelingCustomerAsync Method {elapsedMilliseconds}");

                parcelingResult.Customer = GetGroupedCustomers(parcelingCustomers);
                parcelingResult.OrderLines = GetGroupedOrderLines(parceling);

                timer.Reset();
                timer.Start();
                parcelingResult.CarrierList = await GetCarrierAsync(orderDetail.CustomerId, cancellationToken);
                timer.Stop();

                elapsedMilliseconds = timer.ElapsedMilliseconds;
                sb.Append($" | Time taken by the GetCarrierAsync Method {elapsedMilliseconds}");
            }

            Result result = Result.Success(parcelingResult);
            result.MetaMessage = sb.ToString();
            return result;
        }

        public async Task<List<Parceling>> GetParcelingAsync(string orderNumber, int customerId, CancellationToken cancellationToken = default)
        {
            List<Parceling> parceling = await repository.GetSqlQuery<Parceling>(ParcelingQueries.SQL_PARCELLING_GET,
                new MySqlParameter("OrderNumber", orderNumber),
                new MySqlParameter("CustomerId", customerId)).ToListAsync(cancellationToken);
            return parceling;
        }

        public async Task<List<CarrierList>> GetCarrierAsync(int customerId, CancellationToken cancellationToken = default)
        {
            return await repository.GetSqlQuery<CarrierList>(ParcelingQueries.SQL_CARRIERS_GET,
                new MySqlParameter("CustomerId", customerId)).ToListAsync(cancellationToken);
        }

        public async Task<List<ParcelingCustomer>> GetParcelingCustomerAsync(int customerId, CancellationToken cancellationToken = default)
        {
            return await repository.GetSqlQuery<ParcelingCustomer>(ParcelingQueries.SQL_PARCELLING_CUSTOMER_GET,
                new MySqlParameter("CustomerId", customerId)).ToListAsync(cancellationToken);
        }

        public async Task<OrderDetail?> GetOrderDetailWithLockAsync(List<OrderDetail> orderDetails, CancellationToken cancellationToken = default)
        {
            bool isCriticalLockDetected = false;
            Tuple<string, string> loginLock;
            string userName = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            foreach (OrderDetail order in orderDetails)
            {
                do
                {
                    isCriticalLockDetected = false;
                    loginLock = await toolsService.HaveLockRecordAsync(new HaveLockRecordRequest
                    {
                        CustomerId = order.CustomerId,
                        Login = userName,
                        LockType = "MonoProduit",
                        Identifiant = order.OrderNumber,
                        Delay = 15
                    }, cancellationToken);
                    if (!string.IsNullOrEmpty(loginLock.Item1))
                    {
                        break;
                    }
                    else if (loginLock.Item2.ToUpper() != userName.ToUpper())
                    {
                        Result lockResult = await LockRecordAsync(new LockRecord
                        {
                            CustomerId = order.CustomerId,
                            Login = userName,
                            LockType = "MonoProduit",
                            Identifiant = order.OrderNumber,
                            IsCritical = true
                        }, true, cancellationToken);

                        if (!lockResult.IsSuccess)
                        {
                            isCriticalLockDetected = true;
                        }
                    }
                }
                while (isCriticalLockDetected);

                if (!isCriticalLockDetected && string.IsNullOrEmpty(loginLock.Item1))
                {
                    return order;
                }

            }
            return null;
        }

        public async Task<OrderDetail?> GetOrderDetailByBoxNumberAsync(string boxNumber, CancellationToken cancellationToken = default)
        {
            return await repository.GetSqlQuery<OrderDetail>(ParcelingQueries.SQL_ORDER_BOX_INFORMATION_GET,
                new MySqlParameter("BoxNumber", boxNumber)).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<OrderDetail>> GetOrderDetailByProductCodeAsync(string productCode, int warehouseId, CancellationToken cancellationToken = default)
        {
            return await repository.GetSqlQuery<OrderDetail>(ParcelingQueries.SQL_BURST_GLOBAL_GET,
                                                    new MySqlParameter("ProductCode", productCode),
                                                    new MySqlParameter("WarehouseId", warehouseId))
                                   .ToListAsync(cancellationToken);

        }

        public async Task<Result> LockRecordAsync(LockRecord lockRecord, bool saveChanges, CancellationToken cancellationToken = default)
        {
            try
            {
                RecordLock recordLock = new RecordLock
                {
                    CustomerId = lockRecord?.CustomerId ?? 0,
                    Type = lockRecord?.LockType ?? string.Empty,
                    Login = lockRecord?.Login?.Split('_')[0] ?? string.Empty,
                    CreatedDate = DateTime.Now,
                    Critical = lockRecord!.IsCritical ? $"{lockRecord.LockType}¤{lockRecord.Identifiant}¤{lockRecord.CustomerId}" : null!,
                    Identifiant = lockRecord.Identifiant
                };

                await repository.AddAsync(recordLock, saveChanges, cancellationToken);

                return Result.Success(true);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Duplicate entry") && ex.Message.Contains("Critical"))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.Duplicateentry, cancellationToken);
                }
                else
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InternalServerError(ex.Message), cancellationToken);
                }
            }
        }

        public static bool IsIdentifiantBac(string identifiant)
        {
            return identifiant.Length > 3 && identifiant.Substring(0, 4).ToUpper() == "BAC_";
        }

        private static ParcelingCustomerEntity GetGroupedCustomers(List<ParcelingCustomer> parcelingCustomers)
        {
            ParcelingCustomerEntity groupedCustomers = parcelingCustomers.GroupBy(x => new { x.CustomerId, x.Code, x.Name, x.ImageURL }, (key, value) => new ParcelingCustomerEntity()
            {
                Id = key.CustomerId,
                Code = key.Code,
                Name = key.Name,
                ImageURL = key.ImageURL,
                PackageTypes = value.Select(x => new ParcelingPackageTypeCustomerEntity
                {
                    PackageTypeCode = x.PackageTypeCode,
                    Label = x.Label,
                    Comment = x.Comment,
                    Weight = x.Weight,
                    Volume = x.Volume,
                    Length = x.Length,
                    Width = x.Width,
                    Height = x.Height,
                    PickAndPack = x.PickAndPack,
                    ByDefault = x.ByDefault,
                    Type = x.Type
                }).ToList()
            }).FirstOrDefault()!;

            return groupedCustomers;
        }

        private static List<OrderLines> GetGroupedOrderLines(List<Parceling> parceling)
        {
            List<OrderLines> groupedOrderLines = parceling.GroupBy(x => new { x.ProductCode, x.ProductId, x.ProductName, x.ProductType, x.PictureUrl, x.BarCode, x.ExternalCode, x.BarCodeInternal }, (key, value) => new OrderLines()
            {
                Product = new ProductData
                {
                    ProductCode = key.ProductCode,
                    ProductId = key.ProductId,
                    ProductName = key.ProductName,
                    ProductType = key.ProductType,
                    PictureUrl = key.PictureUrl,
                    BarCode = key.BarCode,
                    ExternalCode = key.ExternalCode,
                    BarCodeInternal = key.BarCodeInternal,

                    ProductBarCode = value
                                        .Where(x => x.ProductBarCode != null)
                                        .Select(x => x.ProductBarCode)
                                        .Distinct()
                                        .ToList()!,

                    PickingLotEntity = value
                                        .Where(x => x.ProductLotCode != null)
                                        .Select(x => new ParcellingPickingLotEntity
                                        {
                                            ProductLotCode = x.ProductLotCode ?? string.Empty,
                                            Quantity = x.PickingLotQuantity,
                                        })
                                        .Distinct(new ParcellingPickingLotEntityComparer())
                                        .ToList(),

                    ProductVariantEntity = value
                                            .Where(x => x.ProductVariantCode != null)
                                            .Select(x => new ParcellingProductVariantEntity
                                            {
                                                ProductVariantCode = x.ProductVariantCode ?? string.Empty,
                                                ProductVariantQuantity = x.ProductVariantQuantity
                                            }).Distinct(new ParcellingProductVariantEntityComparer()).ToList(),
                },
                Quantity = value.FirstOrDefault()?.Quantity
            }).ToList();
            return groupedOrderLines;
        }

        public async Task<Result> FinishParcelingAsync(FinishParcelingCommand command, string authToken, CancellationToken cancellationToken = default)
        {
            Refit.ApiResponse<List<FinishParcelingResult>> response = await finishParcelingService.FinishParcelingAsync(command, authToken);

            if (!response.IsSuccessStatusCode)
            {
                ApiErrorResponse? error = JsonSerializer.Deserialize<ApiErrorResponse>(response?.Error?.Content);
                logger.LogError(response?.Error?.Content, $"Error :- {error?.ExceptionMessage}");
                throw await customExceptionService.ThrowCustomExceptionAsync(new Error("500", error?.ExceptionMessage ?? string.Empty, (int)HttpStatusCode.InternalServerError), cancellationToken);
            }
            return Result.Success(message: await messageService.GetLocalizedMessageAsync(SuccessResult.FinishParceling, cancellationToken), data: response!.Content);
        }

        public async Task<List<GetPackDetailsResult>> GetPackDetailsAsync(int customerId, CancellationToken cancellationToken = default)
        {
            string packDetailsQuery = string.Format(CultureInfo.InvariantCulture, CompositeFormat.Parse(ParcelingQueries.SQL_PACK_LATEST_GET), string.Empty);
            return await repository.GetSqlQuery<GetPackDetailsResult>(packDetailsQuery,
                new MySqlParameter("CustomerId", customerId)).ToListAsync(cancellationToken);
        }
    }

}
