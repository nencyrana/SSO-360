#region Using Directives
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.Chargement.IdentifiantTextChanged;
using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.X9;
using System.Globalization;
using System.Text;
using System.Threading;
using static Crosslog.Crossdesk360.Domain.RequestModels.RepartitionRequests;
using static Crosslog.Crossdesk360.Domain.Results.PreparationResult;
#endregion

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class RepartitionService(IGlobalCustomerRepository repository,
            IToolsService toolsService,
            IGlobalCustomerService globalCustomerService,
            IPrinterService printerService,
            IOrderService orderService,
            IQuickAccessService quickAccessService,
            IMailService mailService,
            ICustomExceptionService customExceptionService) : IRepartitionService
    {
        public async Task<string> CreateAutomaticTruckAsync(CreateAutomaticTruckRequest request, CancellationToken cancellationToken = default)
        {
            return await repository.ExecuteInTransactionAsync<string>(async () =>
            {
                CarrierInternalHub? carrierinternalhub = await repository.GetQuery<CarrierInternalHub>()
                .Where(x => x.WarehouseId == request.WarehouseId && x.CollectName == request.CollectName)
                .FirstOrDefaultAsync(cancellationToken);
                if (carrierinternalhub == null)
                {
                    int masterPackId = await CreateMasterPackAsync(request.WarehouseId, request.CollectName, string.Empty,true,cancellationToken);
                    int truckId = await CreateTruckDBAsync(request.WarehouseId, request.CollectName, 1, cancellationToken);

                    List<int> customersId = await toolsService.GetCustomersIdOfWarehouseAsync(request.WarehouseId, false, null, cancellationToken);
                    bool havePack = false;
                    foreach (int customerId in customersId.Where(customerId => request.CustomerIdFiltered == 0 || request.CustomerIdFiltered == customerId))
                    {
                        List<string>? parcelsBarCode;
                        if (!string.IsNullOrEmpty(request.Brand))
                        {
                            parcelsBarCode = await GetPacksOrphelinAsync(customerId, request.CollectName, request.Brand, cancellationToken);
                        }
                        else
                        {
                            parcelsBarCode = await GetPacksOrphelinAsync(customerId, request.CollectName, cancellationToken);
                        }

                        if (parcelsBarCode?.Count > 0)
                        {
                            havePack = true;
                            await UpdateMasterPackTrackingAsync(customerId, parcelsBarCode, masterPackId, request.Login, cancellationToken);
                        }
                    }
                    if (!havePack)
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.CreatingTruckNotPossible, cancellationToken);

                    await UpdateTruckMasterPackAsync(masterPackId, truckId, cancellationToken);

                    if (!string.IsNullOrEmpty(request.PrinterUrl))
                    {
                        await printerService.SortAsync(request.PrinterUrl, request.PrinterName, truckId.ToString(AppConsts.PreparationConsts.TRUCK_ID_STRING_FORMAT, CultureInfo.InvariantCulture), "C:" + request.CollectName, string.Empty);
                    }

                    return truckId.ToString(AppConsts.PreparationConsts.TRUCK_ID_STRING_FORMAT, CultureInfo.InvariantCulture);
                }
                else
                {
                    await UpdateOrphelinOrderStateAsync(request, cancellationToken);
                }
                return string.Empty;
            }, cancellationToken);
        }

        public async Task<int> UpdateTruckAsync(int warehouseId, int truckId, string identifiant,CancellationToken cancellationToken = default)
        {
            var login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            if (await GetTruckStateAsync(truckId,cancellationToken) > 0)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TruckLockedNoMoreParcelsAllowed,cancellationToken);

            string collectName = await GetTruckCollectNameAsync(truckId,cancellationToken);
            int packageType = await GetPackageTypeAsync(collectName, cancellationToken);
            if (packageType == 1)
            {
                string? collectPack = await GetCollectNameFromDBAsync(identifiant,cancellationToken);
                if (!string.Equals(collectPack, collectName))
                {
                    var errorParams = new Dictionary<string, string>
                    {
                        { "[expected]", collectName },
                        { "[actual]", collectPack }
                    };
                    throw await customExceptionService.ThrowCustomExceptionAsync(
                        ClientErrors.ParcelAssignedToDifferentCollectPoint,
                        errorParams,
                        cancellationToken
                    );

                }
                GetOrderNumberResult? orderNumbers = await GetOrderNumberAsync(identifiant, cancellationToken);
                if (!await AllProductOrderHaveParcelAsync(orderNumbers!.CustomerId, orderNumbers.OrderNumber,cancellationToken))
                {
                    var errorParams = new Dictionary<string, string>
                    {
                        { "{orderNumber}", orderNumbers.OrderNumber }
                    };

                    throw await customExceptionService.ThrowCustomExceptionAsync(
                        ClientErrors.OrderProductsNotLabeled,
                        errorParams,
                        cancellationToken
                    );

                }

                if (!await AllProductOrderCrossdockHaveParcelAsync(orderNumbers.CustomerId, orderNumbers.OrderNumber,cancellationToken))
                {
                    var errorParams = new Dictionary<string, string>
                    {
                        { "{orderNumber}", orderNumbers.OrderNumber }
                    };

                    throw await customExceptionService.ThrowCustomExceptionAsync(
                        ClientErrors.CrossdockOrderProductsNotLabeled,
                        errorParams,
                        cancellationToken
                    );

                }
                await UpdateTruckPackAsync(identifiant, truckId, login,false,cancellationToken);
            }
            else
            {
                var masterPack = await GetMasterPackNotDeclaredAsync(warehouseId, identifiant, string.Empty, string.Empty,cancellationToken);
                if (masterPack.Count == 0)
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PalletNotInUndeclaredList,cancellationToken);
                
                string collectPack = await GetCollectNameMasterPackOnlyAsync(int.Parse(identifiant,CultureInfo.InvariantCulture),cancellationToken);
                if (!string.Equals(collectPack, collectName))
                {
                    var errorParams = new Dictionary<string, string>
                    {
                        { "{expected}", collectName },
                        { "{actual}", collectPack }
                    };

                    throw await customExceptionService.ThrowCustomExceptionAsync(
                        ClientErrors.PalletAssignedToDifferentCollectPoint,
                        errorParams,
                        cancellationToken
                    );

                }
                List<GetOrderNumberResult> orderNumbers = await GetOrderNumbersAsync(int.Parse(identifiant, CultureInfo.InvariantCulture), cancellationToken);
                foreach (GetOrderNumberResult orderNumber in orderNumbers)
                {
                    if (!await AllProductOrderHaveParcelAsync(orderNumber.CustomerId, orderNumber.OrderNumber, cancellationToken))
                    {
                        var errorParams = new Dictionary<string, string>
                        {
                            { "{orderNumber}", orderNumber.OrderNumber }
                        };

                        throw await customExceptionService.ThrowCustomExceptionAsync(
                            ClientErrors.OrderProductsNotLabeledOrNotExited,
                            errorParams,
                            cancellationToken
                        );

                    }
                }
                await UpdateTruckMasterPackAsync(int.Parse(identifiant, CultureInfo.InvariantCulture), truckId, cancellationToken);
            }
            await repository.SaveChangesAsync(cancellationToken);
            return await GetMasterPackCountAsync(warehouseId, collectName, cancellationToken);
        }

        public async Task<string?> GetCollectNameFromDBAsync(string parcelBarCode, CancellationToken cancellationToken = default)
        {
            return await repository.GetSqlQuery<string?>(
                                    TriColisQueries.SQL_COLLECT_NAME_BY_TRACKING_GET,
                                    new MySqlParameter("ParcelBarCode", parcelBarCode)).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<int> GetMasterPackCountAsync(int warehouseId, string collectName, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<MasterPack>()
                .Where(mp => mp.WarehouseId == warehouseId &&
                             mp.CollectName == collectName &&
                             mp.TruckId == null)
                .CountAsync(cancellationToken);
        }

        public async Task<string> CreateTruckAsync(int warehouseId, string collectName,string printerName, CancellationToken cancellationToken)
        {
            int truckId = await CreateTruckDBAsync(warehouseId, collectName, 0, cancellationToken);
            string printerParcelUrl = (await printerService.GetPrinterByNameAsync(printerName, cancellationToken))?.Url ?? string.Empty;
            if (!String.IsNullOrEmpty(printerParcelUrl))
            {
                await printerService.SortAsync(printerParcelUrl, printerName, truckId.ToString("0000000",CultureInfo.InvariantCulture), "C:" + collectName, "");
            }
            return truckId.ToString("0000000",CultureInfo.InvariantCulture);
        }

        public async Task<int> CreateMasterPackAsync(int warehouseId, string collectName, string pickupPointNumber, bool isVirtual, CancellationToken cancellationToken)
        {
            MasterPack masterPack = new MasterPack
            {
                CollectName = collectName,
                TrackingNumber = string.Empty,
                CreatedDate = DateTime.Now,
                WarehouseId = warehouseId,
                PickupPointNumber = pickupPointNumber,
                IsVirtual = isVirtual ? 1 : 0,
            };
            await repository.AddAsync(masterPack, cancellationToken: cancellationToken);
            return masterPack.MasterPackId;
        }

        public async Task<List<string>> DeclareTruckAsync(DeclareTruckRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                Truck? truck = await repository.GetQuery<Truck>()
                    .FirstOrDefaultAsync(t => t.TruckId == request.TruckId, cancellationToken);

                if (truck == null)
                {
                    Dictionary<string, string> errorParams = new Dictionary<string, string>
                            {
                                { "{truckId}", request!.TruckId.ToString(CultureInfo.InvariantCulture) }
                            };
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TruckDoNotExists, errorParams, cancellationToken);
                }

                Carrier? carrier = await repository.GetQuery<Carrier>()
                    .FirstOrDefaultAsync(c => c.CollectName == truck!.CollectName, cancellationToken);

                if (carrier == null || string.IsNullOrEmpty(carrier.CarrierPlateformId))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.CollectionCodeNotFound, cancellationToken);
                }
                if (truck.State != 2)
                {
                    if (truck!.DeclaredDate.HasValue && truck.DeclaredDate.Value.AddMinutes(10) > DateTime.Now)
                    {
                        Dictionary<string, string> errorParams = new Dictionary<string, string>
                            {
                                { "{truckId}", truck.TruckId.ToString(CultureInfo.InvariantCulture) },
                                { "{declaredDate}", truck.DeclaredDate?.ToString(CultureInfo.InvariantCulture) ?? string.Empty }
                            };
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.DeclarationReqAlreadyReg, errorParams, cancellationToken);
                    }

                    truck.DeclaredDate = DateTime.Now;
                    truck.State = 1;
                    await repository.UpdateAsync(truck, cancellationToken: cancellationToken);

                    Dictionary<string, List<string>> dicoPackNumbers = await GetPacksToBeDeclaredAsync(request.TruckId, cancellationToken);

                    await CreateTruckRetailAsync(truck.TruckId, dicoPackNumbers, cancellationToken);

                    await DeclarePacksinShippementAsync(truck, carrier!, dicoPackNumbers, cancellationToken);
                    await repository.ExecuteInTransactionAsync(async () =>
                    {
                        await DeclarePacksAsync(request.TruckId, cancellationToken);
                    }, cancellationToken);
                    truck.State = 2;

                    if (!String.IsNullOrEmpty(request.LicensePlate))
                    {
                        truck.LicencePlate = request.LicensePlate;
                        truck.SealNumber = request.SealNumber;
                    }
                    await repository.UpdateAsync(truck, cancellationToken: cancellationToken);
                }
                List<string> documentsId = new List<string>();
                if (!String.IsNullOrEmpty(truck.DocumentId))
                {
                    documentsId.Add(truck.DocumentId);
                }
                documentsId.AddRange(await GetTruckDocumentsAsync(request.TruckId, cancellationToken));

                if (!string.IsNullOrEmpty(request.PrinterUrl))
                {
                    try
                    {
                        ShipmentResult? credentials = await quickAccessService.GetShipmentCredentialsAsync(request.CustomerId, cancellationToken);
                        string username = credentials?.Username ?? string.Empty;
                        string password = credentials?.Password ?? string.Empty;
                        string baseUrl = request.PrinterUrl + "/CrossDocument.asmx";
                        foreach (string? documentId in documentsId.Where(documentId => !String.IsNullOrEmpty(documentId)))
                        {
                            await orderService.CallPrintDocumentByIdAsync(baseUrl, request.PrinterName, 1, new Guid(documentId), 1, username, password);
                        }
                    }
                    catch (Exception ex)
                    {
                        MailRequest mailRequest = new MailRequest
                        {
                            SenderEmail = AppConsts.PreparationConsts.SENDER_EMAIL,
                            ToEmails = new List<string> { AppConsts.PreparationConsts.RECEIVER_EMAIL },
                            Subject = $"Erreur d'impression déclaration colis Truck : {request.TruckId}",
                            Body = $"{ex.Message}\r\n\r\n{ex.StackTrace}",
                        };

                        await mailService.SendEmailAsync(mailRequest);
                    }
                }

                return documentsId;
            }
            catch (Exception ex)
            {
                MailRequest mailRequest = new MailRequest
                {
                    SenderEmail = AppConsts.PreparationConsts.SENDER_EMAIL,
                    ToEmails = new List<string> { AppConsts.PreparationConsts.RECEIVER_EMAIL },
                    Subject = $"Erreur Crossdesk déclaration colis Truck : {request.TruckId}",
                    Body = $"{ex.Message}\r\n\r\n{ex.StackTrace}",
                };

                await mailService.SendEmailAsync(mailRequest);
                throw;
            }
        }

        private async Task<int> GetTruckStateAsync(int truckId, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<Truck>()
                .Where(t => t.TruckId == truckId)
                .Select(t => t.State)
                .FirstOrDefaultAsync(cancellationToken);
        }
        
        private async Task<string> GetTruckCollectNameAsync(int truckId, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<Truck>()
                .Where(t => t.TruckId == truckId)
                .Select(t => t.CollectName)
                .FirstOrDefaultAsync(cancellationToken)
                ?? string.Empty;
        }
        
        private async Task<int> GetPackageTypeAsync(string collectName, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<Carrier>()
                .Where(c => c.CollectName == collectName)
                .Select(c => c.PackageType)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task<GetOrderNumberResult> GetOrderNumberAsync(string parcelBarCode, CancellationToken cancellationToken = default)
        {
            var result = await repository.GetQuery<Pack>()
                .Where(p => p.ParcelBarCode == parcelBarCode)
                .Select(p => new GetOrderNumberResult
                {
                    CustomerId = p.CustomerId,
                    OrderNumber = p.OrderNumber
                })
                .FirstOrDefaultAsync(cancellationToken);
            return result;
        }


        private async Task<List<GetOrderNumberResult>> GetOrderNumbersAsync(int masterPackId,
                CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<Pack>()
                .Where(p => p.MasterPackId == masterPackId)
                .Select(p => new GetOrderNumberResult
                {
                    CustomerId = p.CustomerId,
                    OrderNumber = p.OrderNumber
                })
                .ToListAsync(cancellationToken);
        }


        private async Task UpdateTruckPackAsync(string parcelBarCode, int truckId, string login, bool saveChanges = true, CancellationToken cancellationToken = default)
        {
            var pack = await repository.GetQuery<Pack>()
                .FirstOrDefaultAsync(p => p.ParcelBarCode == parcelBarCode, cancellationToken);

            if (pack == null)
            {
                var errorParams = new Dictionary<string, string>
                {
                    { "{barcode}", parcelBarCode }
                };

                throw await customExceptionService.ThrowCustomExceptionAsync(
                    ClientErrors.PackWithBarcodeNotFound,
                    errorParams,
                    cancellationToken
                );
            }
            pack.TruckId = truckId;
            pack.SortingLogin = login;
            pack.SortingTime = DateTime.Now; 
            pack.MasterPackId = null;

            await repository.UpdateAsync(pack,saveChanges,cancellationToken);
        }
        
        private async Task<string> GetCollectNameMasterPackOnlyAsync(int masterPackId, CancellationToken cancellationToken = default)
        {
            var collectName = await repository.GetQuery<MasterPack>()
                .Where(mp => mp.MasterPackId == masterPackId)
                .Select(mp => mp.CollectName)
                .FirstOrDefaultAsync(cancellationToken);

            return collectName ?? string.Empty;
        }
        
        private async Task<bool> AllProductOrderHaveParcelAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
        {
            string? result = await repository.GetSqlQuery<string>(RepartitionQueries.SQL_ALL_PRODUCT_ORDER_HAVE_PARCEL_GET,
                new MySqlParameter("CustomerId", customerId),
                new MySqlParameter("OrderNumber", orderNumber))
                .FirstOrDefaultAsync(cancellationToken);
            return string.IsNullOrEmpty(result);
        }
        
        private async Task<bool> AllProductOrderCrossdockHaveParcelAsync(int customerId, string orderNumber,CancellationToken cancellationToken = default)
        {
            string? result = await repository.GetSqlQuery<string>(RepartitionQueries.SQL_ALL_PRODUCT_ORDER_CROSSDOCK_HAVE_PARCEL_GET,
                new MySqlParameter("CustomerId", customerId),
                new MySqlParameter("OrderNumber", orderNumber)).FirstOrDefaultAsync(cancellationToken);

            return string.IsNullOrEmpty(result);
        }
        
        private async Task<List<MasterPackResult>> GetMasterPackNotDeclaredAsync(int warehouseId, string masterPackId, string orderNumber, string packNumber,CancellationToken cancellationToken = default)
        {
            StringBuilder where = new StringBuilder();
            if (!string.IsNullOrEmpty(masterPackId))
            {
                where.Append(" and masterpack.MasterPackId = params.pMasterPackId ");
            }
            if (!string.IsNullOrEmpty(orderNumber))
            {
                where.Append(" and Pack.OrderNumber = params.pOrderNumber ");
            }
            if (!string.IsNullOrEmpty(packNumber))
            {
                where.Append(" and (Pack.PackNumber = params.pPackNumber or Pack.ParcelBarCode = params.pPackNumber) ");
            }
            var result = await repository.GetSqlQuery<MasterPackResult>(string.Format(RepartitionQueries.SQL_MASTERPACK_NOT_DECLARED_GET, where.ToString()),
                new MySqlParameter("WarehouseId", warehouseId),
                new MySqlParameter("MasterPackId", masterPackId),
                new MySqlParameter("OrderNumber", orderNumber),
                new MySqlParameter("PackNumber", packNumber))
                .ToListAsync(cancellationToken);

            return result.GroupBy(x => new { x.MasterPackId, x.CollectName, x.CreatedDate, x.MaxSortingTime },
                   (key, packs) => new MasterPackResult
                   {
                       MasterPackId = key.MasterPackId,
                       CollectName = key.CollectName,
                       CreatedDate = key.CreatedDate,
                       MaxSortingTime = key.MaxSortingTime,
                       CustomerGroupName = string.Join(", ", packs.Select(x => x.CustomerGroupName).Where(x => !string.IsNullOrEmpty(x)).Distinct().OrderBy(x => x)),
                       PackEntities = packs.GroupBy(y => new
                       {
                           y.CustomerCode,
                           y.PackNumber,
                           y.ParcelBarCode,
                           y.OrderNumber,
                           y.SortingTime,
                       },
                        (zKey, values) => new FinishParcelingResult
                        {
                            CustomerCode = zKey.CustomerCode,
                            PackNumber = zKey.PackNumber,
                            ParcelBarCode = zKey.ParcelBarCode,
                            OrderNumber = zKey.OrderNumber,
                            SortingTime = zKey.SortingTime,
                            CustomerGroupName = string.Join(", ", values.Select(w => w.CustomerGroupName).Distinct().OrderBy(w => w))
                        }).ToList()
                   }).ToList(); ;
        }
        
        private async Task UpdateOrphelinOrderStateAsync(CreateAutomaticTruckRequest request, CancellationToken cancellationToken = default)
        {
            List<int> customersIds = await toolsService.GetCustomersIdOfWarehouseAsync(request.WarehouseId, false, cancellationToken: cancellationToken);

            foreach (int customerId in customersIds)
            {
                List<string>? parcelsBarCode;

                if (!string.IsNullOrEmpty(request.Brand))
                {
                    parcelsBarCode = await GetPacksOrphelinAsync(customerId, request.CollectName, request.Brand, cancellationToken);
                }
                else
                {
                    parcelsBarCode = await GetPacksOrphelinAsync(customerId, request.CollectName, cancellationToken);
                }
                if (parcelsBarCode != null)
                {
                    var packs = await repository.GetQuery<Pack>()
                        .Where(p => parcelsBarCode.Contains(p.ParcelBarCode!))
                        .Select(p => new { p.CustomerId, p.OrderNumber, p.ParcelBarCode })
                        .ToListAsync(cancellationToken);

                    foreach (string parcelBarCode in parcelsBarCode)
                    {
                        var pack = packs.Find(p => p.ParcelBarCode == parcelBarCode);

                        if (pack != null)
                        {
                            string currentState = await orderService.GetOrderStateAsync(pack.CustomerId, pack.OrderNumber, cancellationToken);
                            if (currentState != "24")
                            {
                                await quickAccessService.CreateOrderEventAsync(new CreateOrderEventCommand { OrderNumber = pack.OrderNumber, EventCode = "30", Comment = string.Empty, OrderState = "24", LockCode = "0" }, true, cancellationToken);
                                await quickAccessService.UpdateOrderStateAsync(pack.CustomerId, pack.OrderNumber, "24", cancellationToken);
                            }
                        }
                    }
                }
            }
        }

        private async Task UpdateTruckMasterPackAsync(int masterPackId, int truckId, CancellationToken cancellationToken)
        => await repository.GetQuery<MasterPack>()
               .Where(mp => mp.MasterPackId == masterPackId)
               .ExecuteUpdateAsync(setters => setters.SetProperty(mp => mp.TruckId, mp => truckId), cancellationToken);

        private async Task UpdateMasterPackTrackingAsync(int customerId, List<string> parcelsBarCode, int masterPackId, string login, CancellationToken cancellationToken)
        => await repository.GetQuery<Pack>()
                               .Where(p => p.CustomerId == customerId && parcelsBarCode.Contains(p.ParcelBarCode!))
                               .ExecuteUpdateAsync(p => p
                                   .SetProperty(pack => pack.MasterPackId, masterPackId)
                                   .SetProperty(pack => pack.SortingLogin, login)
                                   .SetProperty(pack => pack.SortingTime, DateTime.Now),
                                   cancellationToken: cancellationToken);

        private async Task<List<string>?> GetPacksOrphelinAsync(int customerId, string collectName, CancellationToken cancellationToken)
        {
            IQueryable<ParcelBarCodeResult> query = repository.GetSqlQuery<ParcelBarCodeResult>(PreparationQueries.SQL_PACK_ORPHELIN_RETAIL_GET,
                new MySqlParameter("CustomerId", customerId), new MySqlParameter("CollectName", collectName));

            return await query
                .Select(x => x.ParcelBarCode)
                .ToListAsync(cancellationToken);
        }

        private async Task<List<string>> GetPacksOrphelinAsync(int customerId, string collectName, string brand, CancellationToken cancellationToken)
        {
            IQueryable<ParcelBarCodeResult> query = repository.GetSqlQuery<ParcelBarCodeResult>(PreparationQueries.SQL_PACK_ORPHELIN_RETAIL_BRAND_GET, customerId, collectName, brand);

            return await query
                .Select(x => x.ParcelBarCode)
                .ToListAsync(cancellationToken);
        }

        private async Task<int> CreateTruckDBAsync(int warehouseId, string collectName, int type, CancellationToken cancellationToken)
        {
            Truck truck = new Truck
            {
                CollectName = collectName,
                CreatedDate = DateTime.Now,
                WarehouseId = warehouseId,
                Type = type
            };
            await repository.AddAsync(truck, cancellationToken: cancellationToken);
            return truck.TruckId;
        }
        
        private async Task<IEnumerable<string>> GetTruckDocumentsAsync(int truckId, CancellationToken cancellationToken)
        => await repository.GetQuery<TruckRetail>()
                .Where(tr => tr.TruckId == truckId && tr.DocumentId != null)
                .Select(tr => tr.DocumentId!)
                .ToArrayAsync(cancellationToken);

        private async Task DeclarePacksAsync(int truckId, CancellationToken cancellationToken)
        {
            await DeclareTruckPacksAsync(truckId, DateTime.Now, cancellationToken);
            await DeclarePacksOnMasterPackAsync(truckId, DateTime.Now, cancellationToken);
        }

        private async Task DeclareTruckPacksAsync(int truckId, DateTime declaredDate, CancellationToken cancellationToken)
        => await repository.GetQuery<Pack>()
                .Where(p => p.TruckId == truckId && p.ParcelBarCode != null)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(p => p.ParcelBarCode, p => null)
                .SetProperty(p => p.DeclaredDate, declaredDate), cancellationToken);

        private async Task DeclarePacksOnMasterPackAsync(int truckId, DateTime declaredDate, CancellationToken cancellationToken)
        => await (
                from pack in repository.GetQuery<Pack>()
                join masterPack in repository.GetQuery<MasterPack>()
                    on pack.MasterPackId equals masterPack.MasterPackId
                where pack.MasterPackId != null
                      && pack.ParcelBarCode != null
                      && masterPack.TruckId == truckId
                select pack
            ).ExecuteUpdateAsync(setters => setters.SetProperty(p => p.ParcelBarCode, p => null)
            .SetProperty(p => p.DeclaredDate, p => declaredDate),
            cancellationToken);

        private async Task DeclarePacksinShippementAsync(Truck truck, Carrier carrier, Dictionary<string, List<string>> dicoPackNumbers, CancellationToken cancellationToken)
        {
            var customerIds = dicoPackNumbers.Select(x => int.Parse(x.Key, CultureInfo.InvariantCulture)).ToArray();
            List<ShipmentResult> shipmentCreds = await quickAccessService.GetShipmentCredentialsByCustomerIdsAsync(customerIds!, cancellationToken);

            string? masterPackCode = await repository.GetQuery<MasterPack>()
                        .Where(x => x.TruckId == truck.TruckId)
                        .Select(x => x.Code)
                        .FirstOrDefaultAsync(cancellationToken: cancellationToken);

            Dictionary<int, string> truckDocs = await GetTruckRetailDocumentsAsync(truck.TruckId, customerIds!, cancellationToken);

            foreach (KeyValuePair<string, List<string>> keyValue in dicoPackNumbers)
            {
                string? documentId = truckDocs[int.Parse(keyValue.Key, CultureInfo.InvariantCulture)];
                if (string.IsNullOrEmpty(documentId))
                {
                    ShipmentResult? shipmentResult = shipmentCreds.Find(x => x.CustomerId == int.Parse(keyValue.Key, CultureInfo.InvariantCulture));
                    Result packageDeclarationResult = await quickAccessService.WsShipmentDeclarePacksAsync(shipmentResult?.Username ?? string.Empty, shipmentResult?.Password ?? string.Empty, Guid.Parse(carrier.CarrierPlateformId), truck.CollectName, keyValue.Value.ToArray(), masterPackCode!, cancellationToken);

                    if (packageDeclarationResult.IsSuccess && packageDeclarationResult.Data != null)
                    {
                        PackageDeclarationResult packageDeclarationBusinessEntity = (PackageDeclarationResult)packageDeclarationResult.Data;
                        await UpdateTruckRetailDocumentAsync(truck.TruckId, int.Parse(keyValue.Key, CultureInfo.InvariantCulture), packageDeclarationBusinessEntity.DocumentId.ToString(), cancellationToken);
                    }
                }
            }
        }

        private async Task<Dictionary<int, string>> GetTruckRetailDocumentsAsync(int truckId, int[] customerIds, CancellationToken ctx)
        {
            var data = await repository.GetQuery<TruckRetail>()
                .Where(tr => tr.TruckId == truckId && customerIds.Contains(tr.CustomerId))
                .AsNoTracking()
                .Select(tr => new { tr.CustomerId, tr.DocumentId })
                .ToListAsync(ctx);

            return data.ToDictionary(x => x.CustomerId, x => x.DocumentId ?? string.Empty);
        }

        private async Task UpdateTruckRetailDocumentAsync(int truckId, int customerId, string documentId, CancellationToken ctx = default)
        => await repository.GetQuery<TruckRetail>()
        .Where(tr => tr.TruckId == truckId && tr.CustomerId == customerId)
        .ExecuteUpdateAsync(setters => setters.SetProperty(tr => tr.DocumentId, documentId), cancellationToken: ctx);

        private async Task<Dictionary<string, List<string>>> GetPacksToBeDeclaredAsync(int truckId, CancellationToken cancellationToken)
        {
            var packs = await repository.GetQuery<Pack>()
                .Where(p => p.TruckId == truckId)
                .Select(p => new
                {
                    CustomerId = p.CustomerId.ToString(CultureInfo.InvariantCulture),
                    PackNumber = p.PackNumber,
                    IsInMasterPack = p.MasterPackId != null
                })
                .ToListAsync(cancellationToken);

            Dictionary<string, List<string>> grouped = packs
                .GroupBy(p => p.CustomerId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(p => p.PackNumber).ToList()
                );

            return grouped;
        }

        private async Task CreateTruckRetailAsync(int truckId, Dictionary<string, List<string>> dicoPackNumbers, CancellationToken ctx = default)
        => await repository.AddRangeAsync(dicoPackNumbers.Select(kvp =>
                new TruckRetail
                {
                    TruckId = truckId,
                    CustomerId = int.Parse(kvp.Key, CultureInfo.InvariantCulture),
                    PackCount = kvp.Value.Count
                }).ToList(), cancellationToken: ctx);

    }
}
