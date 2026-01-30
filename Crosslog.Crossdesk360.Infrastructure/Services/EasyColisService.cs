#region Using Directives
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.EasyColis.GetCommunication;
using Crosslog.Crossdesk360.Application.Features.EasyColis.GetLastestPackForCustomer;
using Crosslog.Crossdesk360.Application.Features.EasyColis.GetTrucksForCustomer;
using Crosslog.Crossdesk360.Application.Features.Order.GetDocumentById;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Mapsy;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Text;
using static Crosslog.Crossdesk360.Domain.Shared.AppConsts;
#endregion

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class EasyColisService(IGlobalCustomerRepository repository,
        IGlobalCustomerService globalCustomerService,
        ICustomExceptionService customExceptionService,
        IQuickAccessService quickAccessService,
        IWsShipmentService wsShipmentService,
        IOrderService orderService,
        IPrinterService printerService,
        IMailService mailService,
        IFileService fileService,
        IUserContext userContext) : IEasyColisService
    {
        public async Task<IEnumerable<GetLatestPackForCustomerResult>> GetLatestPackForCustomerAsync(bool getAlsoTheReverseCarriers, CancellationToken ctx = default)
        {
            //int authenticationUserId = 0;
            int customerId = userContext.CustomerId;
            //List<string> roles = userContext.UserRoles;

            // we need to verify commented code     
            //if (/*WebTools.Environment.DataContextMode == EnumDataContextMode.User && */ !roles.Contains(AppConsts.Roles.EasyInjectManager))
            //{
            //    UserInfoResult? userInfo = await globalCustomerService.GetCurrentUserAsync(ctx);
            //    if (userInfo != null) authenticationUserId = userInfo.AuthenticationUserId;
            //}


            string sqlQuery = string.Format(null, CompositeFormat.Parse(EasyColisQueries.SQL_PACK_LATEST_GET),
                //authenticationUserId > 0 ? " AND `order`.AuthenticationUserId = @AuthenticationUserId" : "", 
                !getAlsoTheReverseCarriers ? " and carrier.IsReverse = 0 " : string.Empty);

            return await repository.GetSqlQuery<GetLatestPackForCustomerResult>(sqlQuery,
                new MySqlParameter("CustomerId", customerId)).AsNoTracking().ToListAsync(ctx);
        }

        public async Task<GetCommunicationResult> GetCommunicationAsync(CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            List<EasyColisCommunication> communicationData = await repository.GetQuery<EasyColisCommunication>()
                .Where(x => x.Type == 1 || x.Type == 2)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            List<DropdownResult> messages = communicationData
                                           .Where(x => x.Type == 2)
                                           .OrderByDescending(x => x.CreatedDate)
                                           .Take(3)
                                           .Select(x => new DropdownResult
                                           {
                                               Value = x.CreatedDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                                               Label = x.Text
                                           }).ToList();

            List<DropdownResult> alerts = communicationData
                                           .Where(x => x.Type == 1)
                                           .OrderBy(x => x.CreatedDate)
                                           .Select(x => new DropdownResult
                                           {
                                               Value = x.CreatedDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                                               Label = x.Text
                                           })
                                           .ToList();

            var orderStates = await repository.GetQuery<Order>()
                              .Where(x => new[] { "101", "102" }.Contains(x.StateCode) && x.CustomerId == customerId)
                              .Select(x => new { x.OrderId, x.StateCode })
                              .ToListAsync(cancellationToken);

            int incidentCounts = await repository.GetQuery<Claim>()
                            .Where(x => x.CustomerId == customerId && new[] { 0, 1, 2 }.Contains(x.StateCode))
                            .Select(x => x.ClaimId)
                            .CountAsync(cancellationToken);

            return new GetCommunicationResult
            {
                Messages = messages,
                Alerts = alerts,
                StateOrderTotal = orderStates.Count(x => x.StateCode == "101").ToString(CultureInfo.InvariantCulture),
                StateDispatchTotal = orderStates.Count(x => x.StateCode == "102").ToString(CultureInfo.InvariantCulture),
                IncidentsTotal = incidentCounts.ToString(CultureInfo.InvariantCulture)
            };
        }

        public async Task<List<TruckResult>> GetTruckForCustomerAsync(GetTrucksForCustomerQuery request, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            int warehouseId = await repository.GetQuery<Customer>()
                        .AsNoTracking()
                        .Where(x => x.CustomerId == customerId)
                        .Select(x => x.WarehouseId)
                        .FirstOrDefaultAsync(cancellationToken);
            List<Truck> trucks = await repository.GetQuery<Truck>()
                        .AsNoTracking()
                        .Where(x => x.WarehouseId == warehouseId)
                        .OrderByDescending(x => x.CreatedDate)
                        .Take(request.Limit)
                        .ToListAsync(cancellationToken);

            return trucks.AdaptTo<List<TruckResult>>();
        }

        public async Task<byte[]?> ExportTrackingAsync(int truckId, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            bool exportTracking = await globalCustomerService.GetParameterValueAsync(customerId, AppConsts.EasyColisConsts.EXPORT_TRACKING, cancellationToken) == "1";

            if (exportTracking)
            {

                SqlBuilder builder = EasyColisQueries.GetExportTrackingSQL(truckId);

                List<DropdownResult> trackingData = await repository.GetSqlQuery<DropdownResult>(builder.ToSql(),
                                builder.GetMySqlParams())
                                .ToListAsync(cancellationToken);

                StringBuilder fileContentBuilder = new StringBuilder();
                fileContentBuilder.AppendLine("\"NumeroColis\",\"ReferenceExpedition\"");
                foreach (DropdownResult data in trackingData)
                {
                    fileContentBuilder.AppendLine(CultureInfo.InvariantCulture, $"\"{data.Value}\",\"{data.Label}\"");
                }

                UTF8Encoding encoding = new System.Text.UTF8Encoding(true); // with BOM
                byte[] csvBytes = encoding.GetBytes(fileContentBuilder.ToString());
                return csvBytes;
            }

            return null;
        }

        public async Task<Result> PrintTruckDocumentsAsync(int truckId, CancellationToken cancellationToken)
        {
            string printerName = userContext.PrinterDocumentName;
            string[] documentIds = await DeclareTruckAsync(truckId,
                string.Empty,
                string.Empty,
                printerName,
                cancellationToken);

            bool documentOut = await globalCustomerService.GetParameterValueAsync(userContext.CustomerId,
                PreparationConsts.DOCUUMENT_OUT, cancellationToken) == "1";

            if (documentOut)
            {
                List<byte[]> documents = new List<byte[]>();

                foreach (string str in documentIds)
                {
                    Result result = await orderService.GetDocumentByIdAsync(new GetDocumentByIdQuery
                    {
                        DocumentId = str.Split('=')[0]
                    }, cancellationToken);

                    if (result.IsSuccess && result.Data != null)
                    {
                        byte[]? document = result.Data as byte[];
                        documents.Add(document!);
                    }
                }
                if (documents.Count > 0)
                {
                    byte[] pdf = fileService.CancatAndAddByteContent(documents);
                    return Result.Success(pdf, EasyColisConsts.DOWNLOAD_PDF);
                }
                else
                {
                    return Result.Success(null, EasyColisConsts.DOWNLOAD_PDF);
                }

            }
            else
            {
                string documentExpedition = await globalCustomerService.GetParameterValueAsync(userContext.CustomerId,
                                         PreparationConsts.DOCUMENT_EXPEDITION, cancellationToken);
                for (int i = 0; i < documentIds.Length; i++)
                {
                    documentIds[i] += "=" + documentExpedition + ";";
                }

                return Result.Success(documentIds.Length > 0 ? string.Concat(documentIds) : null, EasyColisConsts.PRINT_A4);
            }

        }

        public async Task<string[]> DeclareTruckAsync(int truckId, string licensePlate, string sealNumber, string printerName, CancellationToken cancellationToken)
        {
            try
            {
                Truck? truck = await repository.GetByIdAsync<Truck>(truckId);
                if (truck == null)
                {
                    Dictionary<string, string> errorParams = new Dictionary<string, string>
                            {
                                { "{truckId}", truckId.ToString(CultureInfo.InvariantCulture) }
                            };
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TruckDoNotExists, errorParams, cancellationToken);
                }

                Carrier? carrier = await repository.GetQuery<Carrier>()
                              .Where(x => x.CollectName == truck!.CollectName)
                              .FirstOrDefaultAsync(cancellationToken);

                if (carrier == null)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.CollectionCodeNotFound, cancellationToken);
                }

                if (truck!.State != 2)
                {
                    if (isTruckDeclarationInProgress(truck))
                    {
                        Dictionary<string, string> errorParams = new Dictionary<string, string>
                            {
                                { "{truckId}", truckId.ToString(CultureInfo.InvariantCulture) },
                                { "{declaredDate}", truck.DeclaredDate?.ToString(CultureInfo.InvariantCulture) ?? string.Empty }
                            };
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.DeclarationReqAlreadyReg, errorParams, cancellationToken);
                    }

                    truck.DeclaredDate = DateTime.Now;
                    truck.State = 1;
                    await repository.UpdateAsync<Truck>(truck, cancellationToken: cancellationToken);

                    Dictionary<string, List<string>>? dicoPackNumbers = await GetPacksToBeDeclaredAsync(truckId, cancellationToken);

                    if (dicoPackNumbers?.Count > 0)
                    {
                        await CreateTruckRetailsAsync(truckId, dicoPackNumbers, cancellationToken);
                        await DeclarePacksinShipmentAsync(truck.TruckId, truck.CollectName, carrier!.CarrierPlateformId, dicoPackNumbers, cancellationToken);
                    }

                    await DeclarePacksAsync(truck.TruckId, cancellationToken);

                    truck.State = 2;

                    if (!String.IsNullOrEmpty(licensePlate))
                    {
                        truck.LicencePlate = licensePlate;
                        truck.SealNumber = sealNumber;
                    }

                    await repository.UpdateAsync<Truck>(truck, cancellationToken: cancellationToken);
                }

                List<string> documentsIds = new List<string>();
                if (!String.IsNullOrEmpty(truck.DocumentId))
                {
                    documentsIds.Add(truck.DocumentId);
                }

                documentsIds.AddRange(await GetTruckDocumentIdsAsync(truckId, cancellationToken));

                PrinterAddressResult? printer = await printerService.GetPrinterByNameAsync(printerName, cancellationToken);

                if (!string.IsNullOrEmpty(printer?.Url))
                {
                    try
                    {
                        ShipmentResult? credentials = await quickAccessService.GetShipmentCredentialsAsync(userContext.CustomerId, cancellationToken);
                        string userName = credentials?.Username ?? string.Empty;
                        string password = credentials?.Password ?? string.Empty;
                        string baseUrl = printer.Url + "/CrossDocument.asmx";
                        foreach (string docId in documentsIds)
                        {
                            await orderService.CallPrintDocumentByIdAsync(baseUrl, printerName, 1, Guid.Parse(docId), 1, userName, password);
                        }
                    }
                    catch (Exception ex)
                    {
                        await mailService.SendEmailAsync(new MailRequest
                        {
                            ToEmails = [EasyColisConsts.SENDER_MAIL],
                            Subject = $"Erreur Crossdesk déclaration colis Truck : {truckId}",
                            Body = ex.Message + "\r\n\r\n" + ex.StackTrace
                        });
                    }
                }

                return documentsIds.ToArray();
            }
            catch (Exception ex)
            {
                await mailService.SendEmailAsync(new MailRequest
                {
                    ToEmails = [EasyColisConsts.SENDER_MAIL],
                    Subject = $"Erreur Crossdesk déclaration colis Truck : {truckId}",
                    Body = ex.Message + "\r\n\r\n" + ex.StackTrace
                });

                throw;
            }
        }

        private async Task<List<string>> GetTruckDocumentIdsAsync(int truckId, CancellationToken cancellationToken)
        {
            List<string> truckDocIds = await repository.GetQuery<TruckRetail>()
                            .Where(x => x.TruckId == truckId && !string.IsNullOrEmpty(x.DocumentId))
                            .Select(x => x.DocumentId ?? string.Empty)
                            .ToListAsync(cancellationToken);

            return truckDocIds;
        }

        private async Task DeclarePacksAsync(int truckId, CancellationToken cancellationToken)
        {
            bool saveChanges = false;
            List<Pack> packs = await repository.GetQuery<Pack>()
                        .Where(x => x.TruckId == truckId && x.ParcelBarCode != null)
                       .ToListAsync(cancellationToken);
            if (packs.Count > 0)
            {
                saveChanges = true;
                foreach (Pack pack in packs)
                {
                    pack.ParcelBarCode = null;
                    pack.DeclaredDate = DateTime.Now;
                }

                await repository.UpdateRangeAsync(packs, false, cancellationToken);
            }

            List<Pack> packsOnMaster = await (from pack in repository.GetQuery<Pack>()
                                              join masterPack in repository.GetQuery<MasterPack>()
                                                  on pack.MasterPackId equals masterPack.MasterPackId
                                              join truck in repository.GetQuery<Truck>()
                                                  on masterPack.TruckId equals truck.TruckId
                                              where truck.TruckId == truckId
                                                    && pack.ParcelBarCode != null
                                              select pack).ToListAsync(cancellationToken);

            if (packsOnMaster.Count > 0)
            {
                saveChanges = true;
                foreach (Pack pack in packsOnMaster)
                {
                    pack.ParcelBarCode = null;
                    pack.DeclaredDate = DateTime.Now;
                }

                await repository.UpdateRangeAsync(packsOnMaster, false, cancellationToken);
            }

            if (saveChanges)
            {
                await repository.SaveChangesAsync(cancellationToken);
            }
        }

        private async Task DeclarePacksinShipmentAsync(int truckId, string collectName, string carrierPlateformId, Dictionary<string, List<string>> dicoPackNumbers, CancellationToken cancellationToken)
        {
            int[] customerIds = dicoPackNumbers.Select(x => int.Parse(x.Key, CultureInfo.InvariantCulture)).ToArray();

            List<TruckRetail> truckRetailDocs = await repository.GetQuery<TruckRetail>()
                                  .Where(x => x.TruckRetailId == truckId
                                  && string.IsNullOrEmpty(x.DocumentId)
                                  && customerIds.Contains(x.CustomerId))
                                  .ToListAsync(cancellationToken);

            List<ShipmentResult> shipmentCredentials = await quickAccessService
                                    .GetShipmentCredentialsByCustomerIdsAsync(truckRetailDocs.Select(x => x.CustomerId).ToArray(),
                                    cancellationToken);

            string? masterPackCode = await repository.GetQuery<MasterPack>()
                                 .Where(x => x.TruckId == truckId)
                                 .Select(x => x.Code)
                                 .FirstOrDefaultAsync(cancellationToken);

            bool saveChanges = false;

            foreach (KeyValuePair<string, List<string>> keyValue in dicoPackNumbers)
            {
                TruckRetail? truckRetail = truckRetailDocs.Find(x => x.CustomerId == int.Parse(keyValue.Key, CultureInfo.InvariantCulture));
                if (truckRetail != null && string.IsNullOrEmpty(truckRetail.DocumentId))
                {
                    ShipmentResult? credentials = shipmentCredentials.Find(x => x.CustomerId == int.Parse(keyValue.Key, CultureInfo.InvariantCulture));
                    Result result = await wsShipmentService.DeclarePacksAsync(new DeclarePacksSoapRequest
                    {
                        UserName = credentials?.Username ?? string.Empty,
                        Password = credentials?.Password ?? string.Empty,
                        CollectName = collectName,
                        CarrierId = carrierPlateformId,
                        PacksNumbers = keyValue.Value.ToArray(),
                        ExpeditionNumber = masterPackCode ?? string.Empty
                    });

                    if (result.IsSuccess && result.Data != null && result.Data is PackageDeclarationResult packageDeclaration)
                    {
                        truckRetail.DocumentId = packageDeclaration.DocumentId.ToString();
                        saveChanges = true;
                        await repository.UpdateAsync<TruckRetail>(truckRetail, false, cancellationToken);
                    }
                }
            }

            if (saveChanges)
            {
                await repository.SaveChangesAsync(cancellationToken);
            }
        }

        private async Task<Dictionary<string, List<string>>?> GetPacksToBeDeclaredAsync(int truckId, CancellationToken cancellationToken)
        {
            List<DropdownResult> packNumbers = [];

            List<DropdownResult> packs = await repository.GetQuery<Pack>()
                                   .Where(x => x.TruckId == truckId)
                                   .Select(x => new DropdownResult
                                   {
                                       Value = x.CustomerId.ToString(CultureInfo.InvariantCulture),
                                       Label = x.PackNumber
                                   }).ToListAsync(cancellationToken);

            SqlBuilder sqlBuilder = EasyColisQueries.GetPackNumberOnMasterPackInTruckSQL(truckId);

            List<DropdownResult> masterPacks = await repository.GetSqlQuery<DropdownResult>(sqlBuilder.ToSql(), sqlBuilder.GetMySqlParams())
                               .ToListAsync(cancellationToken);


            if (packs.Count > 0) packNumbers.AddRange(packs);
            if (masterPacks.Count > 0) packNumbers.AddRange(masterPacks);

            if (packNumbers.Count == 0) return null;

            Dictionary<string, List<string>> dicoPackNumbers = packNumbers
                                                                .GroupBy(x => x.Value)
                                                                .ToDictionary(
                                                                    group => group.Key,
                                                                    group => group.Select(g => g.Label).ToList()
                                                                );

            return dicoPackNumbers;
        }

        private async Task CreateTruckRetailsAsync(int truckId, Dictionary<string, List<string>> dicoPackNumbers, CancellationToken cancellationToken)
        {
            List<TruckRetail> truckRetails = [];

            foreach (KeyValuePair<string, List<string>> keyValue in dicoPackNumbers)
            {
                truckRetails.Add(new TruckRetail
                {
                    TruckId = truckId,
                    CustomerId = int.Parse(keyValue.Key, CultureInfo.InvariantCulture),
                    PackCount = keyValue.Value.Count
                });
            }

            if (truckRetails.Count > 0) await repository.AddRangeAsync(truckRetails, cancellationToken: cancellationToken);
        }

        private static bool isTruckDeclarationInProgress(Truck truck)
        {
            return truck.DeclaredDate.HasValue && truck.DeclaredDate.Value.AddMinutes(10) > DateTime.Now;
        }
    }
}
