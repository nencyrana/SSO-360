using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.Order.CancelPacks;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.CancelOrderOnBlockingInstruction;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.CancelPartialOrder;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.DeleteOrderInstructionDocument;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.DeletePackInstructionDocument;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.DeletePalletInstructionDocument;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GetDocumentsByType;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrderLinesPartial;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrdersForInstructionDocumentaire;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrdersForPartialExpedition;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrdersStatesForInstructionsDocuments;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.GroupingOrders;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.SetAuthorizationNumberPallet;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderAuthorizationNumber;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderToSendAsPartial;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderUploadPackDocumentType;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderUploadPalletDocumentType;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.UngroupOrder;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.UnlockBlockingOrderDocumentInstruction;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.UpdatePickupRequest;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.UploadDocumentOrder;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.UploadDocumentOrderPack;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.UploadPackFile;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.ValidatePalletization;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Models.CrossDocument;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Infrastructure.SqlQueries;
using Mapsy;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Text;
using static Crosslog.Crossdesk360.Domain.RequestModels.OrderManagementRequest;
using static Crosslog.Crossdesk360.Domain.Results.OrderManagementResult;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class OrderManagementService(IUserContext userContext,
        IGlobalCustomerRepository repository,
        IQuickAccessService quickAccessService,
        IMailService mailService,
        IToolsService toolsService,
        IGlobalCustomerService globalCustomerService,
        ICustomExceptionService customExceptionService,
        IConfiguration configuration,
        ICrossDocumentRepository crossDocumentRepository,
        IOrderService orderService,
        IPackService packService) : IOrderManagementService
    {
        public async Task<List<GetOrdersForPartialExpeditionResult>> GetOrdersForPartialExpeditionAsync(GetOrdersForPartialExpeditionQuery query, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            SqlBuilder sqlBuilder = SqlBuilder.FromRaw("order")
                .JoinRaw("INNER JOIN deliveryaddress ON `order`.IndexDelivery = deliveryaddress.DeliveryAddressId")
                .JoinRaw("INNER JOIN carrier ON `order`.CarrierCode = carrier.CarrierCode")
                .JoinRaw("INNER JOIN orderstate ON `order`.StateCode = orderstate.Code")
                .JoinRaw("INNER JOIN orderline ON `order`.OrderNumber = orderline.OrderNumber AND `order`.CustomerId = orderline.CustomerId")
                .WhereRaw("`order`.CustomerId = @CustomerId")
                .WhereRaw("`order`.LockCode = '1'")
                .WhereRaw("`order`.StateCode = '101'")
                .GroupBy(@"
                    `order`.OrderNumber,
                    deliveryaddress.CorporateName,
                    deliveryaddress.LastName,
                    deliveryaddress.ZipCode,
                    concat(carrier.CarrierCode, ' - ', carrier.Name),
                    concat(`order`.StateCode, ' - ', orderstate.Label),
                    `order`.OrderDate,
                    `order`.TotalOrder,
                    `order`.Currency,
                    `order`.BrandCode
                ")
                .HavingRaw("PartialExpedition = '1'")
                .OrderBy("`order`.OrderId DESC")
                .SelectRaw(@"
                    `order`.OrderNumber,
                    deliveryaddress.CorporateName,
                    deliveryaddress.LastName,
                    deliveryaddress.ZipCode AS PostalCode,
                    concat(carrier.CarrierCode, ' - ', carrier.Name) AS CarrierName,
                    concat(`order`.StateCode, ' - ', orderstate.Label) AS StateCode,
                    `order`.OrderDate,
                    `order`.TotalOrder AS Total,
                    `order`.Currency,
                    `order`.BrandCode,
                    max(CASE 
                        WHEN orderline.InitialQuantity > orderline.Quantity 
                             OR (orderline.InitialQuantity = 0 AND orderline.Quantity = 0) 
                        THEN '1' 
                        ELSE '0' 
                    END) AS PartialExpedition
                ");

            sqlBuilder.AddParameter("@CustomerId", customerId);

            if (!string.IsNullOrEmpty(query.OrderNumber))
            {
                sqlBuilder.AddParameter("OrderNumber", $"%{query.OrderNumber}%");
                sqlBuilder.WhereRaw("`order`.OrderNumber LIKE @OrderNumber");
            }

            List<GetOrdersForPartialExpeditionResult> ordersForPartialExpedition = await repository.GetSqlQuery<GetOrdersForPartialExpeditionResult>(sqlBuilder.ToSql(),
                                    sqlBuilder.GetMySqlParams())
                                 .ToListAsync(cancellationToken);
            return ordersForPartialExpedition;
        }

        public async Task<List<GetOrderLinesPartialResult>> GetOrderLinesPartialAsync(GetOrderLinesPartialQuery query, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            List<GetOrderLinesPartialResult> orderLinesPartialResult = await repository.GetQuery<OrderLine>()
                .Where(x => x.CustomerId == customerId && x.OrderNumber == query.OrderNumber)
                .Select(x => new GetOrderLinesPartialResult
                {
                    Code = x.ProductCode,
                    Quantity = x.Quantity,
                    InitialQuantity = x.InitialQuantity,
                    Label = x.ProductName
                })
                .ToListAsync(cancellationToken);

            return orderLinesPartialResult;
        }

        public async Task SetOrderToSendAsPartialAsync(SetOrderToSendAsPartialCommand command, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string orderNumber = command.OrderNumber;

            Order? order = await repository
                           .GetQuery<Order>()
                           .FirstOrDefaultAsync(x => x.CustomerId == customerId && x.OrderNumber == orderNumber, cancellationToken: cancellationToken);

            if (order != null)
            {
                int burstId = await GetBurstIdAsync(customerId, orderNumber, cancellationToken);
                await SetOrderLockAsync(order, "0", cancellationToken);
                string comment = "demande d’expédition partielle";
                await quickAccessService.CreateOrderEventAsync(new CreateOrderEventCommand { OrderNumber = orderNumber, EventCode = "20", Comment = comment, OrderState = order.StateCode, LockCode = "0" }, true, cancellationToken);
                await SendMailNotificationToCustomerSendAsPartialAsync(customerId, orderNumber, burstId, cancellationToken);
            }
        }

        public async Task CancelPartialOrderAsync(CancelPartialOrderCommand command, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string orderNumber = command.OrderNumber;
            string login = userContext.UserName;
            List<string> burstAutorizedStatesToBeCanceled = new List<string> { "10", "30", "40" };
            int burstId = await GetBurstIdAsync(customerId, orderNumber, cancellationToken);
            int burstGlobalId = await GetBurstGlobalIdByOrderNumberAsync(customerId, orderNumber, cancellationToken);
            if (burstId > -1)
            {
                await CancelPartialOrderOnBurstAsync(orderNumber, login, burstAutorizedStatesToBeCanceled, burstId, cancellationToken);
            }
            else if (burstGlobalId > -1)
            {
                await CancelPartialOrderBurstGlobalAsync(orderNumber, login, burstGlobalId, cancellationToken);
            }
        }

        public async Task<List<GetOrdersStatesForInstructionDocumentaireResult>> GetOrdersStatesForInstructionDocumentaireAsync(CancellationToken cancellationToken = default)
        {
            List<string> codes = new List<string> { "102", "101", "116", "10" };

            return await repository.GetQuery<OrderState>()
                 .Where(o => codes.Contains(o.Code))
                 .Select(o => new GetOrdersStatesForInstructionDocumentaireResult
                 {
                     OrderStateId = o.OrderStateId,
                     Code = o.Code,
                     Label = o.Label
                 })
                 .ToListAsync(cancellationToken);
        }

        public async Task<List<GetOrdersForInstructionDocumentaireResult>> GetOrdersForInstructionDocumentaireAsync(GetOrdersForInstructionDocumentaireQuery query, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string filter = BuildFilter(query);

            CompositeFormat sqlQuery = CompositeFormat.Parse(OrderManagementQueries.SQL_ORDERS_INSTRUCTION_DOCUMENTAIRE_GET);

            string sql = string.Format(
                CultureInfo.InvariantCulture,
                sqlQuery,
                filter
            );

            return await repository
                .GetSqlQuery<GetOrdersForInstructionDocumentaireResult>(sql, new MySqlParameter("@CustomerId", customerId))
                .OrderByDescending(x => x.OrderGroupingId)
                .ToListAsync(cancellationToken);
        }

        public async Task UnlockBlockingOrderDocumentInstructionAsync(UnlockBlockingOrderDocumentInstructionCommand command, CancellationToken cancellationToken = default)
        {
            int orderId = command.OrderId;
            int customerId = userContext.CustomerId;
            Order order = await GetOrderByIdAsync(orderId, cancellationToken);



            string username = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            InstructionDocumentCheckResult instructionDocumentCheckResult = await IsAllInstructionDocumentsAreAttachedAsync(customerId, order!.OrderNumber, cancellationToken);
            bool isCarrierManagedByCustomer = await IsCarrierManagedByCustomerAsync(customerId, order.CarrierCode, cancellationToken);

            if (isCarrierManagedByCustomer)
            {
                if (order.StateCode != "102")
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderNotInColisedStatus, cancellationToken);
                }

                if (order.IsPickupRequest == 0 && !instructionDocumentCheckResult.IsAllInstructionDocumentsAttached)
                {
                    if (!string.IsNullOrEmpty(instructionDocumentCheckResult.PackNumbers))
                    {
                        Dictionary<string, string> errorParams = new Dictionary<string, string>
                        {
                            { "[packNumbers]", instructionDocumentCheckResult.PackNumbers }
                        };
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TransportAssignmentMissing, errorParams, cancellationToken);
                    }

                    if (!instructionDocumentCheckResult.IsGlobalPackFileUploaded)
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.GlobalPackageDocumentMissing, cancellationToken);
                    }
                }
            }

            await UnlockOrderBlockingInstructionDocumentByClientAsync(order, username, cancellationToken);
        }

        public async Task UploadDocumentOrderAsync(UploadDocumentOrderCommand command, CancellationToken cancellationToken = default)
        {
            IFormFile file = command.File;
            if (file == null || file.Length == 0)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NoFileUploaded, cancellationToken);

            if (!IsPdf(file))
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidPdfFile, cancellationToken);

            using MemoryStream memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream, cancellationToken);

            int customerId = userContext.CustomerId;
            switch (command.DocumentType)
            {
                case DocumentInstructionManagementType.Order:
                    await UploadInstructionDocumentAsync(new UploadInstructionDocumentRequest
                    {
                        OrderId = command.OrderId,
                        Bytes = memoryStream.ToArray(),
                        FileName = file.FileName,
                        CustomerId = customerId,
                        DocumentType = AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_ORDER
                    }, cancellationToken);
                    break;

                case DocumentInstructionManagementType.Group:
                case DocumentInstructionManagementType.PalletizedGroup:
                    await UploadInstructionDocumentAsync(new UploadInstructionDocumentRequest
                    {
                        OrderGroupingId = command.OrderGroupingId,
                        Bytes = memoryStream.ToArray(),
                        FileName = file.FileName,
                        CustomerId = customerId,
                        DocumentType = AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_ORDER_GOUPING
                    }, cancellationToken);
                    break;
            }
        }

        public async Task<GetDocumentsByTypeResult> GetDocumentsByTypeAsync(GetDocumentsByTypeQuery query, CancellationToken cancellationToken = default)
        {
            return query.DocumentType switch
            {
                DocumentInstructionManagementType.Order => await GetDocumentsForOrderAsync(query, cancellationToken),
                DocumentInstructionManagementType.Group => await GetDocumentsForGroupAsync(query, cancellationToken),
                DocumentInstructionManagementType.PalletizedGroup => await GetDocumentsForPalletizedGroupAsync(query, cancellationToken),
                _ => new GetDocumentsByTypeResult()
            };
        }

        public async Task<List<DocumentsManagementGridResult?>> GetOrderInstructionDocumentsForGroupAsync(int orderGroupingId, CancellationToken cancellationToken)
        {
            List<Order> orders = await GetOrdersByOrderGroupingIdAsync(orderGroupingId, cancellationToken);
            List<DocumentsManagementGridResult> documents = await GetOrderInstructionDocumentsForGroupTypeAsync(orders!.FirstOrDefault()!.CustomerId, orders, cancellationToken);

            List<Document> crossDocuments = new List<Document>();
            if (documents.Count != 0)
            {
                crossDocuments = await GetCrossDocumentsNamesAsync(documents.ToList(), cancellationToken);
            }
            foreach (DocumentsManagementGridResult orderDocument in documents)
            {
                Document? crossDocument = crossDocuments.FirstOrDefault(x => x.DocumentId.ToString() == orderDocument.DocumentId);
                if (crossDocument != null)
                {
                    orderDocument.FileName = crossDocument.Name;
                }
                else
                {
                    orderDocument.FileName = orderDocument.DocumentType ?? string.Empty;
                }
            }
            return documents.GroupBy(x => new { x.DocumentId, x.FileName }).Select(x => x.FirstOrDefault()).ToList();
        }

        public async Task SetOrderAuthorizationNumberAsync(SetOrderAuthorizationNumberCommand command, CancellationToken cancellationToken = default)
        {
            if (command.DocumentManagementType == DocumentInstructionManagementType.Order)
            {
                Order order = await GetOrderByIdAsync(command.OrderId, cancellationToken);
                order.AuthorizationNumber = command.AuthorizationNumber;
                await repository.UpdateAsync(order, true, cancellationToken);
            }
        }

        public async Task DeleteOrderInstructionDocumentAsync(DeleteOrderInstructionDocumentCommand command, CancellationToken cancellationToken = default)
        {
            Order order = await GetOrderByIdAsync(command.OrderId, cancellationToken);
            OrderDocument? orderDocument = await repository.GetQuery<OrderDocument>()
                .Where(od => od.CustomerId == order.CustomerId
                             && od.OrderNumber == order.OrderNumber
                             && od.OrderDocumentId == command.OrderDocumentId)
                .FirstOrDefaultAsync(cancellationToken);

            if (orderDocument != null)
                await repository.DeleteAsync<OrderDocument>(orderDocument.OrderDocumentId, true, cancellationToken);
        }

        public async Task GroupingOrdersAsync(GroupingOrdersCommand command, CancellationToken cancellationToken = default)
        {
            List<int> ordersToGroup = GetOrderIdsToGroup(command.SelectedItems, command.Orders);
            if (ordersToGroup.Count != 0)
            {
                if (command.ShouldPalletize)
                {
                    await IsAllCarriersManagedByCustomerAsync(ordersToGroup, true, cancellationToken);
                }
                else
                {
                    await IsAllOrdersWithSameCarrierAsync(ordersToGroup, true, cancellationToken);
                }
                await GroupOrdersAsync(ordersToGroup, command.ShouldPalletize, cancellationToken);

            }
        }

        public async Task UngroupOrderAsync(UngroupOrderCommand command, CancellationToken cancellationToken = default)
        {
            await repository.ExecuteInTransactionAsync(async () =>
            {
                Order order = await GetOrderByIdAsync(command.OrderId, cancellationToken);
                if (order.OrderGroupingId == null) return;
                int orderGrouping = (int)order.OrderGroupingId;
                order.OrderGroupingId = null;
                await repository.UpdateAsync(order, true, cancellationToken);
                await DeleteNotUsedGroupingOrdersAsync(new List<int>(orderGrouping), cancellationToken);
            }, cancellationToken);
        }

        public async Task ValidatePalletizationAsync(ValidatePalletizationCommand command, CancellationToken cancellationToken = default)
        {
            string loginUser = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            List<Order> orders = await repository.GetQuery<Order>()
                .Where(o => o.OrderGroupingId == command.OrderGroupingId)
                .ToListAsync(cancellationToken);

            foreach (Order order in orders)
            {
                order.InstructionDocumentsBlocking = 2;
                order.UnlockInstructionDocDate = DateTime.Now;
                order.UnlockInstructionDocLogin = loginUser;
            }

            await repository.UpdateRangeAsync(orders, saveChanges: true, cancellationToken);
        }

        public async Task<string> CancelOrderOnBlockingInstructionAsync(CancelOrderOnBlockingInstructionCommand command, CancellationToken cancellationToken = default)
        {
            int groupNumber = 0;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            await repository.ExecuteInTransactionAsync(async () =>
            {
                Order order = await GetOrderByIdAsync(command.OrderId, cancellationToken);
                if (order.StateCode == "102")
                {
                    await orderService.CancelPacksAsync(new CancelPacksCommand { OrderNumber = order.OrderNumber }, cancellationToken);
                }
                Burst? burst = await GetBurstByOrderNumberAsync(order.CustomerId, order.OrderNumber, cancellationToken);
                if (burst != null)
                {
                    await CancelLocationReservedQuantitiesOnBurstOrderAsync(burst.CustomerId, order.OrderNumber, cancellationToken);
                    List<BurstRetail> burstretails = await GetPickedQuantityForBurstAsync(burst.BurstId, order.OrderNumber, cancellationToken);
                    groupNumber = await CreateOrderingGroupsToRestockBurstsAsync(burst.CustomerId, burstretails, order.OrderNumber, login, cancellationToken);
                    await DeleteBurstRetailAsync(burst.BurstId, order.OrderNumber, cancellationToken);
                }
                await ResetOrderToCanceledState(order, groupNumber, cancellationToken);
                await SendMailNotificationToCustomerPiloteAnnulationBurstForInstructionAsync(order.CustomerId, order.OrderNumber, groupNumber, cancellationToken);
                await UnlockOrderBlockingInstructionDocumentByClientAsync(order, login, cancellationToken);
            }, cancellationToken);
            string msgGroupNumber = string.Empty;
            if (groupNumber > 0)
            {
                msgGroupNumber = $"Ensemble n°{groupNumber} à réintégrer en stock ";
            }
            return msgGroupNumber;
        }

        public async Task SetOrderUploadPackDocumentTypeAsync(SetOrderUploadPackDocumentTypeCommand command, CancellationToken cancellationToken = default)
        {
            if (command.DocumentManagementType == DocumentInstructionManagementType.Order)
            {
                Order order = await GetOrderByIdAsync(command.OrderId, cancellationToken);
                order.UploadPackDocumentType = (short)command.UploadPackDocumentType;
                await repository.UpdateAsync(order, true, cancellationToken);
            }
        }

        public async Task UploadPackFileAsync(UploadPackFileCommand command, CancellationToken cancellationToken = default)
        {
            IFormFile file = command.File;
            if (file == null || file.Length == 0)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NoFileUploaded, cancellationToken);

            if (!IsPdf(file))
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidPdfFile, cancellationToken);

            using MemoryStream memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream, cancellationToken);

            int customerId = userContext.CustomerId;
            switch (command.DocumentType)
            {
                case DocumentInstructionManagementType.Order:
                    await UploadInstructionDocumentAsync(new UploadInstructionDocumentRequest
                    {
                        OrderId = command.OrderId,
                        Bytes = memoryStream.ToArray(),
                        FileName = file.FileName,
                        CustomerId = customerId,
                        DocumentType = AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_PACK_GOUPING
                    }, cancellationToken);
                    break;

                case DocumentInstructionManagementType.Group:
                    await UploadInstructionDocumentAsync(new UploadInstructionDocumentRequest
                    {
                        OrderGroupingId = command.OrderGroupingId,
                        Bytes = memoryStream.ToArray(),
                        FileName = file.FileName,
                        CustomerId = customerId,
                        DocumentType = AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_PACK_FOR_ORDER_GROUPING,
                        UpdateOrders = true
                    }, cancellationToken);
                    break;

                case DocumentInstructionManagementType.PalletizedGroup:
                    await UploadInstructionDocumentAsync(new UploadInstructionDocumentRequest
                    {
                        OrderGroupingId = command.OrderGroupingId,
                        Bytes = memoryStream.ToArray(),
                        FileName = file.FileName,
                        CustomerId = customerId,
                        DocumentType = AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_PALLET_FOR_ORDER_GROUPING,
                        UpdateOrders = true
                    }, cancellationToken);
                    break;
            }
        }

        public async Task UpdatePickupRequestAsync(UpdatePickupRequestCommand command, CancellationToken cancellationToken = default)
        {
            switch (command.DocumentManagementType)
            {
                case DocumentInstructionManagementType.Order:
                    await SetOrderIsPickupRequestAsync(command.OrderId, (short)command.PickingRequest, cancellationToken);
                    break;
                case DocumentInstructionManagementType.Group:
                case DocumentInstructionManagementType.PalletizedGroup:
                    await SetOrderGroupingIsPickupRequestAsync(command.OrderGroupingId, (short)command.PickingRequest, cancellationToken);
                    break;
            }
        }

        public async Task SetAuthorizationNumberPalletAsync(SetAuthorizationNumberPalletCommand command, CancellationToken cancellationToken = default)
        {
            if (command.DocumentManagementType == DocumentInstructionManagementType.PalletizedGroup)
            {
                OrderGrouping orderGrouping = await GetOrderGroupingById(command.OrderGroupingId, cancellationToken);
                orderGrouping.AuthorizationNumberPallet = command.AuthorizationNumberPallet;
                await repository.UpdateAsync(orderGrouping, true, cancellationToken);
            }
        }

        public async Task SetOrderUploadPalletDocumentTypeAsync(SetOrderUploadPalletDocumentTypeCommand command, CancellationToken cancellationToken = default)
        {
            if (command.DocumentManagementType == DocumentInstructionManagementType.PalletizedGroup)
            {
                OrderGrouping orderGrouping = await GetOrderGroupingById(command.OrderGroupingId, cancellationToken);
                orderGrouping.UploadPalletDocumentType = (short)command.UploadPalletDocumentType;
                await repository.UpdateAsync(orderGrouping, true, cancellationToken);
            }
        }

        public async Task DeleteOrderInstructionDocumentForGroupAsync(DeleteOrderInstructionDocumentForGroupCommand command, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            List<Order> orders = await GetOrdersByOrderGroupingIdAsync(command.OrderGroupingId, cancellationToken);
            List<string> orderNumbers = orders.Select(o => o.OrderNumber).ToList();

            List<OrderDocument> documentsToDelete = await repository
                .GetQuery<OrderDocument>()
                .Where(d =>
                    d.CustomerId == customerId &&
                    orderNumbers.Contains(d.OrderNumber) &&
                    d.DocumentId == command.DocumentId)
                .ToListAsync(cancellationToken);

            if (documentsToDelete.Count != 0)
            {
                await repository.RemoveRangeAsync(documentsToDelete, cancellationToken: cancellationToken);
            }
        }

        public async Task DeletePalletInstructionDocumentAsync(DeletePalletInstructionDocumentCommand command, CancellationToken cancellationToken)
        {
            List<OrderDocument> documentsToDelete = await (
                from od in repository.GetQuery<OrderDocument>()
                join o in repository.GetQuery<Order>()
                    on new { od.CustomerId, od.OrderNumber }
                    equals new { o.CustomerId, o.OrderNumber }
                where o.OrderGroupingId == command.OrderGroupingId
                      && od.DocumentId == command.DocumentId
                select od
            ).ToListAsync(cancellationToken);

            if (documentsToDelete.Count != 0)
            {
                await repository.RemoveRangeAsync(documentsToDelete, cancellationToken: cancellationToken);
            }
        }

        public async Task UploadDocumentOrderPackAsync(UploadDocumentOrderPackCommand command, CancellationToken cancellationToken)
        {
            IFormFile file = command.File;
            if (file == null || file.Length == 0)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NoFileUploaded, cancellationToken);

            if (!IsPdf(file!))
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidPdfFile, cancellationToken);

            using MemoryStream memoryStream = new MemoryStream();
            await file!.CopyToAsync(memoryStream, cancellationToken);

            int customerId = userContext.CustomerId;
            switch (command.DocumentType)
            {
                case DocumentInstructionManagementType.Order:
                    await UploadInstructionDocumentAsync(new UploadInstructionDocumentRequest
                    {
                        OrderId = command.OrderId,
                        PackId = command.PackId,
                        Bytes = memoryStream.ToArray(),
                        FileName = file.FileName,
                        CustomerId = customerId,
                        DocumentType = AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_PACK
                    }, cancellationToken);
                    break;
                case DocumentInstructionManagementType.PalletizedGroup:
                    await UploadInstructionDocumentAsync(new UploadInstructionDocumentRequest
                    {
                        MasterPackId = command.MasterPackId,
                        Bytes = memoryStream.ToArray(),
                        FileName = file.FileName,
                        CustomerId = customerId,
                        DocumentType = AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_PALLET_GOUPING
                    }, cancellationToken);
                    break;

            }
        }

        public async Task<bool> IsCarrierServiceManagedByCustomerAsync(int orderId, CancellationToken cancellationToken = default)
        {
            Order order = await GetOrderByIdAsync(orderId, cancellationToken);
            bool isManaged = await IsCarrierManagedByCustomerAsync(order.CustomerId, order.CarrierCode, cancellationToken);

            return isManaged;
        }

        #region Private Methods
        private async Task SendMailNotificationToCustomerSendAsPartialAsync(int customerId, string orderNumber, int burstId, CancellationToken cancellationToken)
        {
            string? customerMail = await repository.GetQuery<Customer>()
                .Where(x => x.CustomerId == customerId)
                .Select(x => x.CustomerMail)
                .FirstOrDefaultAsync(cancellationToken);
            string objectMail = $"Expédition partielle – Commande n {orderNumber}";

            string mailText = $"L’expédition partielle de la commande n°{orderNumber}, rafale n°{burstId} a été validée par le client.";
            if (!string.IsNullOrEmpty(customerMail))
            {
                await mailService.SendEmailAsync(new MailRequest
                {
                    FromEmail = "crossmobile@crosslog.com",
                    ToEmails = new List<string> { customerMail },
                    Subject = objectMail,
                    Body = mailText
                });
            }
        }

        public async Task<int> GetBurstIdAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
        {
            int? burstId = await repository.GetQuery<BurstRetail>()
                .Where(x => x.CustomerId == customerId && x.OrderNumber == orderNumber)
                .OrderByDescending(x => x.BurstRetailId)
                .Select(x => (int?)x.BurstId)
                .FirstOrDefaultAsync(cancellationToken);

            return burstId ?? -1;
        }

        private async Task SetOrderLockAsync(Order order, string lockCode, CancellationToken cancellationToken)
        {
            order.LockCode = lockCode;
            await repository.UpdateAsync(order, cancellationToken: cancellationToken);
        }

        private async Task CancelPartialOrderOnBurstAsync(string orderNumber, string login, List<string> burstAutorizedStatesToBeCanceled, int burstId, CancellationToken cancellationToken = default)
        {
            Burst? burst = await GetBurstAsync(burstId, cancellationToken);
            if (burst != null && burstAutorizedStatesToBeCanceled.Contains(burst.State))
            {
                await CancelLocationReservedQuantitiesOnBurstOrderAsync(burst.CustomerId, orderNumber, cancellationToken);
                List<BurstRetail> burstretails = await GetPickedQuantityForBurstAsync(burstId, orderNumber, cancellationToken);
                int groupNumber = await CreateOrderingGroupsToRestockBurstsAsync(burst.CustomerId, burstretails, orderNumber, login, cancellationToken);
                await DeleteBurstRetailAsync(burstId, orderNumber, cancellationToken);
                await ResetOrderToCancelededStateAsync(orderNumber, burst.CustomerId, groupNumber, cancellationToken);
                string? boxNumber = await GetBoxOrderNumberAsync(burst.BurstId, burst.CustomerId, orderNumber, cancellationToken);
                await SendMailNotificationToCustomerPiloteAnnulationOrderAsync(burst.CustomerId, orderNumber, groupNumber, burstId, boxNumber, cancellationToken);
            }
        }

        private async Task<Burst?> GetBurstAsync(int burstId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Burst>().FirstOrDefaultAsync(x => x.BurstId == burstId, cancellationToken);
        }

        private async Task CancelLocationReservedQuantitiesOnBurstOrderAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            var pendingQuantities = await (
                from order in repository.GetQuery<Order>()
                join burst in repository.GetQuery<BurstRetail>() on new { order.CustomerId, order.OrderNumber } equals new { burst.CustomerId, burst.OrderNumber }
                where order.CustomerId == customerId
                   && order.OrderNumber == orderNumber
                   && order.StateCode == "101"
                group new { burst, order } by new { burst.LocationId, burst.ProductCode, order.CustomerId } into g
                select new
                {
                    g.Key.LocationId,
                    g.Key.ProductCode,
                    g.Key.CustomerId,
                    QteNotPickedYet = Math.Max(0, g.Sum(x => x.burst.Quantity - x.burst.PickedQuantity))
                }).ToListAsync(cancellationToken);

            if (pendingQuantities.Count == 0)
                return;

            var locationKeys = pendingQuantities.Select(p => new
            {
                p.LocationId,
                p.ProductCode,
                p.CustomerId
            }).ToList();

            List<Location> locations = await repository.GetQuery<Location>()
                .Where(loc => locationKeys.Any(key =>
                    key.LocationId == loc.LocationId &&
                    key.ProductCode == loc.ProductCode &&
                    key.CustomerId == loc.CustomerId))
                .ToListAsync(cancellationToken);

            foreach (Location location in locations)
            {
                var pending = pendingQuantities.FirstOrDefault(p =>
                    p.LocationId == location.LocationId &&
                    p.ProductCode == location.ProductCode &&
                    p.CustomerId == location.CustomerId);

                if (pending != null)
                {
                    location.ReservedQuantity = Math.Max(0, location.ReservedQuantity - pending.QteNotPickedYet);
                }
            }

            await repository.UpdateRangeAsync(locations, cancellationToken: cancellationToken);
        }

        private async Task<List<BurstRetail>> GetPickedQuantityForBurstAsync(int burstId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstRetail>()
                .Where(x => x.BurstId == burstId && x.OrderNumber == orderNumber)
                .ToListAsync(cancellationToken);
        }

        private async Task<int> CreateOrderingGroupsToRestockBurstsAsync(int customerId, List<BurstRetail> burstretails, string orderNumber, string login, CancellationToken cancellationToken)
        {
            int groupNumber = 0;

            var burstRetailsGrouped = burstretails.GroupBy(x =>
                                                  new
                                                  {
                                                      x.CustomerId,
                                                      x.ProductCode,
                                                      x.BarCode,
                                                      x.BarCodeInternal,
                                                      x.ExternalCode
                                                  })
                                                 .Select(x =>
                                                 new
                                                 {
                                                     x.Key.CustomerId,
                                                     x.Key.ProductCode,
                                                     x.Key.BarCode,
                                                     x.Key.BarCodeInternal,
                                                     x.Key.ExternalCode,
                                                     PickedQuantity = x.Sum(y => y.PickedQuantity),
                                                     RemainQuantity = x.Sum(y => y.Quantity - y.PickedQuantity)
                                                 });

            //var burstRetailsRemainsToPick = burstRetailsGrouped.Where(x => x.RemainQuantity > 0);

            await ResetCurrentQuantitiesOnOrderLinesAndReservedQuantityOnProductAsync(customerId, orderNumber, cancellationToken);

            var burstRetailsToReturnToStock = burstRetailsGrouped.Where(x => x.PickedQuantity > 0);

            if (burstRetailsToReturnToStock.Any())
            {
                groupNumber = await toolsService.GetCounterAsync(null, null, "OrderingGroup", true, cancellationToken);
                OrderingGroupEntity orderingGroup = new OrderingGroupEntity();

                foreach (var retailToReturnToStock in burstRetailsToReturnToStock)
                {
                    Product? product = await repository.GetQuery<Product>()
                        .FirstOrDefaultAsync(x => x.CustomerId == retailToReturnToStock.CustomerId && x.ProductCode == retailToReturnToStock.ProductCode, cancellationToken: cancellationToken);

                    if (product != null)
                    {
                        if (product.ReceiptQuantity < 0) product.ReceiptQuantity = 0;
                        product.ReceiptQuantity += retailToReturnToStock.PickedQuantity;
                        if (product.ReceiptQuantity < 0) product.ReceiptQuantity = 0;
                        await repository.UpdateAsync(product, cancellationToken: cancellationToken);
                    }

                    PickingLot? pickinglot = await GetPickingLotRetailAsync(customerId, orderNumber, retailToReturnToStock.ProductCode, cancellationToken);
                    orderingGroup.CustomerId = customerId;
                    orderingGroup.GroupNumber = groupNumber;
                    orderingGroup.ProductCode = retailToReturnToStock.ProductCode ?? string.Empty;
                    orderingGroup.BarCode = retailToReturnToStock.BarCode ?? string.Empty;
                    orderingGroup.BarCodeInternal = retailToReturnToStock.BarCodeInternal ?? string.Empty;
                    orderingGroup.ExternalCode = retailToReturnToStock.ExternalCode ?? string.Empty;
                    orderingGroup.QuantityPicking = retailToReturnToStock.PickedQuantity;
                    orderingGroup.QuantityReserve = 0;
                    orderingGroup.QuantityRebut = 0;
                    orderingGroup.ProductLotCode = pickinglot?.ProductLotCode ?? string.Empty;
                    orderingGroup.CreatedDate = DateTime.Now;
                    orderingGroup.EventStock = "10";
                    orderingGroup.EventSource = orderNumber;
                    orderingGroup.Login = login;
                    await CreateEnsembleAsync(orderingGroup, cancellationToken);
                }
            }

            return groupNumber;
        }

        private async Task ResetCurrentQuantitiesOnOrderLinesAndReservedQuantityOnProductAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            var query = from product in repository.GetQuery<Product>()
                        join line in repository.GetQuery<OrderLine>()
                            on new { product.CustomerId, product.ProductCode }
                            equals new { line.CustomerId, line.ProductCode }
                        where line.CustomerId == customerId
                           && line.OrderNumber == orderNumber
                        select new { Product = product, OrderLine = line };

            var records = await query.ToListAsync(cancellationToken);

            foreach (var item in records)
            {
                item.Product.ReservedQuantity -= item.OrderLine.CurrentQuantity;
                item.OrderLine.CurrentQuantity = 0;
            }

            List<Product> productsToUpdate = records.Select(r => r.Product).ToList();
            List<OrderLine> orderLinesToUpdate = records.Select(r => r.OrderLine).ToList();

            await repository.UpdateRangeAsync(productsToUpdate, false, cancellationToken);
            await repository.UpdateRangeAsync(orderLinesToUpdate, false, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);
        }

        private async Task<PickingLot?> GetPickingLotRetailAsync(int customerId, string orderNumber, string? productCode, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<PickingLot>()
                .Where(x => x.CustomerId == customerId && x.OrderNumber == orderNumber && x.ProductCode == productCode)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task CreateEnsembleAsync(OrderingGroupEntity orderingGroupEntity, CancellationToken cancellationToken = default)
        {
            OrderingGroup entity = orderingGroupEntity.AdaptTo<OrderingGroup>();
            await repository.AddAsync(entity, cancellationToken: cancellationToken);
        }

        private async Task DeleteBurstRetailAsync(int burstId, string orderNumber, CancellationToken cancellationToken)
        {
            List<BurstRetail> burstRetailsToDelete = await repository.GetQuery<BurstRetail>()
               .Where(br => br.BurstId == burstId && br.OrderNumber == orderNumber)
               .ToListAsync(cancellationToken);

            if (burstRetailsToDelete.Count != 0)
            {
                await repository.RemoveRangeAsync(burstRetailsToDelete, true, cancellationToken);
            }

            bool hasRemainingRetails = await repository.GetQuery<BurstRetail>().AnyAsync(br => br.BurstId == burstId, cancellationToken);

            if (!hasRemainingRetails)
            {
                Burst? burst = await repository.GetQuery<Burst>()
                    .FirstOrDefaultAsync(b => b.BurstId == burstId, cancellationToken);

                if (burst != null)
                {
                    await repository.RemoveAsync(burst, true, cancellationToken);
                }
            }
        }

        private async Task ResetOrderToCancelededStateAsync(string orderNumber, int customerId, int groupNumber, CancellationToken cancellationToken)
        {
            await ResetOrderDateLancementAndUpdateStateAsync(customerId, orderNumber, "95", cancellationToken);
            string textEvenement = "Annulation de la commande par le client";
            if (groupNumber > 0)
            {
                textEvenement = $"{textEvenement}<br>Ensemble n° {groupNumber} à réintégrer en stock.";
            }
            await quickAccessService.CreateOrderEventAsync(new CreateOrderEventCommand { OrderNumber = orderNumber, EventCode = "20", Comment = textEvenement, OrderState = "95", LockCode = "0" }, true, cancellationToken);
        }

        private async Task ResetOrderDateLancementAndUpdateStateAsync(int customerId, string orderNumber, string orderState, CancellationToken cancellationToken)
        {
            Order? order = await repository.GetQuery<Order>().FirstOrDefaultAsync(x => x.CustomerId == customerId && x.OrderNumber == orderNumber, cancellationToken: cancellationToken);
            if (order != null)
            {
                order.OrderDate = null;
                order.StateCode = orderState;
                await repository.UpdateAsync(order, cancellationToken: cancellationToken);
            }
        }

        private async Task<string?> GetBoxOrderNumberAsync(int burstId, int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<SortingLocation>()
                .Where(x => x.CustomerId == customerId && x.OrderNumber == orderNumber && x.BurstId == burstId)
                .Select(x => x.BoxNumber)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task SendMailNotificationToCustomerPiloteAnnulationOrderAsync(int customerId, string orderNumber, int groupNumber, int burstId, string? boxNumber, CancellationToken cancellationToken)
        {
            var currentCustomer = await repository.GetQuery<Customer>()
                .Where(x => x.CustomerId == customerId)
                .Select(x => new { CustomerMail = x.CustomerMail, CustomerCode = x.Code })
                .FirstOrDefaultAsync(cancellationToken);
            string msgBAC = string.Empty;
            string msgGroupNumber = string.Empty;
            if (!string.IsNullOrEmpty(boxNumber))
            {
                msgBAC = $", BAC n° {boxNumber}";
            }
            if (groupNumber > 0)
            {
                msgGroupNumber = $" \nL’ensemble n° {groupNumber} a été généré avec le contenu prélevé au picking.\nMerci de ranger l’ensemble pour réintégrer le stock.";
            }
            if (!string.IsNullOrEmpty(currentCustomer?.CustomerMail))
            {
                string mailText = $"Bonjour,\n\nLe client {currentCustomer.CustomerCode} a annulé la commande n° {orderNumber},  Rafale n° {burstId}{msgBAC}.{msgGroupNumber}";

                await mailService.SendEmailAsync(new MailRequest
                {
                    FromEmail = "crossmobile@crosslog.com",
                    ToEmails = new List<string> { currentCustomer.CustomerMail },
                    Subject = $"Annulation de la commande n° {orderNumber} par le client {currentCustomer.CustomerCode}",
                    Body = mailText
                });
            }
        }

        private async Task CancelPartialOrderBurstGlobalAsync(string orderNumber, string login, int burstGlobalId, CancellationToken cancellationToken = default)
        {
            BurstGlobal? burstglobal = await repository.GetQuery<BurstGlobal>().Where(x => x.BurstGlobalId == burstGlobalId).FirstOrDefaultAsync(cancellationToken);
            if (burstglobal != null)
            {
                List<BurstRetail> burstglobalretail = MapBurstGlobalToBurstRetailsAsync(burstglobal);
                int groupNumber = await CreateOrderingGroupsToRestockBurstsAsync(burstglobal.CustomerId, burstglobalretail, orderNumber, login, cancellationToken);
                await ResetOrderToCancelededStateAsync(orderNumber, burstglobal.CustomerId, groupNumber, cancellationToken);
                await repository.RemoveAsync(burstglobal, cancellationToken: cancellationToken);
                await SendMailNotificationToCustomerPiloteAnnulationCancelAsync(burstglobal.CustomerId, orderNumber, groupNumber, cancellationToken);
            }
        }

        private async Task SendMailNotificationToCustomerPiloteAnnulationCancelAsync(int customerId, string orderNumber, int groupNumber, CancellationToken cancellationToken)
        {
            var currentCustomer = await repository.GetQuery<Customer>()
                .Where(x => x.CustomerId == customerId)
                .Select(x => new { CustomerMail = x.CustomerMail, CustomerCode = x.Code })
                .FirstOrDefaultAsync(cancellationToken);
            string msgGroupNumber = string.Empty;
            if (groupNumber > 0)
            {
                msgGroupNumber = $" \nL’ensemble n° {groupNumber} a été généré avec le contenu prélevé au picking.\nMerci de ranger l’ensemble pour réintégrer le stock.";
            }
            string mailText = $"Bonjour,\n\nLe client {currentCustomer?.CustomerCode} a annulé la commande n° {orderNumber},  {msgGroupNumber}.";
            if (currentCustomer?.CustomerMail != null)
            {
                await mailService.SendEmailAsync(new MailRequest
                {
                    FromEmail = "crossmobile@crosslog.com",
                    ToEmails = new List<string> { currentCustomer.CustomerMail },
                    Subject = $"Annulation de la commande n° {orderNumber} annulée, client {currentCustomer.CustomerCode}",
                    Body = mailText
                });
            }
        }

        private static List<BurstRetail> MapBurstGlobalToBurstRetailsAsync(BurstGlobal burstglobal)
        {
            if (burstglobal.State != 1)
                return new List<BurstRetail>();

            BurstRetail burstRetail = burstglobal.AdaptTo<BurstRetail>();
            burstRetail.PickedQuantity = 1;

            return new List<BurstRetail> { burstRetail };
        }

        private async Task<int> GetBurstGlobalIdByOrderNumberAsync(int customerId, string orderNumber, CancellationToken ctx)
        {
            BurstGlobal? burstGlobal = await repository
                .GetQuery<BurstGlobal>()
                .FirstOrDefaultAsync(x => x.CustomerId == customerId && x.OrderNumber == orderNumber, cancellationToken: ctx);
            return burstGlobal != null ? burstGlobal.BurstGlobalId : -1;
        }

        private static string BuildFilter(GetOrdersForInstructionDocumentaireQuery orderFilter)
        {
            string filter = string.Empty;

            if (orderFilter != null)
            {
                if (!string.IsNullOrEmpty(orderFilter.OrderNumber))
                {
                    filter += $" and `order`.OrderNumber like '{SqlQueryTools.EscapeString(orderFilter.OrderNumber)}%' ";
                }
                if (!string.IsNullOrEmpty(orderFilter.StateCode))
                {
                    filter += $" and `order`.StateCode in ({orderFilter.StateCode}) ";
                }
                if (!string.IsNullOrEmpty(orderFilter.FilterInstructionDocumentsBlocking))
                {
                    filter += $" and `order`.InstructionDocumentsBlocking in ({orderFilter.FilterInstructionDocumentsBlocking}) ";
                }
                else
                {
                    filter += $" and `order`.InstructionDocumentsBlocking in (-1) ";
                }
            }

            return filter;
        }

        private async Task<InstructionDocumentCheckResult> IsAllInstructionDocumentsAreAttachedAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            // Check if global pack file is uploaded
            bool isGlobalPackFileUploaded = await repository.GetQuery<OrderDocument>()
                .AnyAsync(od => od.CustomerId == customerId
                             && od.OrderNumber == orderNumber
                             && (od.DocumentType == AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_PACK_GOUPING
                                 || od.DocumentType == AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_PACK_FOR_ORDER_GROUPING),
                          cancellationToken);

            // Packs without required instruction document
            List<string> packsWithoutDoc = await repository.GetQuery<Pack>()
                .Where(p => p.CustomerId == customerId && p.OrderNumber == orderNumber)
                .Where(p => !repository.GetQuery<OrderDocument>().Any(od =>
                    od.CustomerId == p.CustomerId &&
                    od.OrderNumber == p.OrderNumber &&
                    od.TemporaryPackId == p.TemporaryPackId &&
                    od.DocumentType == AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_PACK))
                .Select(p => p.PackNumber)
                .ToListAsync(cancellationToken);

            return new InstructionDocumentCheckResult
            {
                IsAllInstructionDocumentsAttached = packsWithoutDoc.Count == 0,
                PackNumbers = string.Join(",", packsWithoutDoc),
                IsGlobalPackFileUploaded = isGlobalPackFileUploaded
            };
        }

        private async Task<bool> IsCarrierManagedByCustomerAsync(int customerId, string? carrierCode, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<CarrierService>()
                .AnyAsync(cs =>
                    cs.CustomerId == customerId &&
                    cs.CarrierCode == carrierCode &&
                    cs.CustomerCarrier == 1,
                    cancellationToken);
        }

        private async Task UnlockOrderBlockingInstructionDocumentByClientAsync(Order order, string username, CancellationToken cancellationToken)
        {
            order.InstructionDocumentsBlocking = 2;
            order.UnlockInstructionDocDate = DateTime.Now;
            order.UnlockInstructionDocLogin = username;
            await repository.UpdateAsync(order, true, cancellationToken);
            await SendMailNotificationToPiloteThatOrderUnblockedAsync(order.OrderNumber, order.CustomerId, cancellationToken);
        }

        private async Task SendMailNotificationToPiloteThatOrderUnblockedAsync(string orderNumber, int customerId, CancellationToken cancellationToken)
        {
            var currentCustomer = await repository.GetQuery<Customer>()
                .Where(x => x.CustomerId == customerId)
                .Select(x => new { CustomerMail = x.CustomerMail, CustomerCode = x.Code })
                .FirstOrDefaultAsync(cancellationToken);

            string mailText = $"La commande n°{orderNumber} qui était en attente de consignes d'expédition a été débloquée par le client pour être expédiée.";
            mailText += $"<a class=\"btn btn-primary\" href=\"{configuration["Crossdesk360BaseURL"] + configuration["Crossdesk360Page:InstructionDocumentaire"]}\" target=\"_blank\">Consigne d'expédition</a>";
            if (!string.IsNullOrEmpty(currentCustomer?.CustomerMail))
            {
                await mailService.SendEmailAsync(new MailRequest
                {
                    FromEmail = "crossmobile@crosslog.com",
                    ToEmails = new List<string> { currentCustomer.CustomerMail },
                    Subject = $"la commande n°{orderNumber} – « {currentCustomer.CustomerCode} » a été débloquée par le client",
                    Body = mailText
                });
            }
        }

        private async Task SetDocumentNameAsync(string fileName, Guid documentGuid, CancellationToken cancellationToken)
        {
            Document? document = await crossDocumentRepository.GetQuery<Document>().FirstOrDefaultAsync(x => x.DocumentId == documentGuid, cancellationToken);
            if (document != null)
            {
                document.Name = fileName;
                await crossDocumentRepository.UpdateAsync(document, true, cancellationToken);
            }
        }

        private async Task<List<Order>> GetOrdersByOrderGroupingIdAsync(int? orderGroupingId, CancellationToken cancellationToken)
        {
            if (orderGroupingId == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderGroupNotFound, cancellationToken);
            List<Order> orders = await repository.GetQuery<Order>()
                .Where(o => o.OrderGroupingId == orderGroupingId)
                .ToListAsync(cancellationToken);
            if (orders.Count == 0)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderGroupNotFound, cancellationToken);
            return orders;
        }

        private static bool IsPdf(IFormFile file)
        {
            // simple magic number check for PDF header "%PDF"
            using BinaryReader reader = new BinaryReader(file.OpenReadStream());
            byte[] header = reader.ReadBytes(4);
            return header.Length == 4 && header[0] == 0x25 && header[1] == 0x50 &&
                   header[2] == 0x44 && header[3] == 0x46;
        }

        private async Task<Order> GetOrderByIdAsync(int orderId, CancellationToken cancellationToken = default)
        {
            Order? order = await repository.GetQuery<Order>()
                .FirstOrDefaultAsync(o => o.OrderId == orderId, cancellationToken);
            if (order == null) throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderNotFound, cancellationToken);
            return order!;
        }

        private async Task<GetDocumentsByTypeResult> GetDocumentsForOrderAsync(GetDocumentsByTypeQuery query, CancellationToken cancellationToken = default)
        {
            Order order = await GetOrderByIdAsync(query.OrderId, cancellationToken);
            List<DocumentsManagementGridResult> globalDocuments = await GetOrderInstructionDocumentsAsync(order.CustomerId, order.OrderNumber, cancellationToken);

            List<DocumentsManagementGridResult> orderDocuments = globalDocuments.Where(x => x.DocumentType == AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_ORDER).ToList();

            List<DocumentsManagementGridResult> packDocuments = await GetPackInstructionDocumentsAsync(order.CustomerId, order.OrderNumber, cancellationToken);

            List<DocumentsManagementGridResult> packDocumentsGlobal = globalDocuments.Where(x => x.DocumentType == AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_PACK_GOUPING).ToList();

            return new GetDocumentsByTypeResult
            {
                OrderDocuments = orderDocuments,
                PackDocuments = packDocuments,
                PackDocumentsGlobal = packDocumentsGlobal
            };
        }

        private async Task<GetDocumentsByTypeResult> GetDocumentsForGroupAsync(GetDocumentsByTypeQuery query, CancellationToken cancellationToken = default)
        {
            List<DocumentsManagementGridResult?> allDocuments = await GetOrderInstructionDocumentsForGroupAsync(query.OrderGroupingId, cancellationToken);
            if (allDocuments.Count == 0)
            {
                return new GetDocumentsByTypeResult();
            }
            List<DocumentsManagementGridResult> orderDocuments = allDocuments.Where(x => x!.DocumentType == AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_ORDER_GOUPING).ToList()!;
            List<DocumentsManagementGridResult> packDocumentsGlobal = allDocuments.Where(x => x!.DocumentType == AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_PACK_FOR_ORDER_GROUPING).ToList()!;

            return new GetDocumentsByTypeResult
            {
                OrderDocuments = orderDocuments,
                PackDocuments = [],
                PackDocumentsGlobal = packDocumentsGlobal
            };
        }

        private async Task<GetDocumentsByTypeResult> GetDocumentsForPalletizedGroupAsync(GetDocumentsByTypeQuery query, CancellationToken cancellationToken = default)
        {
            List<DocumentsManagementGridResult?> allDocuments = await GetOrderInstructionDocumentsForGroupAsync(query.OrderGroupingId, cancellationToken);
            List<DocumentsManagementGridResult> palletDocuments = await GetPalletInstructionDocumentsAsync(query.OrderGroupingId, false, cancellationToken);
            List<DocumentsManagementGridResult> pallets = await GetPalletsAsync(query.OrderGroupingId, cancellationToken);
            if (allDocuments == null)
            {
                return new GetDocumentsByTypeResult
                {
                    OrderDocuments = [],
                    PackDocuments = [],
                    PalletDocuments = palletDocuments,
                    Pallets = pallets,
                    PalletDocumentsGlobal = []
                };
            }
            List<DocumentsManagementGridResult> orderDocuments = allDocuments.Where(x => x!.DocumentType == AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_ORDER_GOUPING).ToList()!;
            List<DocumentsManagementGridResult> palletDocumentsGlobal = allDocuments.Where(x => x!.DocumentType == AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_PALLET_FOR_ORDER_GROUPING).ToList()!;

            return new GetDocumentsByTypeResult
            {
                OrderDocuments = orderDocuments,
                PackDocuments = [],
                PalletDocuments = palletDocuments,
                Pallets = pallets,
                PalletDocumentsGlobal = palletDocumentsGlobal
            };
        }

        private async Task<List<DocumentsManagementGridResult>> GetPalletInstructionDocumentsAsync(int orderGroupingId, bool globalFiles, CancellationToken cancellationToken)
        {
            List<DocumentsManagementGridResult> documents = await GetPalletInstructionDocumentsTypeAsync(orderGroupingId, globalFiles, cancellationToken);
            List<Document> crossDocuments = new List<Document>();
            if (documents.Count != 0)
            {
                crossDocuments = await GetCrossDocumentsNamesAsync(documents, cancellationToken);
            }
            foreach (DocumentsManagementGridResult orderDocument in documents)
            {
                Document? crossDocument = crossDocuments.FirstOrDefault(x => x.DocumentId.ToString() == orderDocument.DocumentId);
                if (crossDocument != null)
                {
                    orderDocument.FileName = crossDocument.Name;
                }
                else
                {
                    orderDocument.FileName = orderDocument?.DocumentType!;
                }
            }
            return documents;
        }

        private async Task<List<DocumentsManagementGridResult>> GetPalletInstructionDocumentsTypeAsync(int orderGroupingId, bool globalFiles, CancellationToken cancellationToken)
        {
            CompositeFormat query = CompositeFormat.Parse(OrderManagementQueries.SQL_PALLET_INSTRUCTION_DOCUMENTS_GET);

            string sqlQuery = string.Format(
                CultureInfo.InvariantCulture,
                query,
                AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_PALLET_GOUPING,
                AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_PALLET_FOR_ORDER_GROUPING,
                !globalFiles ? "" : " OR (orderdocument.TemporaryPackId IS NULL) "
            );

            List<PalletInstructionDocumentsResult> result = await repository.GetSqlQuery<PalletInstructionDocumentsResult>(
                sqlQuery,
                new MySqlParameter("@OrderGroupingId", orderGroupingId)
            ).ToListAsync(cancellationToken);

            return result.AdaptTo<List<DocumentsManagementGridResult>>();
        }

        private async Task<List<DocumentsManagementGridResult>> GetPalletsAsync(int orderGroupingId, CancellationToken cancellationToken)
        {
            IQueryable<DocumentsManagementGridResult> query =
                from order in repository.GetQuery<Order>()
                join pack in repository.GetQuery<Pack>()
                    on new { order.CustomerId, order.OrderNumber }
                    equals new { pack.CustomerId, pack.OrderNumber }
                    into orderPacks
                from pack in orderPacks.DefaultIfEmpty()
                join masterpack in repository.GetQuery<MasterPack>()
                    on pack.MasterPackId equals masterpack.MasterPackId
                join packageType in repository.GetQuery<PackageType>()
                    on masterpack.PackageTypeId equals packageType.PackageTypeId into packageTypes
                from pt in packageTypes.DefaultIfEmpty()
                where order.OrderGroupingId == orderGroupingId
                group new { pack, pt } by masterpack.MasterPackId
                into g
                select new DocumentsManagementGridResult
                {
                    MasterPackId = g.Key,
                    PalletWeight = g.Sum(x => x.pack.WeightEstablished) + g.Select(x => x.pt.Weight).FirstOrDefault(),
                    PackCount = g.Count(x => x.pack != null && x.pack.PackId > 0)
                };

            return await query.ToListAsync(cancellationToken);
        }

        private async Task<List<DocumentsManagementGridResult>> GetOrderInstructionDocumentsAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
        {
            List<string> documentTypes = new List<string>
            {
                AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_ORDER,
                AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_PACK_GOUPING
            };

            List<DocumentsManagementGridResult> documents = await repository.GetQuery<OrderDocument>()
                .Where(od => od.CustomerId == customerId
                             && od.OrderNumber == orderNumber
                             && documentTypes.Contains(od.DocumentType))
                .Select(od => new DocumentsManagementGridResult
                {
                    OrderDocumentId = od.OrderDocumentId,
                    DocumentId = od.DocumentId,
                    CustomerId = od.CustomerId,
                    OrderNumber = od.OrderNumber,
                    TemporaryPackId = od.TemporaryPackId,
                    DocumentType = od.DocumentType,
                    Copies = od.Copies,
                    DocumentPrinted = od.DocumentPrinted ? 1 : 0
                })
                .ToListAsync(cancellationToken);

            if (documents.Count != 0)
            {
                List<string> documentIds = documents
                    .Where(d => !string.IsNullOrWhiteSpace(d.DocumentId))
                    .Select(d => d.DocumentId)
                    .Distinct()
                    .ToList()!;

                List<Guid> documentGuids = documentIds
                    .Where(id => Guid.TryParse(id, out _))
                    .Select(Guid.Parse)
                    .ToList();

                List<Document> crossDocuments = await crossDocumentRepository.GetQuery<Document>()
                    .Where(d => documentGuids.Contains(d.DocumentId))
                    .ToListAsync(cancellationToken);

                foreach (DocumentsManagementGridResult? orderDocument in documents)
                {
                    Document? crossDoc = crossDocuments.FirstOrDefault(cd => cd.DocumentId == Guid.Parse(orderDocument.DocumentId!));
                    orderDocument.FileName = crossDoc?.Name ?? orderDocument.DocumentType ?? string.Empty;
                }
            }

            return documents;
        }

        private async Task<List<DocumentsManagementGridResult>> GetPackInstructionDocumentsAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
        {
            string packDocumentType = AppConsts.DocumentManagementConsts.INSTRUCTION_DOCUMENT_PACK;

            IQueryable<DocumentsManagementGridResult> query =
                from pack in repository.GetQuery<Pack>()
                join orderDocument in repository.GetQuery<OrderDocument>()
                    on new
                    {
                        TemporaryPackId = (int?)pack.TemporaryPackId,
                        CustomerId = pack.CustomerId,
                        OrderNumber = pack.OrderNumber
                    }
                    equals new
                    {
                        TemporaryPackId = orderDocument.TemporaryPackId,
                        CustomerId = orderDocument.CustomerId,
                        OrderNumber = orderDocument.OrderNumber
                    }
                    into packDocs
                from od in packDocs
                    .Where(x => x.DocumentType == packDocumentType)
                    .DefaultIfEmpty()
                where pack.CustomerId == customerId
                      && pack.OrderNumber == orderNumber
                select new DocumentsManagementGridResult
                {
                    PackId = pack.PackId,
                    CustomerId = pack.CustomerId,
                    OrderNumber = pack.OrderNumber,
                    TemporaryPackId = pack.TemporaryPackId,
                    PackNumber = pack.PackNumber,
                    WeightEstablished = pack.WeightEstablished,
                    OrderDocumentId = od != null ? od.OrderDocumentId : 0,
                    DocumentId = od != null ? od.DocumentId : string.Empty,
                    DocumentType = od != null ? od.DocumentType : string.Empty,
                    Copies = od != null ? od.Copies : 0,
                    DocumentPrinted = od != null && od.DocumentPrinted ? 1 : 0
                };

            return await query.ToListAsync(cancellationToken);
        }

        private async Task<List<Document>> GetCrossDocumentsNamesAsync(List<DocumentsManagementGridResult> orderDocuments, CancellationToken cancellationToken)
        {
            List<Guid> validDocumentIds = orderDocuments
                .Where(x => Guid.TryParse(x.DocumentId, out _))
                .Select(x => Guid.Parse(x.DocumentId!))
                .Distinct()
                .ToList();

            List<Document> documents = await crossDocumentRepository.GetQuery<Document>()
                .Where(d => validDocumentIds.Contains(d.DocumentId))
                .ToListAsync(cancellationToken);
            return documents;
        }

        private async Task<List<DocumentsManagementGridResult>> GetOrderInstructionDocumentsForGroupTypeAsync(int customerId, List<Order> orders, CancellationToken cancellationToken)
        {
            List<string> orderNumbers = orders.Select(o => o.OrderNumber).ToList();

            IQueryable<DocumentsManagementGridResult> query =
                from od in repository.GetQuery<OrderDocument>()
                where od.CustomerId == customerId
                      && orderNumbers.Contains(od.OrderNumber)
                select new DocumentsManagementGridResult
                {
                    OrderDocumentId = od.OrderDocumentId,
                    DocumentId = od.DocumentId,
                    CustomerId = od.CustomerId,
                    OrderNumber = od.OrderNumber,
                    TemporaryPackId = od.TemporaryPackId,
                    DocumentType = od.DocumentType,
                    Copies = od.Copies,
                    DocumentPrinted = od.DocumentPrinted ? 1 : 0
                };

            return await query.ToListAsync(cancellationToken);
        }

        private async Task GroupOrdersAsync(List<int> ordersToGroup, bool shouldPalletize, CancellationToken cancellationToken)
        {
            if (ordersToGroup.Count == 0)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NoOrdersToGroup, cancellationToken);
            }
            await repository.ExecuteInTransactionAsync(async () =>
            {
                int? groupingOrderId = await CreateGroupingOrderAndGetIdAsync(shouldPalletize, cancellationToken);
                List<OrderGrouping> orderGroupings = await GetActualOrderGroupingForOrdersAsync(string.Join(",", ordersToGroup), cancellationToken);
                List<Order> ordersCarrierManagedByCrosslog = await GetOrdersCarrierManagedByCrosslogAsync(ordersToGroup, cancellationToken);
                if (shouldPalletize && ordersCarrierManagedByCrosslog.Count != 0)
                {
                    Dictionary<string, string> errorParams1 = new Dictionary<string, string>
                    {
                        { "[orderNumbers]", string.Join(",", ordersCarrierManagedByCrosslog?.Select(x => x.OrderNumber)!) }
                    };
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrdersNotManagedByClientCarrier, errorParams1, cancellationToken);
                }
                List<Order> ordersList = await repository.GetQuery<Order>()
                                  .Where(o => ordersToGroup.Contains(o.OrderId))
                                  .ToListAsync(cancellationToken);

                foreach (Order? order in ordersList)
                {
                    order.OrderGroupingId = groupingOrderId;
                }
                await repository.UpdateRangeAsync(ordersList, true, cancellationToken);
                if (orderGroupings.Count != 0)
                {
                    await DeleteNotUsedGroupingOrdersAsync(orderGroupings.Select(x => x.OrderGroupingId).ToList(), cancellationToken);
                }
            }, cancellationToken);
        }

        private async Task<int?> CreateGroupingOrderAndGetIdAsync(bool shouldPalletize, CancellationToken cancellationToken)
        {
            OrderGrouping orderGrouping = new OrderGrouping
            {
                IsPalletized = shouldPalletize ? 1 : 0
            };

            await repository.AddAsync(orderGrouping, saveChanges: true, cancellationToken);

            return orderGrouping.OrderGroupingId;
        }

        private async Task<List<OrderGrouping>> GetActualOrderGroupingForOrdersAsync(string orderIds, CancellationToken cancellationToken)
        {
            List<int> orderIdList = orderIds.Split(',')
                              .Select(int.Parse)
                              .ToList();

            return await repository.GetQuery<Order>()
                .Where(o => orderIdList.Contains(o.OrderId) && o.OrderGroupingId != null)
                .Select(o => new OrderGrouping
                {
                    OrderGroupingId = (int)o.OrderGroupingId!
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<List<Order>> GetOrdersCarrierManagedByCrosslogAsync(List<int> ordersToGroup, CancellationToken cancellationToken)
        {
            IQueryable<Order> ordersCarrierQuery =
               from o in repository.GetQuery<Order>()
               join cs in repository.GetQuery<CarrierService>()
                   on new { o.CarrierCode, o.CustomerId } equals new { cs.CarrierCode, cs.CustomerId }
               where ordersToGroup.Contains(o.OrderId)
               group cs by new { o.OrderId, o.OrderNumber } into g
               where g.Max(x => x.CustomerCarrier) == 0
               select new Order
               {
                   OrderId = g.Key.OrderId,
                   OrderNumber = g.Key.OrderNumber
               };

            return await ordersCarrierQuery.ToListAsync(cancellationToken);
        }

        private async Task DeleteNotUsedGroupingOrdersAsync(List<int> orderGroupingIds, CancellationToken cancellationToken)
        {
            IQueryable<OrderGrouping> unusedGroupingsQuery =
                from og in repository.GetQuery<OrderGrouping>()
                where orderGroupingIds.Contains(og.OrderGroupingId) &&
                      !(from o in repository.GetQuery<Order>()
                        where orderGroupingIds.Contains((int)o.OrderGroupingId!)
                        select o.OrderGroupingId).Contains(og.OrderGroupingId)
                select og;

            List<OrderGrouping> unusedGroupings = await unusedGroupingsQuery.ToListAsync(cancellationToken);

            if (unusedGroupings.Count > 0)
                await repository.RemoveRangeAsync(unusedGroupings, true, cancellationToken);
        }

        private async Task IsAllOrdersWithSameCarrierAsync(List<int> ordersToGroup, bool throwException, CancellationToken cancellationToken)
        {
            List<Carrier> carriers = await repository
                .GetQuery<Order>()
                .Where(o => ordersToGroup.Contains(o.OrderId))
                .Select(o => o.CarrierCode)
                .Distinct()
                .Select(code => new Carrier { CarrierCode = code! })
                .ToListAsync(cancellationToken);
            if ((carriers.Count > 1) && throwException)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.GroupingNotAllowedForMultipleCarriers, cancellationToken);
            }
        }

        private async Task IsAllCarriersManagedByCustomerAsync(List<int> ordersToGroup, bool throwException, CancellationToken cancellationToken)
        {
            List<Order> ordersWithCarrierNotManaged = await (
                from o in repository.GetQuery<Order>()
                where ordersToGroup.Contains(o.OrderId)
                where !(from cs in repository.GetQuery<CarrierService>()
                        where cs.CarrierCode == o.CarrierCode
                           && cs.CustomerId == o.CustomerId
                           && cs.CustomerCarrier == 1
                        select cs).Any()
                select new Order
                {
                    OrderId = o.OrderId,
                    OrderNumber = o.OrderNumber
                }
            ).ToListAsync(cancellationToken);

            if (ordersWithCarrierNotManaged.Count != 0 && throwException)
            {
                Dictionary<string, string> errorParams2 = new Dictionary<string, string>
                {
                    { "[orderNumbers]", string.Join(",", ordersWithCarrierNotManaged.Select(x => x.OrderNumber)) }
                };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PalletizationNotAllowedCarrierNotManaged, errorParams2, cancellationToken);

            }
        }

        private static List<int> GetOrderIdsToGroup(List<SelectedItem> ordersAndGroups, List<GetOrdersForInstructionDocumentaireResult> orders)
        {
            List<int> orderIdsList = ordersAndGroups
                .Where(x => x.Type == "order")
                .Select(x => x.Value)
                .ToList();

            List<int> groups = GetOrdersIdsFromGroups(
                ordersAndGroups
                    .Where(x => x.Type == "group")
                    .Select(x => x.Value)
                    .Distinct()
                    .ToList(), orders
            );

            orderIdsList.AddRange(groups);
            return orderIdsList;
        }

        private static List<int> GetOrdersIdsFromGroups(List<int> groupsCodes, List<GetOrdersForInstructionDocumentaireResult> orders)
        {
            if (groupsCodes.Count != 0)
            {
                return GetOrdersIdsForGroupCodes(groupsCodes, orders);
            }

            return new List<int>();
        }

        private static List<int> GetOrdersIdsForGroupCodes(List<int> groupsCodes, List<GetOrdersForInstructionDocumentaireResult> orders)
        {
            return orders
                .Where(x => groupsCodes.Contains((int)x.OrderGroupingId!))
                .Select(z => z.OrderId)
                .ToList();
        }

        private async Task SendMailNotificationToCustomerPiloteAnnulationBurstForInstructionAsync(int customerId, string orderNumber, int groupNumber, CancellationToken cancellationToken)
        {
            var currentCustomer = await repository.GetQuery<Customer>()
                .Where(x => x.CustomerId == customerId)
                .Select(x => new { CustomerMail = x.CustomerMail, CustomerCode = x.Code })
                .FirstOrDefaultAsync(cancellationToken);

            string msgGroupNumber = string.Empty;
            if (groupNumber > 0)
            {
                msgGroupNumber = $" \nLes produits sont à réintégrer en stock via l’ensemble de rangement n°{groupNumber}.";
            }
            if (!string.IsNullOrEmpty(currentCustomer?.CustomerMail))
            {
                string mailText = $"Bonjour,\n\nLa commande n°{orderNumber} a été annulée par le client , client {currentCustomer.CustomerCode},{msgGroupNumber}";
                await mailService.SendEmailAsync(new MailRequest
                {
                    FromEmail = "crossmobile@crosslog.com",
                    ToEmails = new List<string> { currentCustomer.CustomerMail },
                    Subject = $"Commande n° {orderNumber} annulée, client {currentCustomer.CustomerCode}",
                    Body = mailText
                });
            }
        }

        private async Task ResetOrderToCanceledState(Order order, int groupNumber, CancellationToken cancellationToken)
        {
            await ResetLaunchDateLancementAndUpdateStateAsync(order, "95", cancellationToken);
            string textEvenement = "Préparation de commande annulée via l’écran instruction documentaire";
            if (groupNumber > 0)
            {
                textEvenement = $"{textEvenement}<br>Ensemble n° {groupNumber} à réintégrer en stock.";
            }
            await quickAccessService.CreateOrderEventAsync(new CreateOrderEventCommand
            {
                OrderNumber = order.OrderNumber,
                EventCode = "20",
                Comment = textEvenement,
                OrderState = "10",
                LockCode = "0"
            }, true, cancellationToken);
        }

        private async Task<Burst?> GetBurstByOrderNumberAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            IQueryable<Burst> query =
                from burst in repository.GetQuery<Burst>()
                join burstRetail in repository.GetQuery<BurstRetail>()
                    on burst.BurstId equals burstRetail.BurstId
                where burstRetail.CustomerId == customerId
                      && burstRetail.OrderNumber == orderNumber
                select burst;

            return await query
                .Distinct()
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task ResetLaunchDateLancementAndUpdateStateAsync(Order order, string orderState, CancellationToken cancellationToken)
        {
            order.LaunchDate = null;
            order.StateCode = orderState;
            await repository.UpdateAsync(order, cancellationToken: cancellationToken);
        }

        private async Task UploadInstructionDocumentAsync(UploadInstructionDocumentRequest request, CancellationToken cancellationToken = default)
        {
            // 1. Get orders (single or grouping)
            List<Order> orders = [];
            List<Pack> packs = [];
            if (request.OrderId.HasValue)
            {
                Order order = await GetOrderByIdAsync(request.OrderId.Value, cancellationToken);
                orders = new List<Order> { order };
                if (request.PackId.HasValue)
                {
                    Pack pack = await packService.GetPackByIdAsync(order.CustomerId, order.OrderNumber, request.PackId.Value, cancellationToken);

                }
            }
            else if (request.OrderGroupingId.HasValue)
            {
                orders = await GetOrdersByOrderGroupingIdAsync(request.OrderGroupingId, cancellationToken);
            }
            else if (request.MasterPackId.HasValue)
            {
                packs = await packService.GetPacksByMasterPackIdAsync(request.MasterPackId.Value, cancellationToken);
            }

            // 2. Get customer guid
            string customerGuid = await quickAccessService.GetCustomerGuidAsync(
                    orders.FirstOrDefault()!.CustomerId, cancellationToken);

            // 3. Create document in external service
            Result documentGuidResult = await quickAccessService.WsDocumentCreateAsync(
                Guid.Parse(customerGuid),
                request.DocumentType,
                AppConsts.PreparationConsts.PDF,
                request.Bytes,
                request.CustomerId,
                cancellationToken);

            if (!(documentGuidResult.IsSuccess && documentGuidResult.Data is Guid documentGuid))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(
                    new Error("500", documentGuidResult.Error.Description), cancellationToken);
                return;
            }

            // 4. Create order documents
            List<OrderDocument> orderDocuments = new();
            if (orders.Count > 0)
            {
                foreach (Order order in orders)
                {
                    if (request.UpdateOrders)
                    {
                        // For pack grouping case
                        order.UploadPackDocumentType = 0;
                    }

                    orderDocuments.Add(new OrderDocument
                    {
                        CustomerId = order.CustomerId,
                        OrderNumber = order.OrderNumber,
                        DocumentType = request.DocumentType,
                        DocumentId = documentGuid.ToString(),
                        Copies = 1,
                        DocumentPrinted = false
                    });
                }
            }
            else if (packs.Count > 0)
            {
                foreach (Pack pack in packs)
                {
                    orderDocuments.Add(new OrderDocument
                    {
                        CustomerId = pack.CustomerId,
                        OrderNumber = pack.OrderNumber,
                        TemporaryPackId = pack.TemporaryPackId,
                        DocumentType = request.DocumentType,
                        DocumentId = documentGuid.ToString(),
                        Copies = 1,
                        DocumentPrinted = false
                    });
                }
            }

            // 5. Save changes
            if (request.UpdateOrders)
            {
                await repository.UpdateRangeAsync(orders, false, cancellationToken);
                await repository.AddRangeAsync(orderDocuments, false, cancellationToken);
                await repository.SaveChangesAsync(cancellationToken);
            }
            else
            {
                if (orderDocuments.Count == 1)
                    await repository.AddAsync(orderDocuments.FirstOrDefault()!, true, cancellationToken);
                else
                    await repository.AddRangeAsync(orderDocuments, true, cancellationToken);
            }

            // 6. Set document name
            await SetDocumentNameAsync(request.FileName, documentGuid, cancellationToken);
        }

        private async Task SetOrderIsPickupRequestAsync(int orderId, short pickingRequest, CancellationToken cancellationToken)
        {
            Order order = await GetOrderByIdAsync(orderId, cancellationToken);
            order.IsPickupRequest = pickingRequest;
            await repository.UpdateAsync(order, true, cancellationToken);
        }

        private async Task SetOrderGroupingIsPickupRequestAsync(int? orderGroupingId, short pickingRequest, CancellationToken cancellationToken)
        {
            List<Order> orders = await GetOrdersByOrderGroupingIdAsync(orderGroupingId, cancellationToken);
            foreach (Order order in orders)
            {
                order.IsPickupRequest = pickingRequest;
            }
            await repository.UpdateRangeAsync(orders, true, cancellationToken);
        }

        private async Task<OrderGrouping> GetOrderGroupingById(int orderGroupingId, CancellationToken cancellationToken)
        {
            OrderGrouping? orderGrouping = await repository.GetQuery<OrderGrouping>()
                .Where(og => og.OrderGroupingId == orderGroupingId)
                .FirstOrDefaultAsync(cancellationToken);
            if (orderGrouping == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderGroupingNotFound, cancellationToken);
            }
            return orderGrouping!;
        }
        #endregion
    }
}
