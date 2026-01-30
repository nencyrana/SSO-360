#region Using Directives
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.CreateEnsemble;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.DecreaseQuantity;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GenerateCustomerReturn;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetCustomerOrder;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetOrderReturnsForCustomer;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.UpdateOrderReturn;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.ValidateOrderReturn;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.ValidateRetour;
using Crosslog.Crossdesk360.Common.Abstractions;            
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Infrastructure.SqlQueries;
using Crosslog.Crossdesk360.Resources.Resources;
using Mapsy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Data.Common;
using System.Globalization;
using static Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results.OrderReturnResult;
using static Crosslog.Crossdesk360.Domain.RequestModels.ReturnRequests;
#endregion

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class ReturnService(IGlobalCustomerRepository repository,
        IToolsService toolsService,
        IPrinterService printerService,
        IUserContext userContext,
        IQuickAccessService quickAccessService,
        IGlobalCustomerService globalCustomerService,                   
        ICustomExceptionService customExceptionService) : IReturnService
    {
        public async Task<Result> GetOrderReturnAsync(string returnNumber, int customerId, CancellationToken cancellationToken = default)
        {
            OrderReturnEFQueryResult? orderReturnResult = await GetOrdersReturnAsync(returnNumber, customerId, cancellationToken);

            if (orderReturnResult == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ReturnNotFound, cancellationToken);
                
            OrderReturnResult orderReturn = orderReturnResult!.AdaptTo<OrderReturnResult>();

            orderReturn.Lines = await GetOrderReturnRetailWithInformationAsync(customerId, returnNumber, cancellationToken);
            orderReturn.Events = await GetOrderReturnEventsAsync(orderReturn.OrderReturnId, cancellationToken);
            return Result.Success(orderReturn);
        }

        public async Task<OrderReturnEFQueryResult?> GetOrdersReturnAsync(string returnNumber, int customerId, CancellationToken cancellationToken)
         => await repository.GetSqlQuery<OrderReturnEFQueryResult>(ReturnQueries.SQL_ORDER_RETURN_GET,
                new MySqlParameter("CustomerId", customerId),
                new MySqlParameter("ReturnNumber", returnNumber))
                .FirstOrDefaultAsync(cancellationToken);

        public async Task<List<OrderReturnResult.EventEntity>> GetOrderReturnEventsAsync(int orderReturnId, CancellationToken cancellationToken)
            => await repository.GetSqlQuery<OrderReturnResult.EventEntity>(ReturnQueries.SQL_ORDER_RETURN_EVENT_GET,
                new MySqlParameter("OrderReturnId", orderReturnId))
                .ToListAsync(cancellationToken);

        public async Task<List<OrderReturnResult.LineResult>> GetOrderReturnRetailWithInformationAsync(int customerId, string returnNumber, CancellationToken cancellationToken)
        {
            SqlBuilder sqlBuilder = ReturnQueries.BuildGetOrderReturnRetailWithInfoSQL(customerId, returnNumber);

            List<ReturnFlatLineEntity> orderReturnRetailInfo = await repository
                .GetSqlQuery<ReturnFlatLineEntity>(sqlBuilder.ToSql(), sqlBuilder.GetMySqlParams())
                .ToListAsync(cancellationToken);

            return orderReturnRetailInfo.GroupBy(x => new { x.OrderReturnRetailId, x.Code, x.BarCode, x.BarCodeInternal, x.ExternalCode, x.Label, x.InitialQuantity, x.CurrentQuantity },
                            (key, Values) =>
                            {
                                return new OrderReturnResult.LineResult
                                {
                                    OrderReturnRetailId = key.OrderReturnRetailId,
                                    Code = key.Code ?? string.Empty,
                                    BarCode = key.BarCode ?? string.Empty,
                                    BarCodeInternal = key.BarCodeInternal ?? string.Empty,
                                    ExternalCode = key.ExternalCode ?? string.Empty,
                                    Label = key.Label ?? string.Empty,
                                    InitialQuantity = key.InitialQuantity,
                                    CurrentQuantity = key.CurrentQuantity,
                                    QualityCode = Values.FirstOrDefault()?.QualityCode ?? string.Empty,
                                    QualityLabel = Values.FirstOrDefault()?.QualityLabel ?? string.Empty,
                                    LineInformations = Values.Select(x => new OrderReturnResult.LineResult.LineInformationResult
                                    {
                                        QualityCode = x.QualityCode ?? string.Empty,
                                        QualityLabel = x.QualityLabel ?? string.Empty,
                                        Comment = x.Comment ?? string.Empty,
                                    }).ToList()
                                };
                            }).ToList();

        }

        public async Task<IEnumerable<RetourRechercheResult>> GetCustomerOrderAsync(GetCustomerOrderQuery query, int customerId, CancellationToken cancellationToken = default)
        {
            SqlBuilder sqlBuilder = await ConstructQuerySearchReturns(query, customerId);

            return await repository.GetSqlQuery<RetourRechercheResult>(sqlBuilder.ToSql(),
             sqlBuilder.GetMySqlParams())
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<OrderReturnMotiveResult>> GetOrderReturnMotiveAsync(int customerId, bool getMotiveActive = false, CancellationToken cancellationToken = default)
        {
            string? filterReturnMotives = await globalCustomerService.GetParameterValueAsync(customerId, AppConsts.CustomerParameters.FilterReturnMotives, cancellationToken);

            IQueryable<OrderReturnMotive> query = repository.GetQuery<OrderReturnMotive>();

            if (!string.IsNullOrEmpty(filterReturnMotives) && filterReturnMotives != "0")
            {
                string[] codes = filterReturnMotives.Split(',');
                query = query.Where(x => codes.Contains(x.Code));
            }

            if (getMotiveActive)
            {
                query = query.Where(x => x.Display == 1);
            }

            return await query
                        .AsNoTracking()
                        .OrderBy(motive => motive.DisplaySorting == 0 ? 999999 : motive.DisplaySorting)
                        .ThenBy(motive => motive.Label)
                        .Select(motive => new OrderReturnMotiveResult
                        {
                            OrderReturnMotiveId = motive.OrderReturnMotiveId,
                            Code = motive.Code,
                            Label = motive.Label,
                            Display = motive.Display,
                            DisplaySorting = motive.DisplaySorting
                        }).ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<OrderReturnProductQualityResult>> GetOrderReturnQualityAsync(int customerId, CancellationToken cancellationToken = default)
        {
            List<OrderReturnProductQuality> result = await repository.GetQuery<OrderReturnProductQuality>()
                         .AsNoTracking()
                         .Where(x => x.CustomerId == customerId)
                         .ToListAsync(cancellationToken);

            return result.AdaptTo<List<OrderReturnProductQualityResult>>();
        }

        public async Task<bool> UpdateOrderReturnAsync(UpdateOrderReturnCommand command, CancellationToken cancellationToken = default)
        {
            OrderReturn? orderReturn = await repository.GetQuery<OrderReturn>()
                            .FirstOrDefaultAsync(o => o.OrderReturnId == command.OrderReturnId, cancellationToken);

            if (orderReturn == null) return false;

            orderReturn.OrderReturnMotiveCode = command.MotiveCode;
            orderReturn.Comment = command.Comment;
            await repository.UpdateAsync<OrderReturn>(orderReturn, cancellationToken: cancellationToken);
            return true;
        }

        public async Task<string> GenerateCustomerReturnAsync(GenerateCustomerReturnCommand command, CancellationToken cancellationToken = default)
        {
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            int customerId = userContext.CustomerId;

            command.OrderReturnRequired = await globalCustomerService.GetParameterValueAsync(customerId, AppConsts.ReturnConsts.Annonce_Retour_Required, cancellationToken) == "1";
            string? returnNumber = string.Empty;

            if (!string.IsNullOrWhiteSpace(command.OrderNumber))
            {
                returnNumber = await repository.GetQuery<OrderReturn>()
                                       .AsNoTracking()
                                       .Where(o => o.CustomerId == customerId
                                                  && o.OrderNumber == command.OrderNumber
                                                  && (o.State == 10 || o.State == 20))
                                       .Select(o => o.ReturnNumber)
                                       .FirstOrDefaultAsync(cancellationToken);
            }
            else if (string.IsNullOrWhiteSpace(returnNumber) && command.OrderReturnId > 0)
            {
                OrderReturn? orderreturn = await repository.GetQuery<OrderReturn>()
                                      .AsNoTracking()
                                      .Where(o => o.CustomerId == customerId
                                                 && o.OrderReturnId == command.OrderReturnId
                                                 && (o.State == 10 || o.State == 20))
                                      .FirstOrDefaultAsync(cancellationToken);

                if (orderreturn != null)
                {
                    returnNumber = orderreturn.ReturnNumber;

                    if (string.IsNullOrWhiteSpace(command.OrderNumber)) command.OrderNumber = orderreturn.ReturnNumber;
                }
            }

            if (!string.IsNullOrEmpty(returnNumber)) return returnNumber;
            else if (command.OrderReturnRequired)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NoReturnAnnouncement, cancellationToken);

            if (string.IsNullOrWhiteSpace(command.OrderNumber))
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ReturnCreationFailled, cancellationToken);

            OrderReturnResult orderReturnResult = new OrderReturnResult();
            orderReturnResult.OrderNumber = command.OrderNumber;
            orderReturnResult.ReturnNumber = "RET_" + command.OrderNumber;
            orderReturnResult.Lines = await GetCustomerOrderRetailAsync(customerId, command.OrderNumber, cancellationToken);
            int orderReturnCount = await repository.GetQuery<OrderReturn>()
                                .AsNoTracking()
                                .Where(o => o.CustomerId == customerId && o.OrderNumber == command.OrderNumber)
                                .CountAsync(cancellationToken);

            if (orderReturnCount > 0)
            {
                orderReturnResult.ReturnNumber += "-" + orderReturnCount.ToString(CultureInfo.InvariantCulture);
            }

            await CreateCustomerReturnAsync(orderReturnResult, customerId, login, cancellationToken);

            return orderReturnResult.ReturnNumber;
        }

        public async Task<Result> ValidateOrderReturnAsync(ValidateOrderReturnCommand command, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(command.ProductCode))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductCodeRequired, cancellationToken);
            }
            if (string.IsNullOrEmpty(command.QualityCode))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.QualityCodeRequired, cancellationToken);
            }
            int customerId = userContext.CustomerId;
            Result currentOrderResullt = await GetOrderReturnAsync(command.ReturnNumber, customerId, cancellationToken);
            OrderReturnResult? currentOrder = currentOrderResullt.Data as OrderReturnResult;
            LineResult? currentLineEntity = currentOrder?.Lines.Select(x => new OrderReturnResult.LineResult
            {
                OrderReturnRetailId = x.OrderReturnRetailId,
                Code = x.Code,
                BarCode = x.BarCode,
                BarCodeInternal = x.BarCodeInternal,
                ExternalCode = x.ExternalCode,
                Label = x.Label,
                BtnDecreaseQty = x.BtnDecreaseQty,
                InitialQuantity = x.InitialQuantity,
                CurrentQuantity = x.CurrentQuantity,
                NewProduct = x.NewProduct,
                LineInformationTable = x.LineInformationTable,
                QualityCode = x.QualityCode,
                QualityLabel = x.QualityLabel

            })
                .FirstOrDefault(x => string.Equals(x.Code, command.ProductCode, StringComparison.OrdinalIgnoreCase));
            if (currentLineEntity == null)
            {
                ProductRetailResult? productEntity = await GetProductRetailAsync(customerId, command.ProductCode, cancellationToken);
                if (productEntity == null)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductNotExist, cancellationToken);
                }

                currentLineEntity = new OrderReturnResult.LineResult
                {
                    BarCode = productEntity!.BarCode,
                    BarCodeInternal = productEntity.BarCodeInternal,
                    Code = productEntity.ProductCode,
                    ExternalCode = productEntity.ProductCodeExternal,
                    Label = productEntity.Title,
                    NewProduct = true
                };
            }
            if (!string.IsNullOrEmpty(command.Etiquette))
            {
                PrinterAddressResult? printer = await printerService.GetPrinterByNameAsync(command.PrinterName, cancellationToken);
                string printerUrl = printer?.Url ?? string.Empty;
                await ProductBarCodeAsync(printerUrl,
                    command.PrinterName,
                    command.ProductCode,
                    int.Parse(command.Etiquette, CultureInfo.InvariantCulture), cancellationToken);
            }
            List<LineResult.LineInformationResult> lineInformationEntities = new List<OrderReturnResult.LineResult.LineInformationResult>();
            for (int i = 0; i < command.Quantity; i++)
            {
                LineResult.LineInformationResult lineInformationEntity = new OrderReturnResult.LineResult.LineInformationResult
                {
                    QualityCode = command.QualityCode,
                    Comment = command.Comment,
                    NewInformation = true
                };

                lineInformationEntities.Add(lineInformationEntity);
            }
            OrderReturnResult orderReturnResult = new OrderReturnResult
            {
                OrderReturnId = command.OrderReturnId,
                OrderNumber = command.OrderNumber,
                ReturnNumber = command.ReturnNumber,
                State = command.State,
                MotiveCode = command.MotiveCode
            };

            CustomerInfoResult? customer = await globalCustomerService.GetCustomerByIdAsync(customerId, cancellationToken);
            await ValidateRetourRetailAsync(new ValidateRetourRetailRequest
            {
                CustomerId = customerId,
                OrderReturnResult = orderReturnResult,
                LineResult = currentLineEntity,
                LineInformationResult = lineInformationEntities.ToArray(),
                GroupNumber = command.GroupNumber,
                Login = customer?.Name ?? string.Empty,
                Quantity = command.Quantity
            }, cancellationToken);

            return Result.Success(true);
        }

        public async Task<List<OrderReturnResult.LineResult>> GetCustomerOrderRetailAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
                    => await repository.GetQuery<OrderLine>()
                                    .Where(ol => ol.CustomerId == customerId && ol.OrderNumber == orderNumber)
                                    .Join(repository.GetQuery<Product>(),
                                          ol => new { ol.ProductCode, ol.CustomerId },
                                          p => new { p.ProductCode, p.CustomerId },
                                          (ol, p) => new OrderReturnResult.LineResult
                                          {
                                              Code = ol.ProductCode ?? string.Empty,
                                              InitialQuantity = ol.CurrentQuantity - ol.ReturnQuantity,
                                              Label = p.ProductName ?? string.Empty
                                          })
                                    .AsNoTracking()
                                    .ToListAsync(cancellationToken);

        public async Task<Order?> GetOrderForReturnByOrderReferenceAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
        {
            string? returnsRefValue = await repository.GetQuery<CustomerParameter>()
                                    .Join(
                                        repository.GetQuery<CustomerParameterSetting>(),
                                        customerParameter => customerParameter.CustomerParameterId,
                                        customerParameterSetting => customerParameterSetting.CustomerParameterId,
                                        (customerParameter, customerParameterSetting) => new { customerParameter, customerParameterSetting }
                                    )
                                    .Where(joined => joined.customerParameterSetting.CustomerId == customerId
                                                     && joined.customerParameter.Code == AppConsts.ReturnConsts.CREATE_RETURNS_REF
                                                     && joined.customerParameterSetting.OrderNatureId == null)
                                    .Select(joined => joined.customerParameter.Name)
                                    .FirstOrDefaultAsync(cancellationToken);

            IQueryable<Order> orderQuery = repository.GetQuery<Order>().Where(o => o.CustomerId == customerId);

            if (returnsRefValue == "1") orderQuery = orderQuery.Where(o => o.ExternalNumber == orderNumber);
            else orderQuery = orderQuery.Where(o => o.OrderNumber == orderNumber);

            return await orderQuery.FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<int> CreateOrderReturnAsync(int customerId, OrderReturnResult orderReturnResult, CancellationToken cancellationToken)
        {
            OrderReturn orderReturn = new OrderReturn
            {
                CustomerId = customerId,
                ReturnNumber = orderReturnResult.ReturnNumber,
                OrderNumber = orderReturnResult.OrderNumber,
                OrderReturnMotiveCode = orderReturnResult.MotiveCode,
                State = orderReturnResult.State,
                CreatedDate = DateTime.Now,
                Comment = orderReturnResult.Comment,
                Email = orderReturnResult.CustomerEmail
            };

            await repository.AddAsync(orderReturn, cancellationToken: cancellationToken);

            return orderReturn.OrderReturnId;
        }

        public async Task<int> CreateOrderReturnRetailAsync(int customerId, int orderReturnId, OrderReturnResult.LineResult orderReturnRetailEntity)
        {
            OrderReturnRetail orderReturnRetail = new OrderReturnRetail
            {
                CustomerId = customerId,
                OrderReturnId = orderReturnId,
                ProductCode = orderReturnRetailEntity.Code,
                ProductQuantity = orderReturnRetailEntity.InitialQuantity,
                ProductQuantityReceipt = orderReturnRetailEntity.CurrentQuantity
            };

            await repository.AddAsync(orderReturnRetail);

            return orderReturnRetail.OrderReturnRetailId;
        }

        public async Task CreateOrderReturnEventAsync(int customerId, int orderReturnId, string code, string login, string state, string comment, CancellationToken cancellationToken, bool saveChanges = true)
        {
            OrderReturnEvent orderReturnEvent = new OrderReturnEvent
            {
                CustomerId = customerId,
                OrderReturnId = orderReturnId,
                Code = code,
                CreatedDate = DateTime.Now,
                CreatedLogin = login,
                State = state,
                Comment = comment
            };

            await repository.AddAsync(orderReturnEvent, saveChanges, cancellationToken: cancellationToken);
        }

        public async Task<Result> CreateCustomerReturnAsync(OrderReturnResult orderReturnResult, int customerId, string login, CancellationToken cancellationToken = default)
        {
            OrderReturnResult? orderReturnCurrent = await repository.GetQuery<OrderReturn>()
                          .Where(or => or.CustomerId == customerId && or.ReturnNumber == orderReturnResult.ReturnNumber)
                          .AsNoTracking()
                          .Select(or => new OrderReturnResult
                          {
                              OrderReturnId = or.OrderReturnId,
                              CustomerId = or.CustomerId,
                              ReturnNumber = or.ReturnNumber,
                              OrderNumber = or.OrderNumber ?? string.Empty,
                              State = or.State,
                              CreatedDate = or.CreatedDate,
                              Comment = or.Comment ?? string.Empty
                          })
                          .FirstOrDefaultAsync(cancellationToken);

            if (orderReturnCurrent != null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ReturnNumberAlreadyExists, cancellationToken);

            if (!string.IsNullOrEmpty(orderReturnResult.OrderNumber))
            {
                Order? order = await GetOrderForReturnByOrderReferenceAsync(customerId, orderReturnResult.OrderNumber, cancellationToken);

                if (order != null && orderReturnResult.OrderNumber != order.OrderNumber)
                {
                    orderReturnResult.OrderNumber = order.OrderNumber;
                }
            }
            orderReturnResult.State = 10;

            orderReturnResult.OrderReturnId = await CreateOrderReturnAsync(customerId, orderReturnResult, cancellationToken);

            if (orderReturnResult.Lines?.Count > 0)
            {
                List<OrderReturnRetail> orderReturnRetails = new List<OrderReturnRetail>();
                foreach (OrderReturnResult.LineResult lineEntity in orderReturnResult.Lines)
                {
                    orderReturnRetails.Add(new OrderReturnRetail
                    {
                        CustomerId = customerId,
                        OrderReturnId = orderReturnResult.OrderReturnId,
                        ProductCode = lineEntity.Code,
                        ProductQuantity = lineEntity.InitialQuantity,
                        ProductQuantityReceipt = lineEntity.CurrentQuantity
                    });
                }

                await repository.AddRangeAsync(orderReturnRetails, cancellationToken: cancellationToken);
            }
            if (orderReturnResult.PackReturns?.Length > 0)
            {
                List<PackReturn> packReturns = [];
                foreach (OrderReturnResult.PackReturnEntity packReturnEntity in orderReturnResult.PackReturns)
                {
                    packReturns.Add(new PackReturn
                    {
                        CustomerId = customerId,
                        OrderNumber = orderReturnResult.OrderNumber,
                        TrackingNumber = packReturnEntity.TrackingNumber,
                        CarrierCode = packReturnEntity.CarrierCode,
                        CreatedDate = DateTime.Now
                    });
                }

                await repository.AddRangeAsync(packReturns, cancellationToken: cancellationToken);
            }

            await CreateOrderReturnEventAsync(customerId, orderReturnResult.OrderReturnId, "10", login, "10", string.Empty, cancellationToken: cancellationToken);
            return Result.Success();
        }

        public async Task<Result> ValidateRetourRetailAsync(ValidateRetourRetailRequest request, CancellationToken cancellationToken)
        {
            LineResult lineResult = request.LineResult;
            int customerId = request.CustomerId;
            OrderReturnResult orderReturnResult = request.OrderReturnResult;
            return await repository.ExecuteInTransactionAsync(async () =>
            {
                if (lineResult.NewProduct)
                {
                    lineResult.OrderReturnRetailId = await CreateOrderReturnRetailAsync(customerId, orderReturnResult.OrderReturnId, lineResult);
                    lineResult.NewProduct = false;
                }
                await UpdateOrderReturnRetailAsync(orderReturnResult.OrderReturnId, lineResult.Code, request.Quantity);

                await UpdateOrderLineAsync(request.CustomerId, orderReturnResult.OrderNumber, lineResult.Code, lineResult.CurrentQuantity + request.Quantity);


                List<RetourQualityResult> returnQualities = await GetRetourQualityActionsAsync(customerId,
                    request.LineInformationResult.Select(x => x.QualityCode).ToArray());

                List<ProductLotResult> productLots = await GetItemProductLotsAsync(customerId,
                    lineResult.Code,
                    request.LineInformationResult.Select(x => x.LotCode).ToArray(),
                    cancellationToken);

                List<OrderingGroupEntity> orderingGroupsEntities = await GetOrderingGroupsAsync(int.Parse(request.GroupNumber, CultureInfo.InvariantCulture),
                                                                    lineResult.Code,
                                                                    customerId,
                                                                    request.LineInformationResult.Select(x => x.LotCode).ToArray(),
                                                                    cancellationToken);

                int quantityRebut = 0;
                int quantityPicking = 0;

                List<ProductLot> addProductLots = [];
                List<ProductLot> updateProductLots = [];
                List<OrderReturnRetailInformation> orderReturnRetailInfoList = [];
                foreach (OrderReturnResult.LineResult.LineInformationResult lineInformation in request.LineInformationResult)
                {
                    if (lineInformation.NewInformation)
                    {
                        orderReturnRetailInfoList.Add(new OrderReturnRetailInformation
                        {
                            OrderReturnRetailId = lineResult.OrderReturnRetailId,
                            QualityCode = lineInformation.QualityCode ?? string.Empty,
                            Comment = lineInformation.Comment ?? string.Empty
                        });

                        string retourQualityAction = returnQualities
                                                     .Where(x => x.Code == lineInformation.QualityCode)
                                                     .Select(x => x.TreatmentCode)
                                                     .First();

                        if (retourQualityAction.Equals("REB", StringComparison.OrdinalIgnoreCase))
                        {
                            quantityRebut++;
                            if (!string.IsNullOrEmpty(lineInformation.LotCode))
                            {
                                ProductLotResult? ProductLotResult = productLots
                                                .Find(x => x.ProductLotCode == lineInformation.LotCode);

                                if (ProductLotResult == null)
                                {
                                    addProductLots.Add(new ProductLot
                                    {
                                        ProductCode = lineResult.Code,
                                        ProductLotCode = lineInformation.LotCode,
                                        ExpiredDate = DateTime.Parse(lineInformation.ExpiredDate, CultureInfo.InvariantCulture),
                                        CustomerId = customerId,
                                        ReceiptQuantity = 0,
                                        ReceiptReserveQuantity = 0,
                                        ReceiptRebutQuantity = 1
                                    });
                                }
                                else
                                {
                                    ProductLot productLot = ProductLotResult.AdaptTo<ProductLot>();
                                    productLot.ReceiptQuantity = 0;
                                    productLot.ReceiptTransfertQuantity = 0;
                                    productLot.ReceiptReserveQuantity = 0;
                                    productLot.ReceiptRebutQuantity = 1;
                                    updateProductLots.Add(productLot);
                                }
                            }
                        }
                        else
                        {
                            quantityPicking++;
                            if (!string.IsNullOrEmpty(lineInformation.LotCode))
                            {
                                ProductLotResult? ProductLotResult = productLots.Find(x => x.ProductLotCode == lineInformation.LotCode);

                                if (ProductLotResult == null)
                                {
                                    addProductLots.Add(new ProductLot
                                    {
                                        ProductCode = lineResult.Code,
                                        ProductLotCode = lineInformation.LotCode,
                                        ExpiredDate = DateTime.Parse(lineInformation.ExpiredDate, CultureInfo.InvariantCulture),
                                        CustomerId = customerId,
                                        ReceiptQuantity = 1,
                                        ReceiptReserveQuantity = 0,
                                        ReceiptRebutQuantity = 0
                                    });
                                }
                                else
                                {
                                    ProductLot productLot = ProductLotResult.AdaptTo<ProductLot>();
                                    productLot.ReceiptQuantity = 1;
                                    productLot.ReceiptTransfertQuantity = 0;
                                    productLot.ReceiptReserveQuantity = 0;
                                    productLot.ReceiptRebutQuantity = 0;
                                    updateProductLots.Add(productLot);
                                }
                            }
                        }

                        OrderingGroupEntity? orderingGroupEntity = orderingGroupsEntities.Find(x => x.ProductLotCode == lineInformation.LotCode);

                        if (orderingGroupEntity == null)
                        {
                            orderingGroupEntity = new OrderingGroupEntity();
                            orderingGroupEntity.CustomerId = customerId;
                            orderingGroupEntity.GroupNumber = int.Parse(request.GroupNumber, CultureInfo.InvariantCulture);
                            orderingGroupEntity.ProductCode = lineResult.Code;
                            orderingGroupEntity.BarCode = lineResult.BarCode ?? string.Empty;
                            orderingGroupEntity.BarCodeInternal = lineResult.BarCodeInternal ?? string.Empty;
                            orderingGroupEntity.ExternalCode = lineResult.ExternalCode ?? string.Empty;
                            orderingGroupEntity.EventStock = "20";
                            orderingGroupEntity.EventSource = orderReturnResult.ReturnNumber;

                            if (retourQualityAction.Equals("REB", StringComparison.OrdinalIgnoreCase))
                            {
                                orderingGroupEntity.QuantityRebut = 1;
                            }
                            else
                            {
                                orderingGroupEntity.QuantityPicking = 1;
                            }
                            orderingGroupEntity.ProductLotCode = lineInformation?.LotCode ?? string.Empty;
                            orderingGroupEntity.CreatedDate = DateTime.Now;
                            orderingGroupEntity.ReceiptTime = DateTime.Now;
                            orderingGroupEntity.ReceiptLogin = request.Login;

                            await CreateEnsembleAsync(orderingGroupEntity, cancellationToken, false);
                        }
                        else
                        {
                            if (retourQualityAction.Equals("REB", StringComparison.OrdinalIgnoreCase))
                            {
                                orderingGroupEntity.QuantityRebut += 1;
                            }
                            else
                            {
                                orderingGroupEntity.QuantityPicking += 1;
                            }
                            await UpdateEnsembleAsync(orderingGroupEntity, cancellationToken, false);
                        }
                        if (await EnsembleHaveProductCodeForAnotherCustomerAsync(int.Parse(request.GroupNumber, CultureInfo.InvariantCulture), orderingGroupEntity))
                        {
                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductWithSameReferenceExists, cancellationToken);
                        }

                        lineInformation!.NewInformation = false;
                    }
                }

                await CreateOrderReturnRetailsInformationAsync(orderReturnRetailInfoList, false, cancellationToken);
                await UpdateProductQuantityReceiptAsync(customerId, lineResult.Code, quantityPicking, 0, quantityRebut, 0, cancellationToken, false);
                await CreateProductLotsAsync(addProductLots, cancellationToken, false);
                await UpdateProductLotsAsync(updateProductLots, cancellationToken, false);

                if (orderReturnResult.State != 15)
                {
                    await UpdateOrderReturnStateAsync(orderReturnResult.OrderReturnId, 15, cancellationToken, false);
                    await CreateOrderReturnEventAsync(customerId, orderReturnResult.OrderReturnId, "20", request.Login, "15", string.Empty, cancellationToken, false);
                    orderReturnResult.State = 15;
                }

                await repository.SaveChangesAsync(cancellationToken);
                return Result.Success();
            }, cancellationToken);
        }

        private async Task<int> GetMinOrderIdAsync(int customerId, CancellationToken cancellationToken = default)
        {
            return await repository.GetSqlQuery<int>(ReturnQueries.SQL_MIN_ORDER_ID_GET,
                new MySqlParameter("CustomerId", customerId)).FirstOrDefaultAsync(cancellationToken);
        }

        private async Task<SqlBuilder> ConstructQuerySearchReturns(GetCustomerOrderQuery query, int customerId)
        {
            SqlBuilder sqlBuilder = SqlBuilder
                            .From<DeliveryAddress>()
                            .Join<DeliveryAddress, Order>(JoinType.Inner, (da, o) => da.DeliveryAddressId == o.IndexDelivery)
                            .Join<Order, OrderLine>(JoinType.Inner, (o, ol) => o.CustomerId == ol.CustomerId && o.OrderNumber == ol.OrderNumber)
                            .Join<OrderLine, Product>(JoinType.Inner, (ol, p) => ol.CustomerId == p.CustomerId && ol.ProductCode == p.ProductCode)
                            .Join<Order, OrderState>(JoinType.Inner, (o, os) => o.StateCode == os.Code)
                            .Join<Order, Domain.Models.Pack>(JoinType.Left, (o, pk) => pk.CustomerId == o.CustomerId && pk.OrderNumber == o.OrderNumber)
                            .Join<Order, OrderReturn>(JoinType.Left, (o, or) => or.CustomerId == o.CustomerId && or.OrderNumber == o.OrderNumber && new[] { 10, 20, 15 }.Contains(or.State))
                            .Join<Order, PackReturn>(JoinType.Left, (o, pr) => pr.CustomerId == o.CustomerId && pr.OrderNumber == o.OrderNumber)
                            .Where<OrderState>(os => !new[] { "10", "116", "101", "102", "73", "95" }.Contains(os.Code))
                            .Where<Order>(o => o.CustomerId == customerId)
                            .Distinct()
                            .SelectField<Order>(o => o.CustomerId)
                            .SelectField<Order>(o => o.OrderDate!, "Date")
                            .SelectField<DeliveryAddress>(da => da.LastName!, "CustomerName")
                            .SelectField<DeliveryAddress>(da => da.FirstName!, "CustomerFirstName")
                            .SelectField<DeliveryAddress>(da => da.ZipCode!, "PostalCode")
                            .SelectField<OrderReturn>(or => or.ReturnNumber)
                            .SelectRaw(@"coalesce(`order`.OrderNumber,`orderreturn`.OrderNumber)OrderNumber,
                                         case when `order`.OrderId is null then 'Non' else 'Oui' end IsExpeditionOrderExists,
                                         concat('OrderReturnId=',coalesce(`orderreturn`.OrderReturnId,''),';OrderNumber=',coalesce(`order`.OrderNumber,''))KeyField")
                            .Limit(100);

            if (!string.IsNullOrEmpty(query.ReturnNumber))
            {
                string returnNumber = SqlQueryTools.EscapeString(query.ReturnNumber);
                sqlBuilder = sqlBuilder.Where<OrderReturn>(
                                or => or.ReturnNumber.StartsWith(returnNumber));
            }

            if (!string.IsNullOrEmpty(query.OrderNumber))
            {
                string orderNumber = SqlQueryTools.EscapeString(query.OrderNumber);
                sqlBuilder = sqlBuilder.Where<Order>(
                                or => or.OrderNumber.StartsWith(orderNumber));
            }

            if (!string.IsNullOrEmpty(query.CustomerName))
            {
                string customerName = SqlQueryTools.EscapeString(query.CustomerName);
                sqlBuilder = sqlBuilder.Where<DeliveryAddress>(
                                or => or.LastName!.StartsWith(customerName));
            }

            if (!string.IsNullOrEmpty(query.CustomerFirstName))
            {
                string customerFirstName = SqlQueryTools.EscapeString(query.CustomerFirstName);
                sqlBuilder = sqlBuilder.Where<DeliveryAddress>(
                                or => or.FirstName!.StartsWith(customerFirstName));
            }

            if (!string.IsNullOrWhiteSpace(query.TrackingNumber))
            {
                string trackingNumber = SqlQueryTools.EscapeString(query.TrackingNumber);
                sqlBuilder = sqlBuilder.WhereRaw(@" ((
                                `Pack`.TrackingNumber LIKE CONCAT(CAST(@trackingNumber AS CHAR), '%') 
                                OR 
                                (`Pack`.PackNumber = @trackingNumber AND `PackReturn`.TrackingNumber = @trackingNumber)
                            ))");

                sqlBuilder.AddParameter("@trackingNumber", trackingNumber);

                return sqlBuilder;
            }
            else
            {
                int minOrderId = await GetMinOrderIdAsync(customerId);

                sqlBuilder = sqlBuilder.Where<Domain.Models.Pack>(
                               x => x.CustomerId == customerId);

                sqlBuilder = sqlBuilder.Where<Product>(
                               x => x.CustomerId == customerId);

                sqlBuilder = sqlBuilder.Where<Order>(
                               x => x.CustomerId == customerId && x.OrderId > minOrderId);

            }

            if (!string.IsNullOrEmpty(query.PostalCode))
            {
                string postalCode = SqlQueryTools.EscapeString(query.PostalCode);
                sqlBuilder = sqlBuilder.Where<DeliveryAddress>(
                                or => or.ZipCode!.StartsWith(postalCode));
            }

            if (!string.IsNullOrEmpty(query.ProductCode))
            {
                string productCode = SqlQueryTools.EscapeString(query.ProductCode);
                sqlBuilder = sqlBuilder.Where<Product>(
                                or => or.ProductCode!.StartsWith(productCode));
            }

            return sqlBuilder;
        }

        public async Task<bool> UpdateOrderReturnRetailAsync(int orderReturnId, string productCode, int quantity, bool isIncrease = true, CancellationToken cancellationToken = default)
        {
            OrderReturnRetail? orderReturnRetail = await repository.GetQuery<OrderReturnRetail>()
                                                   .FirstOrDefaultAsync(x => x.OrderReturnId == orderReturnId
                                                   && x.ProductCode == productCode, cancellationToken);

            if (orderReturnRetail == null) return false;

            if (isIncrease)
                orderReturnRetail.ProductQuantityReceipt = orderReturnRetail.ProductQuantityReceipt + quantity;
            else
                orderReturnRetail.ProductQuantityReceipt = orderReturnRetail.ProductQuantityReceipt - quantity;

            await repository.UpdateAsync(orderReturnRetail, cancellationToken: cancellationToken);

            return true;
        }

        public async Task<bool> UpdateOrderLineAsync(int customerId, string orderNumber, string productCode, int returnQuantity, CancellationToken cancellationToken = default)
        {
            OrderLine? orderLine = await repository.GetQuery<OrderLine>()
                            .FirstOrDefaultAsync(ol => ol.CustomerId == customerId
                            && ol.OrderNumber == orderNumber
                            && ol.ProductCode == productCode, cancellationToken);

            if (orderLine == null) return false;

            orderLine.ReturnQuantity = returnQuantity;

            await repository.UpdateAsync(orderLine, cancellationToken: cancellationToken);
            return true;
        }

        public async Task CreateOrderReturnRetailsInformationAsync(List<OrderReturnRetailInformation> lineInformations, bool saveChanges = true, CancellationToken cancellationToken = default)
        {
            if (lineInformations == null || lineInformations.Count == 0) return;
            await repository.AddRangeAsync(lineInformations, saveChanges, cancellationToken: cancellationToken);
        }

        public async Task<List<RetourQualityResult>> GetRetourQualityActionsAsync(int customerId, string[] productQualityCodes, CancellationToken cancellationToken = default)
                                        => await repository.GetQuery<OrderReturnProductQuality>()
                                         .Where(o => o.CustomerId == customerId && productQualityCodes.Contains(o.Code))
                                         .Select(o => new RetourQualityResult
                                         {
                                             TreatmentCode = o.TreatmentCode,
                                             Code = o.Code
                                         })
                                         .ToListAsync(cancellationToken);

        public async Task<string> GetRetourQualityActionAsync(int customerId, string productQualityCode, CancellationToken cancellationToken = default)
        {
            string? result = await repository.GetQuery<OrderReturnProductQuality>()
                                         .Where(o => o.CustomerId == customerId && o.Code == productQualityCode)
                                         .Select(o => o.TreatmentCode)
                                         .FirstOrDefaultAsync(cancellationToken);

            return result ?? string.Empty;
        }

        public async Task<bool> UpdateProductQuantityReceiptAsync(int customerId, string productCode, int quantityPicking, int quantityReserve, int quantityRebut, int quantityTransfert, CancellationToken cancellationToken, bool saveChanegs = true)
        {
            Product? product = await repository.GetQuery<Product>()
                                          .Where(p => p.CustomerId == customerId && p.ProductCode == productCode)
                                          .FirstOrDefaultAsync(cancellationToken);

            if (product == null) return false;

            product.ReceiptQuantity = (product.ReceiptQuantity > 0 ? product.ReceiptQuantity : 0) + quantityPicking;
            product.ReceiptReserveQuantity = (product.ReceiptReserveQuantity > 0 ? product.ReceiptReserveQuantity : 0) + quantityReserve;
            product.ReceiptRubbishQuantity = (product.ReceiptRubbishQuantity > 0 ? product.ReceiptRubbishQuantity : 0) + quantityRebut;
            product.ReceiptTransfertQuantity = (product.ReceiptTransfertQuantity > 0 ? product.ReceiptTransfertQuantity : 0) + quantityTransfert;
            await repository.UpdateAsync(product, saveChanegs, cancellationToken: cancellationToken);
            return true;
        }

        public async Task<List<ProductLotResult>> GetItemProductLotsAsync(int customerId, string productReference, string[] lotCodes, CancellationToken cancellationToken = default) => await repository.GetQuery<ProductLot>()
                                                   .Where(p => p.ProductCode == productReference
                                                   && lotCodes.Contains(p.ProductLotCode)
                                                   && p.CustomerId == customerId)
                                                   .Select(p => new ProductLotResult
                                                   {
                                                       ProductLotId = p.ProductLotId,
                                                       ProductCode = p.ProductCode ?? string.Empty,
                                                       ProductLotCode = p.ProductLotCode ?? string.Empty,
                                                       ExpiredDate = p.ExpiredDate,
                                                       CustomerId = p.CustomerId
                                                   })
                                                   .ToListAsync(cancellationToken);

        public async Task CreateProductLotsAsync(List<ProductLot> addProductLots, CancellationToken cancellationToken, bool saveChanges = true)
        {
            if (addProductLots == null || addProductLots.Count == 0) return;

            await repository.AddRangeAsync(addProductLots, saveChanges, cancellationToken: cancellationToken);
        }

        public async Task UpdateProductLotsAsync(List<ProductLot> productLots, CancellationToken cancellationToken, bool saveChanges = true)
        {
            if (productLots == null || productLots.Count == 0) return;

            await repository.UpdateRangeAsync(productLots, saveChanges, cancellationToken: cancellationToken);
        }

        public async Task UpdateProductLotQuantityReceiptAsync(string productCode, string productLotCode, int customerId, int quantityPicking, int quantityReserve, int quantityRebut, int quantityTransfert, CancellationToken cancellationToken = default)
        {
            ProductLot? productLot = await repository.GetQuery<ProductLot>()
                                             .Where(p => p.ProductCode == productCode && p.ProductLotCode == productLotCode && p.CustomerId == customerId)
                                             .FirstOrDefaultAsync(cancellationToken);

            if (productLot != null)
            {
                productLot.ReceiptQuantity = (productLot.ReceiptQuantity > 0 ? productLot.ReceiptQuantity : 0) + quantityPicking;
                productLot.ReceiptReserveQuantity = (productLot.ReceiptReserveQuantity > 0 ? productLot.ReceiptReserveQuantity : 0) + quantityReserve;
                productLot.ReceiptRebutQuantity += quantityRebut;
                productLot.ReceiptTransfertQuantity = (productLot.ReceiptTransfertQuantity > 0 ? productLot.ReceiptTransfertQuantity : 0) + quantityTransfert;

                await repository.UpdateAsync(productLot, cancellationToken: cancellationToken);
            }
        }

        public async Task<List<OrderingGroupEntity>> GetOrderingGroupsAsync(int groupNumber, string productCode, int customerId, string[] productLotCode, CancellationToken cancellationToken = default)
        {

            List<OrderingGroup> orderingGroups = await repository.GetQuery<OrderingGroup>()
                                .Where(x => x.GroupNumber == groupNumber &&
                                x.ProductCode == productCode &&
                                x.CustomerId == customerId &&
                                productLotCode.Contains(x.ProductLotCode)).ToListAsync(cancellationToken);


            return orderingGroups.AdaptTo<List<OrderingGroupEntity>>();
        }

        public async Task<bool> UpdateEnsembleAsync(OrderingGroupEntity orderingGroupEntity, CancellationToken cancellationToken, bool saveChanges = true)
        {
            if (orderingGroupEntity == null) return false;

            OrderingGroup? orderingGroup = await repository.GetQuery<OrderingGroup>()
                                .FirstOrDefaultAsync(x => x.OrderingGroupId == orderingGroupEntity.OrderingGroupId, cancellationToken);

            if (orderingGroup == null) return false;

            orderingGroup.QuantityReserved = orderingGroupEntity.QuantityReserved;
            orderingGroup.LocationIdSource = orderingGroupEntity.LocationIdSource;
            orderingGroup.Sector = orderingGroupEntity.Sector;
            orderingGroup.SupplierArrivalRetailId = orderingGroupEntity.SupplierArrivalRetailId;
            orderingGroup.SupplierArrivalRetailDate = orderingGroupEntity.SupplierArrivalRetailDate;
            orderingGroup.QuantityPicking = orderingGroupEntity.QuantityPicking;
            orderingGroup.QuantityReserve = orderingGroupEntity.QuantityReserve;
            orderingGroup.QuantityRebut = orderingGroupEntity.QuantityRebut;
            orderingGroup.QuantityTransfert = orderingGroupEntity.QuantityTransfert;
            orderingGroup.BarCodeInternal = orderingGroupEntity.BarCodeInternal;

            await repository.UpdateAsync(orderingGroup, saveChanges, cancellationToken: cancellationToken);
            return true;
        }

        public async Task<bool> EnsembleHaveProductCodeForAnotherCustomerAsync(int groupNumber, OrderingGroupEntity orderingGroupEntity, CancellationToken cancellationToken = default)
        {
            OrderingGroup? result = await repository.GetQuery<OrderingGroup>()
                .Where(o => o.GroupNumber == groupNumber && o.CustomerId != orderingGroupEntity.CustomerId &&
                    (o.ProductCode == orderingGroupEntity.ProductCode || o.ExternalCode == orderingGroupEntity.ProductCode || o.BarCode == orderingGroupEntity.ProductCode || o.BarCodeInternal == orderingGroupEntity.ProductCode ||
                    o.ProductCode == orderingGroupEntity.BarCode || o.ExternalCode == orderingGroupEntity.BarCode || o.BarCode == orderingGroupEntity.BarCode || o.BarCodeInternal == orderingGroupEntity.BarCode ||
                    o.ProductCode == orderingGroupEntity.ExternalCode || o.ExternalCode == orderingGroupEntity.ExternalCode || o.BarCode == orderingGroupEntity.ExternalCode || o.BarCodeInternal == orderingGroupEntity.ExternalCode ||
                    o.ProductCode == orderingGroupEntity.BarCodeInternal || o.ExternalCode == orderingGroupEntity.BarCodeInternal || o.BarCode == orderingGroupEntity.BarCodeInternal || o.BarCodeInternal == orderingGroupEntity.BarCodeInternal))
                .FirstOrDefaultAsync(cancellationToken);

            return result != null;
        }

        public async Task<bool> UpdateOrderReturnStateAsync(int orderReturnId, int state, CancellationToken cancellationToken, bool saveChanges = true)
        {
            OrderReturn? orderReturn = await repository.GetQuery<OrderReturn>()
                .FirstOrDefaultAsync(o => o.OrderReturnId == orderReturnId, cancellationToken);

            if (orderReturn == null) return false;

            orderReturn.State = state;

            await repository.UpdateAsync(orderReturn, saveChanges, cancellationToken: cancellationToken);
            return true;
        }

        public async Task<ProductRetailResult?> GetProductRetailAsync(int customerId, string productCode, CancellationToken cancellationToken = default)
        {
            string productCodeInternal = await toolsService.GetProductCodeAsync(customerId, productCode, cancellationToken);
            if (string.IsNullOrEmpty(productCodeInternal))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductCodeUnknown, cancellationToken);
            }

            return await GetProductRetailByCodeInternalAsync(customerId, productCodeInternal);
        }

        public async Task<ProductRetailResult?> GetProductRetailByCodeInternalAsync(int customerId, string productCodeInternal)
        {
            if (string.IsNullOrEmpty(productCodeInternal))
            {
                return null;
            }

            List<Product> productInformations = await toolsService.GetProductionInformationByCodeAsync(customerId, productCodeInternal);
            List<string> products = await toolsService.GetProductCodesAsync(productInformations);
            string? product = products.FirstOrDefault();

            if (product == null)
            {
                return null;
            }

            ProductRetailResult? result = await repository
                          .GetQuery<Product>()
                          .Where(x => x.CustomerId == customerId && x.ProductCode == productCodeInternal)
                          .Select(x => new ProductRetailResult
                          {
                              BarCode = x.BarCode ?? string.Empty,
                              BarCodeInternal = x.BarCodeInternal ?? string.Empty,
                              ProductCode = x.ProductCode ?? string.Empty,
                              ProductCodeExternal = x.ExternalCode,
                              ProductBillingType = (x.ProductBillingTypeId ?? 0).ToString(CultureInfo.InvariantCulture),
                              ProductLocationType = x.DefaultLocationType ?? string.Empty,
                              Quantity = x.Quantity,
                              QuantityRebut = x.RubbishQuantity,
                              QuantityReserve = x.ReservedQuantity,
                              QuantityReceipt = x.ReceiptQuantity,
                              QuantityReserveReceipt = x.ReceiptReserveQuantity,
                              QuantityRebutReceipt = x.ReceiptRubbishQuantity,
                              QuantityTransfertReceipt = x.ReceiptTransfertQuantity,
                              MaxPicking = x.PickingQuantity,
                              ResupplyThreshold = x.ResupplyThreshold,
                              PickingSector = x.PickingSector,
                              ProductAssortmentId = x.ProductAssortmentId,
                              Model = x.Model,
                              Size = x.Size,
                              Color = x.Color,
                              UnitPriceTTC = x.UnitPriceIncludingTva ?? 0,
                              WeeeAmount = x.WeeeAmount,
                              Title = x.ProductName ?? string.Empty,
                              CodeTVA = x.TvaCode,
                              HaveLot = x.LotManaged == 1,
                              Weight = x.CalculatedWeight,
                              PackageCode = x.PackingTypeCode
                          })
                          .FirstOrDefaultAsync();
            return result;
        }

        public async Task<bool> DecreaseQuantityAsync(DecreaseQuantityCommand command, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            OrderReturnResult currentOrderReturnResult = new OrderReturnResult
            {
                OrderReturnId = command!.OrderReturnId,
                OrderNumber = command.OrderNumber,
            };

            return await DecreaseReturnQuantityAsync(
                customerId,
                currentOrderReturnResult,
                command.DecreaseQuantityEntity.Line,
                command.DecreaseQuantityEntity.GroupNumber,
                command.DecreaseQuantityEntity.DecreasedQty,
                command.DecreaseQuantityEntity?.Line?.QualityCode ?? string.Empty,
                cancellationToken
                );
        }

        private async Task<bool> DecreaseReturnQuantityAsync(int customerId, OrderReturnResult orderReturnResult, OrderReturnResult.LineResult lineEntity, string groupNumber, int decreaseQty, string qualityCode, CancellationToken cancellationToken)
        {
            return await repository.ExecuteInTransactionAsync<bool>(async () =>
            {

                List<ReturnLineInformationEntity> orderReturnRetailInformations = await repository.GetQuery<OrderReturnRetailInformation>()
                                                .Where(x => x.OrderReturnRetailId == lineEntity.OrderReturnRetailId && x.QualityCode == qualityCode)
                                                .Take(decreaseQty)
                                                .Select(x => new ReturnLineInformationEntity
                                                {
                                                    OrderReturnRetailInformationId = x.OrderReturnRetailInformationId,
                                                    OrderReturnRetailId = x.OrderReturnRetailId,
                                                    QualityCode = x.QualityCode,
                                                    Comment = x.Comment
                                                })
                                                .ToListAsync(cancellationToken);

                if (orderReturnRetailInformations == null || orderReturnRetailInformations.Count == 0)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.QtyDecreaseFailled, cancellationToken);
                }


                OrderReturnRetail? entity = await repository.GetQuery<OrderReturnRetail>()
                .Where(x => x.OrderReturnId == orderReturnResult.OrderReturnId && x.ProductCode == lineEntity.Code)
                .FirstOrDefaultAsync(cancellationToken);
                if (entity != null)
                {
                    entity.ProductQuantityReceipt += -orderReturnRetailInformations!.Count;
                    await repository.UpdateAsync(entity, cancellationToken: cancellationToken);
                }

                List<OrderReturnRetailInformation> orderReturnRetailInfo = orderReturnRetailInformations!.Select(x => new OrderReturnRetailInformation
                {
                    OrderReturnRetailInformationId = x.OrderReturnRetailInformationId,
                    OrderReturnRetailId = x.OrderReturnRetailId,
                    QualityCode = x.QualityCode,
                    Comment = x.Comment
                }).ToList();

                await repository.RemoveRangeAsync<OrderReturnRetailInformation>(orderReturnRetailInfo, cancellationToken: cancellationToken);

                // Updating OrderLine entity
                OrderLine? orderLine = await repository.GetQuery<OrderLine>()
                    .FirstOrDefaultAsync(x => x.CustomerId == customerId
                                              && x.OrderNumber == orderReturnResult.OrderNumber
                                              && x.ProductCode == lineEntity.Code);

                if (orderLine != null)
                {
                    orderLine.ReturnQuantity = lineEntity.CurrentQuantity - orderReturnRetailInformations!.Count;
                    await repository.UpdateAsync(orderLine);
                }


                foreach (ReturnLineInformationEntity lineInformationEntity in orderReturnRetailInformations!)
                {
                    OrderingGroup? orderingGroupEntity = await repository.GetSqlQuery<OrderingGroup>(
                                    ReturnQueries.SQL_GET_ORDERING_GROUP,
                                    new MySqlParameter("ProductCode", lineEntity.Code),
                                    new MySqlParameter("ProductLotCode", lineInformationEntity.LotCode),
                                    new MySqlParameter("GroupNumber", int.Parse(groupNumber, CultureInfo.InvariantCulture)),
                                    new MySqlParameter("CustomerId", customerId)).FirstOrDefaultAsync(cancellationToken);

                    if (orderingGroupEntity == null)
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.IndicateStorageSet, cancellationToken);
                    }
                    string retourQualityAction = await repository.GetQuery<OrderReturnProductQuality>()
                    .Where(x => x.CustomerId == customerId && x.Code == lineInformationEntity.QualityCode)
                    .Select(x => x.TreatmentCode)
                    .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

                    bool isQuantityRebut = false;
                    if (retourQualityAction.Equals("REB", StringComparison.OrdinalIgnoreCase))
                    {
                        isQuantityRebut = true;
                        if (orderingGroupEntity!.QuantityRebut == 0)
                        {
                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.StorageSetInvalid, cancellationToken);
                        }
                        else if (decreaseQty > orderingGroupEntity.QuantityRebut)
                        {
                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.QuantityInvalid, cancellationToken);
                        }
                        else
                        {
                            await UpdateProductQuantityReceiptAsync(customerId, lineEntity.Code, 0, 0, -1, 0, cancellationToken);
                            if (!string.IsNullOrEmpty(lineInformationEntity.LotCode))
                            {
                                await UpdateProductLotQuantityReceiptAsync(lineEntity.Code,
                                    lineInformationEntity.LotCode,
                                    customerId, 0, 0, -1, 0, cancellationToken);
                            }
                        }
                    }
                    else
                    {
                        if (orderingGroupEntity!.QuantityPicking == 0)
                        {
                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.StorageSetInvalid, cancellationToken);
                        }
                        else if (decreaseQty > orderingGroupEntity.QuantityPicking)
                        {
                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.QuantityInvalid, cancellationToken);
                        }
                        else
                        {
                            await UpdateProductQuantityReceiptAsync(customerId, lineEntity.Code, -1, 0, 0, 0, cancellationToken);

                            if (!string.IsNullOrEmpty(lineInformationEntity.LotCode))
                            {
                                await UpdateProductLotQuantityReceiptAsync(lineEntity.Code, lineInformationEntity.LotCode, customerId, -1, -1, 0, -1);
                            }

                        }           
                    }
                    await UpdateEnsembleAsync(orderingGroupEntity, isQuantityRebut, cancellationToken);
                }
                return true;
            }, cancellationToken);
        }

        private async Task UpdateEnsembleAsync(OrderingGroup orderingGroupEntity, bool isQuantityRebut, CancellationToken cancellationToken)
        {
            if (isQuantityRebut)
            {
                int qtyRebut = orderingGroupEntity.QuantityRebut;
                orderingGroupEntity.QuantityRebut = qtyRebut > 0 ? qtyRebut - 1 : qtyRebut;
            }
            else
            {
                int qtyPicking = orderingGroupEntity.QuantityPicking;
                orderingGroupEntity.QuantityPicking = qtyPicking > 0 ? qtyPicking - 1 : qtyPicking;
            }

            await repository.UpdateAsync<OrderingGroup>(orderingGroupEntity, cancellationToken: cancellationToken);
        }

        public async Task<string> CreateEnsembleAsync(CreateEnsembleCommand command, CancellationToken cancellationToken = default)
        {
            PrinterAddressResult? printer = await printerService.GetPrinterByNameAsync(command.PrinterName, cancellationToken);
            string printerUrl = printer?.Url ?? string.Empty;
            int customerId = userContext.CustomerId;
            string groupNum = await GetNewGroupNumberAsync(new GetNewGroupNumberRequest
            {
                CustomerId = customerId,
                ProductCode = command.ProductCode,
                PrinterName = command.PrinterName,
                PrinterUrl = printerUrl,
                LotCode = string.Empty,
                Login = "Doux Me",
                EventStock = 20,
                EventSource = command.ReturnNumber,
                ProductVariantCode = string.Empty
            }, cancellationToken);
            return groupNum;
        }

        public async Task CreateEnsembleAsync(OrderingGroupEntity orderingGroupEntity, CancellationToken cancellationToken, bool saveChanges = true)
        {
            if (orderingGroupEntity == null) return;

            OrderingGroup orderingGroup = new OrderingGroup
            {
                CustomerId = orderingGroupEntity.CustomerId,
                GroupNumber = orderingGroupEntity.GroupNumber,
                ProductCode = orderingGroupEntity.ProductCode,
                BarCode = orderingGroupEntity.BarCode,
                BarCodeInternal = orderingGroupEntity.BarCodeInternal,
                ExternalCode = orderingGroupEntity.ExternalCode,
                QuantityPicking = orderingGroupEntity.QuantityPicking,
                QuantityReserve = orderingGroupEntity.QuantityReserve,
                QuantityRebut = orderingGroupEntity.QuantityRebut,
                QuantityTransfert = orderingGroupEntity.QuantityTransfert,
                ProductLotCode = orderingGroupEntity.ProductLotCode,
                ProductVariantCode = orderingGroupEntity.ProductVariantCode,
                CreatedDate = orderingGroupEntity.CreatedDate,
                ReceiptTime = orderingGroupEntity.ReceiptTime,
                ReceiptLogin = orderingGroupEntity.ReceiptLogin,
                EventStock = orderingGroupEntity.EventStock,
                EventSource = orderingGroupEntity.EventSource,
                Login = orderingGroupEntity.Login,
                SupplierArrivalRetailId = orderingGroupEntity.SupplierArrivalRetailId,
                SupplierArrivalRetailDate = orderingGroupEntity.SupplierArrivalRetailDate,
                Sector = orderingGroupEntity.Sector,
                LocationIdSource = orderingGroupEntity.LocationIdSource,
                QuantityReserved = orderingGroupEntity.QuantityReserved
            };

            await repository.AddAsync(orderingGroup, saveChanges, cancellationToken: cancellationToken);
        }

        private async Task<string> GetNewGroupNumberAsync(GetNewGroupNumberRequest request, CancellationToken cancellationToken)
        {
            string productCodeInternal = await toolsService.GetProductCodeAsync(request.CustomerId, request.ProductCode, cancellationToken);
            ProductEntity productEntity = new ProductEntity();
            await GetProductRetailByCodeInternalAsync(request.CustomerId, productCodeInternal);
            LigneCommandeFournisseurEntity currentLigneCommandeFournisseurEntity = new LigneCommandeFournisseurEntity();
            currentLigneCommandeFournisseurEntity.ProductBarCode = productEntity.BarCode;
            currentLigneCommandeFournisseurEntity.ProductBarInternalCode = productEntity.BarCodeInternal;
            currentLigneCommandeFournisseurEntity.ProductExternalCode = productEntity.ProductCodeExternal;
            currentLigneCommandeFournisseurEntity.ProductCode = productEntity.ProductCode;
            return await GetNewGroupNumberAsync(request, currentLigneCommandeFournisseurEntity, cancellationToken);
        }

        public async Task<string> GetNewGroupNumberAsync(GetNewGroupNumberRequest request,
            LigneCommandeFournisseurEntity currentLigneCommandeFournisseur,
            CancellationToken cancellationToken)
        {
            string customerCode = await GetCustomerCodeByIdAsync(request.CustomerId);

            request.ProductVariantCode =
                await globalCustomerService.GetParameterValueAsync(
                    request.CustomerId,
                    AppConsts.ReturnConsts.MULTIPLE_VARIANTS_IN_LOCATION,
                    cancellationToken) == "1"
                    ? string.Empty
                    : request.ProductVariantCode;

            OrderingGroupEntity orderingGroupResult = new()
            {
                CustomerId = request.CustomerId,
                ProductCode = currentLigneCommandeFournisseur.ProductCode,
                BarCode = currentLigneCommandeFournisseur.ProductBarCode,
                BarCodeInternal = currentLigneCommandeFournisseur.ProductBarInternalCode,
                ExternalCode = currentLigneCommandeFournisseur.ProductExternalCode,
                QuantityPicking = 0,
                QuantityReserve = 0,
                QuantityRebut = 0,
                ProductLotCode = request.LotCode,
                ProductVariantCode = request.ProductVariantCode,
                CreatedDate = DateTime.Now,
                ReceiptLogin = request.Login,
                ReceiptTime = DateTime.Now,
                EventStock = request.EventStock.ToString(CultureInfo.InvariantCulture),
                EventSource = request.EventSource,
                GroupNumber = await GetCounterAsync(null, null, "OrderingGroup", true, cancellationToken)
            };

            await CreateEnsembleAsync(orderingGroupResult, cancellationToken);

            if (!string.IsNullOrEmpty(request.PrinterUrl))
            {
                await printerService.OrderingGroupAsync(
                    request.PrinterUrl,
                    request.PrinterName,
                    orderingGroupResult.GroupNumber.ToString("000000", CultureInfo.InvariantCulture),
                    customerCode);
            }

            return orderingGroupResult.GroupNumber.ToString(CultureInfo.InvariantCulture);
        }

        public async Task<int> GetCounterAsync(int? warehouseId, int? customerId, string code, bool increment, CancellationToken cancellationToken)
        {
            IQueryable<Counter> query = repository.GetQuery<Counter>();

            query = query
                .Where(x => x.WarehouseId == (warehouseId ?? null))
                .Where(x => x.CustomerId == (customerId ?? null));

            Counter? counter = await query
                .FirstOrDefaultAsync(x => x.Code == code, cancellationToken);

            if (counter is null)
                return 0;

            counter.Value++;

            await repository.UpdateAsync(counter, cancellationToken: cancellationToken);

            return counter.Value;
        }

        public async Task<string> GetCustomerCodeByIdAsync(int customerId)
        {
            Customer? customer = await repository.GetByIdAsync<Customer>(customerId);
            return customer?.Code ?? string.Empty;
        }

        public async Task<Result> ValidateRetourAsync(ValidateRetourCommand command, CancellationToken cancellationToken = default)
        {
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            bool createStockVerification = false;
            int customerId = userContext.CustomerId;
            foreach (OrderReturnResult.LineResult lineEntity in command.OrderReturnResult.Lines)
            {
                if (lineEntity.CurrentQuantity > 0)
                {
                    if (!string.IsNullOrEmpty(command.OrderReturnResult.OrderNumber) && lineEntity.CurrentQuantity > lineEntity.InitialQuantity)
                    {
                        createStockVerification = true;
                    }

                    if (!string.IsNullOrEmpty(command.OrderReturnResult.OrderNumber) && lineEntity.InitialQuantity == 0)
                    {

                        OrderLine? orderLine = await repository.GetQuery<OrderLine>()
                                        .AsNoTracking()
                                        .FirstOrDefaultAsync(x => x.CustomerId == customerId
                                        && x.OrderNumber == command.OrderReturnResult.OrderNumber
                                        && x.ProductCode == lineEntity.Code, cancellationToken);

                        if (orderLine == null)
                        {
                            int orderId = await GetOrderIdAsync(customerId, command.OrderReturnResult.OrderNumber, cancellationToken);
                            int productId = await GetProductIdAsync(customerId, lineEntity.Code, cancellationToken);
                            await CreateOrderRetailAsync(command.OrderReturnResult.OrderNumber, lineEntity.Code, lineEntity.Label, customerId, orderId, productId, cancellationToken);
                        }
                    }
                    List<ReturnLineInformationEntity> orderReturnRetailInformations = await GetLineRetailInformationAsync(lineEntity.OrderReturnRetailId, cancellationToken);
                    if (orderReturnRetailInformations != null)
                    {
                        foreach (ReturnLineInformationEntity lineInformationEntity in orderReturnRetailInformations)
                        {
                            string retourQualityAction = await GetRetourQualityActionAsync(customerId, lineInformationEntity.QualityCode, cancellationToken);

                            if (retourQualityAction.Equals("REB", StringComparison.OrdinalIgnoreCase))
                            {
                                await AddOrderRetailQuantityAsync(true,
                                    customerId,
                                    command.OrderReturnResult.OrderNumber,
                                    lineEntity.Code,
                                    cancellationToken);
                            }
                            else
                            {
                                await AddOrderRetailQuantityAsync(false,
                                    customerId,
                                    command.OrderReturnResult.OrderNumber,
                                    lineEntity.Code,
                                    cancellationToken);
                            }
                        }
                    }
                }
            }
            await UpdateOrderReturnAsync(new UpdateOrderReturnCommand
            {
                MotiveCode = command.OrderReturnResult.MotiveCode,
                Comment = command.OrderReturnResult.Comment
            }, cancellationToken);

            if (createStockVerification)
            {
                List<GetOrdersResult.OrderLineResult> lineEntities = await GetOrderRetailsAsync(customerId,
                    command.OrderReturnResult.OrderNumber,
                    cancellationToken);

                foreach (GetOrdersResult.OrderLineResult lineEntity in lineEntities)
                {
                    await CreateSortingVerificationForProductCodeAsync(lineEntity.Code, 1, 1304, cancellationToken);
                }
            }

            if (!string.IsNullOrEmpty(command.OrderReturnResult.OrderNumber))
            {
                if (await OrderIsAllReturnedAsync(customerId, command.OrderReturnResult.OrderNumber, cancellationToken))
                {
                    await quickAccessService.UpdateOrderStateAsync(customerId, command.OrderReturnResult.OrderNumber, "73", cancellationToken);
                    await quickAccessService.CreateOrderEventAsync(new CreateOrderEventCommand
                    {
                        OrderNumber = command.OrderReturnResult.OrderNumber,
                        EventCode = command.OrderReturnResult.MotiveCode,
                        Comment = string.Empty,
                        OrderState = "73",
                        LockCode = "0"
                    }, true, cancellationToken);
                }
                else
                {
                    await quickAccessService.UpdateOrderStateAsync(customerId, command.OrderReturnResult.OrderNumber, "75", cancellationToken);
                    await quickAccessService.CreateOrderEventAsync(new CreateOrderEventCommand
                    {
                        OrderNumber = command.OrderReturnResult.OrderNumber,
                        EventCode = command.OrderReturnResult.MotiveCode,
                        Comment = string.Empty,
                        OrderState = "75",
                        LockCode = "0"
                    }, true, cancellationToken);

                }
            }
            if (command.OrderReturnResult.ReturnNumber.StartsWith("RET_", StringComparison.OrdinalIgnoreCase))
            {
                if (await OrderReturnIsAllReturnedAsync(command.OrderReturnResult.OrderReturnId, cancellationToken))
                {
                    await UpdateOrderReturnStateAsync(command.OrderReturnResult.OrderReturnId, 31, cancellationToken);
                    await CreateOrderReturnEventAsync(customerId, command.OrderReturnResult.OrderReturnId, "20", login, "31", string.Empty, cancellationToken);
                }
                else
                {
                    await UpdateOrderReturnStateAsync(command.OrderReturnResult.OrderReturnId, 20, cancellationToken);
                    await CreateOrderReturnEventAsync(customerId, command.OrderReturnResult.OrderReturnId, "20", login, "20", string.Empty, cancellationToken);
                }
            }
            else
            {
                if (await OrderReturnIsAllReturnedAsync(command.OrderReturnResult.OrderReturnId, cancellationToken))
                {
                    await UpdateOrderReturnStateAsync(command.OrderReturnResult.OrderReturnId, 30, cancellationToken);
                    await CreateOrderReturnEventAsync(customerId, command.OrderReturnResult.OrderReturnId, "20", login, "30", string.Empty, cancellationToken);
                }
                else
                {
                    await UpdateOrderReturnStateAsync(command.OrderReturnResult.OrderReturnId, 21, cancellationToken);
                    await CreateOrderReturnEventAsync(customerId, command.OrderReturnResult.OrderReturnId, "20", login, "21", string.Empty, cancellationToken);
                }
            }
            return Result.Success();
        }

        public async Task<int> GetOrderIdAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
        {
            Order? order = await repository.GetQuery<Order>()
                                        .AsNoTracking()
                                        .FirstOrDefaultAsync(o => o.CustomerId == customerId && o.OrderNumber == orderNumber, cancellationToken);

            return order?.OrderId ?? 0;
        }

        public async Task<int> GetProductIdAsync(int customerId, string productCode, CancellationToken cancellationToken = default)
        {
            Product? product = await repository.GetQuery<Product>()
                                          .AsNoTracking()
                                          .FirstOrDefaultAsync(p => p.CustomerId == customerId && p.ProductCode == productCode, cancellationToken);

            return product?.ProductId ?? 0;
        }

        public async Task CreateOrderRetailAsync(string orderNumber, string productCode, string productLabel, int customerId, int orderId, int productId, CancellationToken cancellationToken = default)
        {
            OrderLine orderLine = new OrderLine
            {
                OrderNumber = orderNumber,
                ProductCode = productCode,
                ProductName = productLabel,
                Quantity = 0,
                CurrentQuantity = 0,
                CustomerId = customerId,
                OrderId = orderId,
                ProductId = productId
            };

            await repository.AddAsync(orderLine, cancellationToken: cancellationToken);
        }

        public async Task<List<ReturnLineInformationEntity>> GetLineRetailInformationAsync(int orderReturnRetailId, CancellationToken cancellationToken = default)
                                            => await repository.GetQuery<OrderReturnRetailInformation>()
                                                 .Where(ori => ori.OrderReturnRetailId == orderReturnRetailId)
                                                 .Select(ori => new ReturnLineInformationEntity
                                                 {
                                                     OrderReturnRetailInformationId = ori.OrderReturnRetailInformationId,
                                                     OrderReturnRetailId = ori.OrderReturnRetailId,
                                                     QualityCode = ori.QualityCode,
                                                     Comment = ori.Comment
                                                 })
                                                 .ToListAsync(cancellationToken);

        public async Task AddOrderRetailQuantityAsync(bool isRubbishQty, int customerId, string orderNumber, string productCode, CancellationToken cancellationToken = default)
        {
            OrderLine? orderLine = await repository.GetQuery<OrderLine>()
                                            .FirstOrDefaultAsync(ol => ol.CustomerId == customerId &&
                                                                      ol.OrderNumber == orderNumber &&
                                                                      ol.ProductCode == productCode, cancellationToken);

            if (isRubbishQty) orderLine!.RubbishQuantity += 1;
            else orderLine!.ReturnQuantity += 1;

            await repository.UpdateAsync(orderLine, cancellationToken: cancellationToken);
        }

        public async Task<List<GetOrdersResult.OrderLineResult>> GetOrderRetailsAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
                    => await repository.GetQuery<OrderLine>()
                                              .Where(ol => ol.CustomerId == customerId && ol.OrderNumber == orderNumber)
                                              .Select(ol => new GetOrdersResult.OrderLineResult
                                              {
                                                  Code = ol.ProductCode ?? string.Empty,
                                                  Quantity = ol.Quantity ?? 0,
                                                  ReservedQuantity = ol.CurrentQuantity
                                              }).ToListAsync(cancellationToken);

        public async Task<Result> CreateSortingVerificationForProductCodeAsync(string productCode, int type, int origin, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            int groupNumber = await repository.GetQuery<StockVerification>()
                                      .MaxAsync(sv => (int?)sv.GroupNumber, cancellationToken) ?? 0;

            string productCodeInternal = await toolsService.GetProductCodeAsync(customerId, productCode, cancellationToken);

            if (string.IsNullOrEmpty(productCodeInternal))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductDoesNotExistAttachedtoCustomer, cancellationToken);
            }
            await CreateStockVerificationAsync(customerId, productCodeInternal, type, groupNumber, login, origin, cancellationToken);
            return Result.Success();
        }

        public async Task CreateStockVerificationAsync(int customerId, string productCode, int type, int groupNumber, string login, int origin, CancellationToken cancellationToken = default)
        {
            ProductEntity? productEntity = await ToolsGetProductRetailAsync(customerId, productCode, cancellationToken);
            List<LocationMobileResult> locationMobileEntities = await GetLocationsForProductCodeAsync(customerId, productCode, true, false, cancellationToken);

            if (locationMobileEntities.Count == 0)
                await ToolsCreateStockVerificationAsync(BuildStockVerificationEntity(productEntity, customerId, type, groupNumber), false, login, origin, cancellationToken);
            else
            {
                foreach (LocationMobileResult locationMobileEntity in locationMobileEntities)
                {
                    if ((type == 0 && locationMobileEntity.Reserve == 0) || type == 1)
                        await ToolsCreateStockVerificationAsync(BuildStockVerificationEntity(productEntity, customerId, type, groupNumber, locationMobileEntity.LocationId), false, login, origin, cancellationToken);
                    
                }
            }
        }

        private static StockVerificationResult BuildStockVerificationEntity(Application.Features.Stockage.Retour.Results.ProductEntity? productEntity, int customerId, int type, int groupNumber, int? locationId = null)
        {
            StockVerificationResult stockVerificationResult = new StockVerificationResult
            {
                BarCode = productEntity?.BarCode ?? string.Empty,
                BarCodeInternal = productEntity?.BarCodeInternal ?? string.Empty,
                CreatedDate = DateTime.Now,
                CustomerId = customerId,
                ExternalCode = productEntity?.ProductCodeExternal ?? string.Empty,
                GroupNumber = groupNumber,
                ProductCode = productEntity?.ProductCode ?? string.Empty,
                Type = type
            };

            if (locationId.HasValue) stockVerificationResult.LocationId = locationId.Value;

            return stockVerificationResult;
        }

        public async Task<ProductEntity?> ToolsGetProductRetailAsync(int customerId, string productCode, CancellationToken cancellationToken = default)
        {
            ProductEntity? productEntity = null;
            if (string.IsNullOrWhiteSpace(productCode))
            {
                return productEntity;
            }
            List<Product> productInformations = new List<Product> { new Product { CustomerId = customerId, ProductCode = productCode } };
            List<string> productlist = await toolsService.GetProductCodesAsync(productInformations, cancellationToken);
            string? singleproduct = productlist.FirstOrDefault();
            if (singleproduct == null)
            {
                return productEntity;
            }

            var product = await repository
                                .GetQuery<Product>()
                                .Where(x => x.CustomerId == customerId && x.ProductCode == productCode)
                                .Select(x => new
                                {
                                    ProductId = x.ProductId,
                                    BarCode = x.BarCode,
                                    BarCodeInternal = x.BarCodeInternal,
                                    ProductCode = x.ProductCode,
                                    ExternalCode = x.ExternalCode,
                                    ProductBillingTypeId = x.ProductBillingTypeId,
                                    DefaultLocationType = x.DefaultLocationType,
                                    Quantity = x.Quantity,
                                    RubbishQuantity = x.RubbishQuantity,
                                    ReservedQuantity = x.ReservedQuantity,
                                    ReceiptQuantity = x.ReceiptQuantity,
                                    ReceiptReserveQuantity = x.ReceiptReserveQuantity,
                                    ReceiptRubbishQuantity = x.ReceiptRubbishQuantity,
                                    ReceiptTransfertQuantity = x.ReceiptTransfertQuantity,
                                    PickingQuantity = x.PickingQuantity,
                                    ResupplyThreshold = x.ResupplyThreshold,
                                    PickingSector = x.PickingSector,
                                    ProductAssortmentId = x.ProductAssortmentId,
                                    Model = x.Model,
                                    Size = x.Size,
                                    Color = x.Color,
                                    UnitPriceIncludingTva = x.UnitPriceIncludingTva,
                                    WeeeAmount = x.WeeeAmount,
                                    ProductName = x.ProductName,
                                    TvaCode = x.TvaCode,
                                    LotManaged = x.LotManaged,
                                    CalculatedWeight = x.CalculatedWeight,
                                    PackingTypeCode = x.PackingTypeCode,
                                    customerId = x.CustomerId,
                                    
                                })
                                .FirstOrDefaultAsync(cancellationToken);

            if (product == null)
            {
                return null;
            }

            // Mapping to ProductEntity
            productEntity = new Application.Features.Stockage.Retour.Results.ProductEntity
            {
                ProductId = product.ProductId,
                BarCode = product.BarCode ?? string.Empty,
                BarCodeInternal = product.BarCodeInternal ?? string.Empty,
                ProductCode = product.ProductCode ?? string.Empty,
                ProductCodeExternal = product.ExternalCode,
                ProductBillingType = product.ProductBillingTypeId,
                ProductBillingTypeId = product.ProductBillingTypeId,
                ProductLocationType = product.DefaultLocationType ?? string.Empty,
                Quantity = product.Quantity,
                QuantityRebut = product.RubbishQuantity,
                QuantityReserve = product.ReservedQuantity,
                QuantityReceipt = product.ReceiptQuantity,
                QuantityReserveReceipt = product.ReceiptReserveQuantity,
                QuantityRebutReceipt = product.ReceiptRubbishQuantity,
                QuantityTransfertReceipt = product.ReceiptTransfertQuantity,
                MaxPicking = product.PickingQuantity,
                ResupplyThreshold = product.ResupplyThreshold,
                PickingSector = product.PickingSector ?? string.Empty,
                ProductAssortmentId = product.ProductAssortmentId,
                Model = product.Model ?? string.Empty,
                Size = product.Size ?? string.Empty,
                Color = product.Color ?? string.Empty,
                UnitPriceTTC = product.UnitPriceIncludingTva ?? 0,
                WeeeAmount = product.WeeeAmount ?? 0,
                Title = product.ProductName ?? string.Empty,
                CodeTVA = product.TvaCode,
                HaveLot = (product.LotManaged != null && product.LotManaged == 1) ? true : false,
                Weight = product.CalculatedWeight,
                PackageCode = product.PackingTypeCode ?? string.Empty,
                CustomerId = product.customerId ,
                PickingQuantity = product.PickingQuantity
                
            };

            return productEntity;
        }

        public async Task<List<LocationMobileResult>> GetLocationsForProductCodeAsync(int customerId, string productCode, bool exceptRebus, bool customsDeclarationOnly, CancellationToken cancellationToken = default)
        {
            IQueryable<Location> query = repository.GetQuery<Location>()
                .Where(location => location.ProductCode == productCode && location.CustomerId == customerId);
            if (exceptRebus) query = query.Where(location => location.Type != "R");

            return await query
                .Where(location => !customsDeclarationOnly || (location.CustomsDeclarationId > 0 && location.CustomsClearanceId == 0))
                .Select(location => new LocationMobileResult
                {
                    Code = location.Code ?? string.Empty,
                    Full = location.Full,
                    LocationId = location.LocationId,
                    Quantity = location.Quantity,
                    Reserve = location.Reserve,
                    Sector = location.Sector,
                    ReservedQuantity = location.ReservedQuantity,
                    TransfertQuantity = location.TransfertQuantity,
                    Type = location.Type,
                    ProductLotId = location.ProductLotId ?? 0,
                    CustomsDeclarationId = location.CustomsDeclarationId ?? 0,
                    CustomsClearanceId = location.CustomsClearanceId ?? 0,
                    ProductVariantId = location.ProductVariantId ?? 0
                }).ToListAsync(cancellationToken);
        }

        public async Task<int> ToolsCreateStockVerificationAsync(StockVerificationResult stockVerificationResult, bool forceCreate, string login, int origin, CancellationToken cancellationToken = default)
        {
            if (!forceCreate)
            {
                // Build the dynamic SQL based on LocationId
                string sqlQuery = ReturnQueries.SQL_GROUPVERIFICATION_EXIST;

                if (stockVerificationResult.LocationId == 0)
                {
                    // If LocationId is 0, exclude it from the query
                    sqlQuery += " and LocationId is null";
                }
                else
                {
                    // If LocationId is not 0, include it in the query
                    sqlQuery += " and LocationId = @LocationId";
                }

                bool existingVerification = await repository.GetSqlQuery<StockVerification>(sqlQuery,
                    new MySqlParameter("CustomerId", stockVerificationResult.CustomerId),
                    new MySqlParameter("ProductCode", stockVerificationResult.ProductCode),
                    new MySqlParameter("LocationId", stockVerificationResult.LocationId == 0 ? null : stockVerificationResult.LocationId)).AnyAsync(cancellationToken);

                if (existingVerification) return -1;  // Return -1 if verification already exists
            }

            // Creating a new stock verification entry
            StockVerification newStockVerification = new StockVerification
            {
                CreatedDate = stockVerificationResult.CreatedDate,
                CustomerId = stockVerificationResult.CustomerId,
                GroupNumber = stockVerificationResult.GroupNumber,
                ProductCode = stockVerificationResult.ProductCode,
                BarCode = stockVerificationResult.BarCode,
                BarCodeInternal = stockVerificationResult.BarCodeInternal,
                ExternalCode = stockVerificationResult.ExternalCode,
                Type = stockVerificationResult.Type,
                CreatedLogin = login,
                Origin = origin,
                LocationId = stockVerificationResult.LocationId == 0 ? null : stockVerificationResult.LocationId // Handle null for LocationId when 0
            };

            // Add the new stock verification
            await repository.AddAsync(newStockVerification, cancellationToken: cancellationToken);

            return newStockVerification.StockVerificationId; // Return the new verification ID
        }

        public async Task<bool> OrderIsAllReturnedAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            int count = await repository.GetSqlQuery<int>(ReturnQueries.SQL_ORDER_IS_ALL_RETURNED_GET,
                new MySqlParameter("CustomerId", customerId),
                new MySqlParameter("OrderNumber", orderNumber)).FirstAsync(cancellationToken);

            return count == 0;
        }

        public async Task<bool> OrderReturnIsAllReturnedAsync(int orderReturnId, CancellationToken cancellationToken = default)
                  => !await repository.GetQuery<OrderReturnRetail>()
                                        .AsNoTracking()
                                        .Where(orr => orr.OrderReturnId == orderReturnId &&
                                                      orr.ProductQuantityReceipt != orr.ProductQuantity)
                                        .AnyAsync(cancellationToken);

        public async Task<List<OrderReturnResult>> GetOrderReturnsForCustomerAsync(GetOrderReturnsForCustomerQuery query,CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            var (sql, parameters) = OrderReturnSqlBuilder.Build(
                customerId: customerId,
                isQuickSearch: query.IsQuickSearch,
                orderNumber: query.OrderNumber ?? string.Empty,
                productCode: query.ProductCode ?? string.Empty,
                returnCode: query.ReturnCode ?? string.Empty,
                customerName: query.CustomerName ?? string.Empty,
                customerAddress: query.CustomerAddress ?? string.Empty,
                customerZipCode: query.CustomerZipCode ?? string.Empty,
                customerCity: query.CustomerCity ?? string.Empty,
                customerCountry: query.CustomerCountry ?? string.Empty,
                saleCode: query.SaleCode ?? string.Empty, 
                startDate: query.StartDate,
                endDate: query.EndDate
            );

            var rows = await repository
                .GetSqlQuery<OrderReturnForCustomerEFQueryResult>(sql, parameters.ToArray())
                .ToListAsync(cancellationToken);

            var results = rows
                .Select(r => new OrderReturnResult
                {
                    CustomerId = r.CustomerId,
                    MotiveCode = r.MotiveCode ?? string.Empty,
                    State = r.State,      
                    Comment = r.Comment ?? string.Empty,
                    ReturnNumber = r.ReturnNumber ?? string.Empty,
                    OrderNumber = r.OrderNumber ?? string.Empty,
                    MotiveLabel = r.MotiveLabel ?? string.Empty,
                    StateLabel = r.StateLabel,
                    CustomerName = r.CustomerName ?? string.Empty,
                    CreatedDate = r.CreatedDate,
                    SaleCode = r.SaleCode ?? string.Empty 
                })
                .OrderByDescending(x => x.CreatedDate)
                .ToList();

            return results;
        }

        public async Task<StandardListResult[]> GetRetourMotifAsync(bool getMotiveActive, CancellationToken cancellationToken = default)
        {
            var query = repository.GetQuery<OrderReturnMotive>();

            if (getMotiveActive)
            {
                query = query.Where(x => x.Display == 1);
            }

            var result = await query
                .OrderBy(x => x.Label)
                .Select(x => new StandardListResult
                {
                    Id = x.Code.ToString(),
                    Label = x.Label
                })
                .ToArrayAsync(cancellationToken);

            return result;
        }

        public async Task DeleteRetourAsync(int orderReturnId, CancellationToken cancellationToken = default)
        {
            var events = await repository.GetQuery<OrderReturnEvent>()
                .Where(e => e.OrderReturnId == orderReturnId)
                .ToListAsync(cancellationToken);

            if (events.Count>0)
            {
                await repository.RemoveRangeAsync(events, cancellationToken : cancellationToken);
            }

            var retails = await repository.GetQuery<OrderReturnRetail>()
                .Where(r => r.OrderReturnId == orderReturnId)
                .ToListAsync(cancellationToken);

            if (retails.Count > 0)
            {
                await repository.RemoveRangeAsync(retails,cancellationToken :cancellationToken);
            }

            var orderReturn = await repository.GetQuery<OrderReturn>()
                .FirstOrDefaultAsync(o => o.OrderReturnId == orderReturnId, cancellationToken);

            if (orderReturn != null)
            {
                await repository.RemoveAsync(orderReturn , cancellationToken: cancellationToken);
            }

        }

        public async Task UpdateCustomerReturnAsync(OrderReturnResult orderReturnResult,string login, CancellationToken cancellationToken )
        {
            int customerId = userContext.CustomerId;
            Result? orderReturnCurrent = await GetOrderReturnAsync(orderReturnResult.ReturnNumber, customerId, cancellationToken);
            if (orderReturnCurrent.IsFailure)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ReturnNumberNotFound, cancellationToken);
            }
            OrderReturnResult? orderReturnResultToUpdate = (OrderReturnResult?)orderReturnCurrent!.Data;
            if (orderReturnResultToUpdate!.State != 10)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidReturnStatusForUpdate, cancellationToken);
            }
            await UpdateOrderReturnDBAsync( orderReturnResult, cancellationToken);

            await DeleteOrderReturnRetailsAsync(orderReturnResultToUpdate.OrderReturnId, cancellationToken);

            if (orderReturnResult.Lines != null && orderReturnResult.Lines.Count > 0)
            {
                foreach (var lineEntity in orderReturnResult.Lines)
                {
                    await CreateOrderReturnRetailAsync(customerId, orderReturnResultToUpdate.OrderReturnId, lineEntity);
                }
            }
            if (orderReturnResult.PackReturns != null && orderReturnResult.PackReturns.Length > 0)
            {
                foreach (var packReturnEntity in orderReturnResult.PackReturns)
                {
                    await CreatePackReturnAsync(orderReturnResult.OrderNumber, packReturnEntity, cancellationToken);
                }
            }

            await CreateOrderReturnEventAsync( customerId,orderReturnResultToUpdate.OrderReturnId, "20",login, "10",string.Empty,cancellationToken);
        }

        public async Task UpdateOrderReturnDBAsync(OrderReturnResult orderReturnEntity, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            var orderReturn = await repository.GetQuery<OrderReturn>()
                .FirstOrDefaultAsync(o =>
                    o.CustomerId == customerId &&
                    o.ReturnNumber == orderReturnEntity.ReturnNumber,
                    cancellationToken);

            if (orderReturn == null)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                {
                    { "[customerId]", customerId.ToString() },
                    { "[returnNumber]", orderReturnEntity.ReturnNumber }
                };

                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderReturnNotFound, errorParams, cancellationToken);
            }
            orderReturn.OrderNumber = orderReturnEntity.OrderNumber;
            orderReturn.OrderReturnMotiveCode = orderReturnEntity.MotiveCode;
            orderReturn.Comment = orderReturnEntity.Comment;
            orderReturn.Email = orderReturnEntity.CustomerEmail;

            await repository.UpdateAsync(orderReturn ,cancellationToken :cancellationToken);
        }
        public async Task DeleteOrderReturnRetailsAsync(int orderReturnId, CancellationToken cancellationToken)
        {
            var retails = await repository.GetQuery<OrderReturnRetail>()
                .Where(r => r.OrderReturnId == orderReturnId)
                .ToListAsync(cancellationToken);   

            if (retails?.Count > 0 )
            {
                await repository.RemoveRangeAsync(retails,cancellationToken :cancellationToken);
            }
        }
        public async Task<int> CreatePackReturnAsync(string orderNumber, PackReturnEntity packReturnEntity, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            var packReturn = new PackReturn
            {
                CustomerId = customerId,
                OrderNumber = orderNumber,
                TrackingNumber = packReturnEntity.TrackingNumber,
                CarrierCode = packReturnEntity.CarrierCode,
                CreatedDate = DateTime.UtcNow
            };

            await repository.AddAsync(packReturn, cancellationToken : cancellationToken);

            return packReturn.PackReturnId; 
        }
        public async Task ReopenCustomerReturnAsync(string returnNumber,string login,CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            var orderReturnCurrent = await repository.GetQuery<OrderReturn>()
                .FirstOrDefaultAsync(x =>
                    x.CustomerId == customerId &&
                    x.ReturnNumber == returnNumber,
                    cancellationToken);

            if (orderReturnCurrent == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ReturnNumberNotFound, cancellationToken);
            }
            orderReturnCurrent.State = 10;
            await repository.UpdateAsync(orderReturnCurrent, saveChanges: true, cancellationToken: cancellationToken);
            await CreateOrderReturnEventAsync(
                customerId,
                orderReturnCurrent.OrderReturnId,
                code: "20",
                login: login,
                state: "10",
                comment: "Réouverture manuelle",
                cancellationToken: cancellationToken);
        }
        public async Task<byte[]> DownloadInvoiceReturnAsync( string returnNumber, string orderNumber, CancellationToken cancellationToken )
        {
            int customerId = userContext.CustomerId;
            Guid customerGuid = userContext.CustomerGuid;
            string[] parameters =
            {
                returnNumber,
                customerId.ToString()
            };
            var result = await quickAccessService.WsDocumentGenerateCustomerAsync(customerGuid,
                customerId,
                "RETURN_INVOICE",
                "GlobalCustomer",
                orderNumber,
                parameters,
                "PDF",
                cancellationToken);
            if (result.IsSuccess && result.Data is not null)
            {
                Result res = await quickAccessService.WsDocumentGetByIdAsync((Guid)(result.Data), customerId, cancellationToken);
                if (res.IsSuccess && res.Data is byte[] documentContent)
                {
                    return documentContent;
                }
            }
            throw await customExceptionService.ThrowCustomExceptionAsync(result.Error, cancellationToken);
            return Array.Empty<byte>();
        }

        private async Task ProductBarCodeAsync(string printerUrl, string printerName, string barCode, int copies, CancellationToken cancellationToken)
        {
            string content = PrinterResourceEpl.Reception;
            Dictionary<string, string> values = new Dictionary<string, string>();
            values.Add("$CAB", barCode.ToString().Replace('"', ' '));
            await printerService.PrintDocumentAsync(printerUrl, printerName, content, values, copies, cancellationToken);
        }


    }
}