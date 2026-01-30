#region Using Directives
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.EasyColis;
using Crosslog.Crossdesk360.Application.Features.EasyColis.GetLastestPackForCustomer;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Preparation.DeclarePacks;
using Crosslog.Crossdesk360.Application.Features.Preparation.GetColisageOrdersComposition;
using Crosslog.Crossdesk360.Application.Features.Preparation.GetLatestBursts;
using Crosslog.Crossdesk360.Application.Features.Preparation.GetOrderPrinterDocuments;
using Crosslog.Crossdesk360.Application.Features.Preparation.LoadRafaleContent;
using Crosslog.Crossdesk360.Application.Features.Preparation.ReprintOrderDocuments;
using Crosslog.Crossdesk360.Application.Features.Preparation.ReprintRafale;
using Crosslog.Crossdesk360.Application.Features.Preparation.ReprintTruck;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Models.CrossDocument;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Text;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;
using static Crosslog.Crossdesk360.Domain.RequestModels.RepartitionRequests;
#endregion

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class PreparationService(IEasyColisService easyColisService,
            IUserContext userContext,
            IQuickAccessService quickAccessService,
            IRepartitionService repartitionService,
            IPrinterService printerService,
            IGlobalCustomerService globalCustomerService,
            IGlobalCustomerRepository repository,
            IToolsService toolsService,
            IExpeditionService expeditionService,
            ICrossDocumentRepository crossDocumentRepository,
            ICustomExceptionService customExceptionService) : IPreparationService
    {
        public async Task<Result> DeclarePacksAsync(DeclarePacksCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            string username = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            IEnumerable<GetLatestPackForCustomerResult> packResult = await easyColisService.GetLatestPackForCustomerAsync(true, cancellationToken);
            List<StandardListResult> result = packResult.GroupBy(l => l.CollectName).Select(cl => new StandardListResult
            {
                Id = cl.First().CollectName,
                Label = cl.First().CollectName,
                Information = cl.Count().ToString(CultureInfo.InvariantCulture)
            }).OrderBy(x => x.Label).ToList();

            string truckId = string.Empty;
            List<string> documentsIds = new List<string>();
            foreach (StandardListResult? packsPerCarrier in result.Where(packsPerCarrier => packsPerCarrier.Label == command.CollectName))
            {
                string printerParcelUrl = (await printerService.GetPrinterByNameAsync(command.PrinterParcelName, cancellationToken))?.Url ?? string.Empty;
                int warehouseId = await repository.GetQuery<Customer>()
                    .Where(x => x.CustomerId == customerId)
                    .Select(x => x.WarehouseId)
                    .FirstOrDefaultAsync(cancellationToken);
                truckId = await repartitionService.CreateAutomaticTruckAsync(
                        new CreateAutomaticTruckRequest 
                        { 
                            WarehouseId = warehouseId, 
                            CollectName = packsPerCarrier.Label, 
                            PrinterUrl = printerParcelUrl, 
                            PrinterName = command.PrinterParcelName, 
                            Login = username, 
                            CustomerIdFiltered = customerId, 
                            Brand = string.Empty 
                        }, cancellationToken);
                string printerDocumentUrl = (await printerService.GetPrinterByNameAsync(command.PrinterDocumentName, cancellationToken))?.Url ?? string.Empty;
                if (false)//(CurrentUserEntity.HaveShell && CurrentUserEntity.LocalPrint)
                {
                    if (!string.IsNullOrEmpty(truckId))
                    {

                        List<string> documentsId = await repartitionService.DeclareTruckAsync(new DeclareTruckRequest { TruckId = int.Parse(truckId, CultureInfo.InvariantCulture), LicensePlate = string.Empty, SealNumber = string.Empty, PrinterUrl = printerDocumentUrl, PrinterName = command.PrinterDocumentName, CustomerId = customerId }, cancellationToken);
                        for (int i = 0; i < documentsId.Count; i++)
                        {
                            documentsId[i] += "=" + await globalCustomerService.GetParameterValueAsync(customerId, AppConsts.PreparationConsts.DOCUMENT_EXPEDITION, cancellationToken) + ";";
                        }
                        documentsIds.Add(String.Concat(documentsId));
                    }
                }
                else if (await globalCustomerService.GetParameterValueAsync(customerId, AppConsts.PreparationConsts.DOCUUMENT_OUT, cancellationToken) == "1" && !string.IsNullOrEmpty(truckId))
                {
                    List<string> documentsId = await repartitionService.DeclareTruckAsync(
                            new DeclareTruckRequest 
                            { 
                                TruckId = int.Parse(truckId, CultureInfo.InvariantCulture), 
                                LicensePlate = string.Empty, 
                                SealNumber = string.Empty, 
                                PrinterUrl = printerDocumentUrl, 
                                PrinterName = command.PrinterDocumentName, 
                                CustomerId = customerId 
                            }, cancellationToken);

                    documentsIds.Add(String.Concat(documentsId));
                }
            }

            List<byte[]> documents = new List<byte[]>();
            foreach (string str in documentsIds)
            {
                Result res = await quickAccessService.WsDocumentGetByIdAsync(new Guid(str.Split('=')[0]), customerId, cancellationToken);
                if (res.IsSuccess && res.Data is byte[] documentContent)
                {
                    documents.Add(documentContent);
                }
            }
            return Result.Success(documents);
        }

        public async Task<Result> ReprintTruckAsync(ReprintTruckQuery query, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            string printerDocumentUrl = (await printerService.GetPrinterByNameAsync(query.PrinterDocumentName, cancellationToken))?.Url ?? string.Empty;
            List<string> documentsId = await repartitionService.DeclareTruckAsync(
                new DeclareTruckRequest 
                { 
                    TruckId = query.TruckId, 
                    LicensePlate = string.Empty, 
                    SealNumber = string.Empty, 
                    PrinterUrl = printerDocumentUrl, 
                    PrinterName = query.PrinterDocumentName, 
                    CustomerId = customerId 
                }, cancellationToken);

            List<byte[]> documents = new List<byte[]>();
            foreach (string str in documentsId)
            {
                Result res = await quickAccessService.WsDocumentGetByIdAsync(new Guid(str.Split('=')[0]), customerId, cancellationToken);
                if (res.IsSuccess && res.Data is byte[] documentContent)
                {
                    documents.Add(documentContent);
                }
            }
            return Result.Success(documents);
        }

        public async Task<LoadRafaleContentResult> LoadRafaleContentAsync(LoadRafaleContentQuery query, CancellationToken cancellationToken)
        {
            List<string> reprint = new List<string>();
            List<ItemListResult> ids = await GetBurstOrderIdsAsync(query.RafaleId);
            List<string> orderNumbers = new List<string>();

            foreach (ItemListResult id in ids)
            {
                reprint.Add(id.Id + "=1;");
                orderNumbers.Add(id.Label);
            }

            List<RafaleQueryResult> orderRetail = await GetRafaleOrderListAsync(query.RafaleId, cancellationToken);
            LoadRafaleContentResult loadRafaleContentResult = new LoadRafaleContentResult
            {
                RafaleQueryResult = orderRetail,
                ReprintResult = reprint
            };
            return loadRafaleContentResult;
        }

        private async Task<List<RafaleQueryResult>> GetRafaleOrderListAsync(int rafaleId, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            return await repository.GetSqlQuery<RafaleQueryResult>(
                PreparationQueries.SQL_RAFALE_ORDER_LIST_GET,
                new MySqlParameter("CustomerId", customerId),
                new MySqlParameter("RafaleId", rafaleId))
                .ToListAsync(cancellationToken);
        }

        private async Task<List<ItemListResult>> GetBurstOrderIdsAsync(int burstId)
        {
            string query = string.Format(CultureInfo.InvariantCulture, CompositeFormat.Parse(PreparationQueries.SQL_GET_BURST_ORDER_IDS), burstId);
            return await repository.GetSqlQuery<ItemListResult>(query).ToListAsync();
        }

        public async Task<ReprintOrderDocumentsResult> ReprintOrderDocumentsAsync(ReprintOrderDocumentsCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            Guid customerGuid = userContext.CustomerGuid;
            int? invoiceId = await toolsService.GetInvoiceNumberAsync(customerId, command.OrderNumber, cancellationToken);
            Guid? invoiceGuid = null;
            Result invoiceResult = await quickAccessService.WsDocumentGenerateCustomerAsync(
                customerGuid, 
                customerId, 
                AppConsts.PreparationConsts.INVOICE, 
                AppConsts.Databases.GlobalCustomer, 
                command.OrderNumber, 
                new string[] { 
                    command.OrderNumber, 
                    customerGuid.ToString(), 
                    invoiceId?.ToString(CultureInfo.InvariantCulture) ?? "0" 
                }, 
                AppConsts.PreparationConsts.PDF, 
                cancellationToken);
            if (invoiceResult.IsSuccess && invoiceResult.Data != null)
            {
                invoiceGuid = (Guid)invoiceResult.Data;
            }
            Guid CN23Guid = await expeditionService.GetCN23DocumentForOrderAsync(customerId, customerGuid, command.OrderNumber, cancellationToken);

            return new ReprintOrderDocumentsResult { InvoiceGuid = invoiceGuid, CN23Guid = CN23Guid };
        }

        public async Task<string> TestPrinterAsync(CancellationToken cancellationToken = default)
        {

            Document document = new Document
            {
                DocumentId = Guid.NewGuid(),
                Content = Encoding.ASCII.GetBytes(AppConsts.Templates.ZplTemplate),
                CreatedDate = DateTime.Now,
                DocumentFormatId = Guid.Parse(AppConsts.PreparationConsts.DOCUMENT_FORMAT_ID),
                DocumentTypeId = Guid.Parse(AppConsts.PreparationConsts.DOCUMENT_TYPE_ID),
                Name = AppConsts.PreparationConsts.RAFALE + " " + DateTime.Now.ToString(AppConsts.PreparationConsts.DATE_FORMAT, CultureInfo.InvariantCulture)
            };

            await crossDocumentRepository.AddAsync(document, cancellationToken: cancellationToken);

            return $"{document.DocumentId}=1";
        }

        public async Task<List<GetColisageOrdersCompositionResult>> GetColisageOrdersCompositionAsync(CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string query = string.Format(CultureInfo.InvariantCulture, CompositeFormat.Parse(PreparationQueries.SQL_ORDERCOMPOSITION_GET), customerId);
            return await repository.GetSqlQuery<GetColisageOrdersCompositionResult>(query)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<ItemListResult>> GetUndeclaredPacksAsync(CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string query = string.Format(CultureInfo.InvariantCulture, CompositeFormat.Parse(PreparationQueries.SQL_UNDECLARED_PACK_GET), customerId);
            return await repository.GetSqlQuery<ItemListResult>(query).ToListAsync(cancellationToken);
        }

        public async Task<List<GetLatestBurstsResult>> GetLatestBurstsAsync(CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string query = string.Format(CultureInfo.InvariantCulture, CompositeFormat.Parse(PreparationQueries.SQL_BURST_HISTORY_GET), customerId);
            return await repository.GetSqlQuery<GetLatestBurstsResult>(query).ToListAsync(cancellationToken);
        }

        public async Task<List<StandardListResult>> GetLatestCN23Async(CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string query = string.Format(CultureInfo.InvariantCulture, CompositeFormat.Parse(PreparationQueries.SQL_LATEST_CN23_GET), customerId);
            return await repository.GetSqlQuery<StandardListResult>(query).ToListAsync(cancellationToken);
        }

        public async Task<GetOrderPrinterDocumentsResult> GetOrderPrinterDocumentsAsync(GetOrderPrinterDocumentsQuery query, CancellationToken cancellationToken = default)
        {
            // ColisageManager.CreatePacks(orderNumber, PrinterParcelFormat, null);

            int customerId = userContext.CustomerId;
            GetOrderPrinterDocumentsResult printerDocumentResult = new GetOrderPrinterDocumentsResult();

            if (query.PrintPackDocuments == null)
            {
                string orderNature = await toolsService.GetOrderNatureForPrinterDocumentsAsync(customerId, query.OrderNumber!, cancellationToken) ?? string.Empty;
                string parameterValue = await globalCustomerService.GetParameterValueAsync(customerId, AppConsts.PreparationConsts.DOCUMENT_COLIS, cancellationToken, orderNature);
                query.PrintPackDocuments = parameterValue == "0";
            }
            if (query.PrintPackDocuments.Value)
            {
                if (!string.IsNullOrEmpty(query.PackNumbersFiltered))
                {
                    foreach (string packNumberFiltered in query.PackNumbersFiltered.Split(['|'], StringSplitOptions.RemoveEmptyEntries))
                    {
                        StandardListResult? standardListResult = await expeditionService.GetParcelIdByPackNumberAsync(customerId, packNumberFiltered, cancellationToken);
                        if (standardListResult != null) printerDocumentResult.PrinterParcelDocuments.Add(standardListResult.Label + "=1;");
                    }
                }
                else
                {
                    List<string> packNumbers = await toolsService.GetOrderPackNumbersAsync(customerId, query.OrderNumber!, cancellationToken);

                    foreach (string packNumber in packNumbers)
                    {
                        StandardListResult? standardListResult = await expeditionService.GetParcelIdByPackNumberAsync(customerId, packNumber, cancellationToken);
                        if (standardListResult != null) printerDocumentResult.PrinterParcelDocuments.Add(standardListResult.Label + "=1;");
                    }
                }
                string value = await globalCustomerService.GetParameterValueAsync(customerId, AppConsts.PreparationConsts.CARRIER_RETURN_PARCEL_FORMAT, cancellationToken);

                if (string.Equals(value, AppConsts.PreparationConsts.ZPL, StringComparison.OrdinalIgnoreCase))
                {
                    List<PackReturn> packReturns = await repository.GetQuery<PackReturn>()
                        .Where(p => p.CustomerId == customerId && p.OrderNumber == query.OrderNumber)
                        .ToListAsync(cancellationToken);

                    foreach (PackReturn? packReturn in packReturns)
                    {
                        printerDocumentResult.PrinterParcelDocuments.Add($"{packReturn.ParcelId}=1;");
                    }
                }

                var order = await repository.GetQuery<Order>()
                              .Where(o => o.CustomerId == customerId && o.OrderNumber == query.OrderNumber)
                              .Select(o => new
                              {
                                  o.DocumentPrinted,
                                  o.PackDate
                              })
                              .FirstOrDefaultAsync(cancellationToken);

                if (order?.PackDate != null && order.PackDate.Value.AddDays(30) < DateTime.Now)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ReIssueIsNotPossible, cancellationToken);
                }
                await HandleOrderDocumentsAsync(customerId, order?.DocumentPrinted, query, printerDocumentResult, cancellationToken);
            }
            await expeditionService.UpdateDocumentPrintedAsync(customerId, query.OrderNumber!, 1, cancellationToken);
            return printerDocumentResult;
        }

        private async Task HandleOrderDocumentsAsync(int customerId, short? documentPrinted, GetOrderPrinterDocumentsQuery query, GetOrderPrinterDocumentsResult printerDocumentResult, CancellationToken cancellationToken)
        {
            if (documentPrinted != 2)
            {
                IQueryable<OrderDocument> orderDocumentsQuery = repository.GetQuery<OrderDocument>()
                    .Where(doc => doc.CustomerId == customerId && doc.OrderNumber == query.OrderNumber);

                if (!query.PrintPackDocuments.GetValueOrDefault())
                {
                    orderDocumentsQuery = orderDocumentsQuery.Where(doc => doc.TemporaryPackId == null);
                }

                List<OrderDocument> orderDocuments = await orderDocumentsQuery.ToListAsync(cancellationToken);

                foreach (OrderDocument? orderdocument in orderDocuments)
                {
                    switch (orderdocument.DocumentType.ToUpperInvariant())
                    {
                        case AppConsts.PreparationConsts.GIFT_CARD:
                            if (query.AlertGiftCard)
                            {
                                string customerName = await quickAccessService.GetCustomerNameAsync(customerId, cancellationToken);
                                Dictionary<string, string> errorParams = new Dictionary<string, string>
                                    {
                                        { "[0]", customerName }
                                    };

                                throw await customExceptionService.ThrowCustomExceptionAsync(
                                    ClientErrors.GiftCardLoadRequired,
                                    errorParams,
                                    cancellationToken);

                            }
                            printerDocumentResult.PrinterDirectPcl.Add($"{orderdocument.DocumentId}=1=1;");
                            break;

                        case AppConsts.PreparationConsts.RETURN_PARCEL:
                            printerDocumentResult.PrinterParcelDocuments.Add($"{orderdocument.DocumentId}=1;");
                            break;

                        case AppConsts.PreparationConsts.RETURN_DOCUMENT:
                            string format = (await globalCustomerService
                                .GetParameterValueAsync(customerId, AppConsts.PreparationConsts.CARRIER_RETURN_PARCEL_FORMAT, cancellationToken))
                                .ToUpperInvariant();
                            if (format == AppConsts.PreparationConsts.PDF)
                            {
                                printerDocumentResult.PrinterA4Documents.Add($"{orderdocument.DocumentId}={orderdocument.Copies};");
                            }
                            break;

                        default:
                            printerDocumentResult.PrinterA4Documents.Add($"{orderdocument.DocumentId}={orderdocument.Copies};");
                            break;
                    }
                }
            }
        }

        public async Task<Result> ReprintRafaleAsync(ReprintRafaleCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            List<byte[]> documents = new List<byte[]>();
            if (await globalCustomerService.GetParameterValueAsync(customerId, AppConsts.PreparationConsts.DOCUUMENT_OUT, cancellationToken) == "1")
            {
                foreach (string str in command.ReprintRafaleList!)
                {
                    Result res = await quickAccessService.WsDocumentGetByIdAsync(new Guid(str.Split('=')[0]), customerId, cancellationToken);
                    if (res.IsSuccess && res.Data is byte[] documentContent)
                    {
                        documents.Add(documentContent);
                    }
                }
            }
            return Result.Success(documents);
        }
        public async Task<bool> IsPickingStartedAsync( int customerId, string orderNumber,CancellationToken cancellationToken = default)
        {
            var isBurstPickingStarted = await repository.GetQuery<BurstRetail>()
                .AnyAsync(b => b.CustomerId == customerId && b.OrderNumber == orderNumber, cancellationToken);

            if (isBurstPickingStarted)
                return true;

            var isBurstGlobalPicked = await repository.GetQuery<BurstGlobal>()
                .AnyAsync(b => b.CustomerId == customerId && b.OrderNumber == orderNumber, cancellationToken);

            return isBurstGlobalPicked;
        }

    }
}
