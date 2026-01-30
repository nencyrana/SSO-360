using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.TriColis.ColisTextChanged;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Text;
using System.Threading;
using Customer = Crosslog.Crossdesk360.Domain.Models.Customer;
using Pack = Crosslog.Crossdesk360.Domain.Models.Pack;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class TriColisService(IGlobalCustomerRepository repository,IGlobalCustomerService globalCustomerService ,IUserContext userContext, IOrderService orderService,
        IRepartitionService repartitionService, IPrinterService printerService, ICacheService cacheService,ICustomExceptionService customExceptionService) : ITriColisService
    {
        public async Task<ColisTextChangedResult> ColisTextChangedAsync(string colisText, string zoneParam,string zoneText, CancellationToken cancellationToken = default)
        {
            ColisTextChangedResult result = new ColisTextChangedResult();
            if (!String.IsNullOrEmpty(colisText))
            {
                Pack? pack = await GetPackByAnyBarCodeAsync(colisText, cancellationToken);
                await IsPackMustBlockedForClientDocumentsAsync(pack! ,false, true, cancellationToken);
                await IsPackBlockedByExpeditionRetentionAsync(pack!, true, cancellationToken);
                await IsPackBlockedByExpeditionRetentionNextWorkingDateAsync(pack!, true, cancellationToken);
                if (zoneParam == "0")
                {
                    result = await GetCollectNameAsync(pack!.ParcelBarCode!, cancellationToken);
                }
                else
                {
                    result = await GetCollectNameAsync(pack!.ParcelBarCode!, zoneText, cancellationToken);
                }
                return result;
            }
            return result;
        }

        public async Task UpdateMasterAirWayBillStateAsync(int masterAirWayBillId, int newState, bool saveChanges = true, CancellationToken cancellationToken = default)
        {
            MasterAirWayBill? masterAirWayBill = await repository.GetQuery<MasterAirWayBill>()
                .Where(m => m.MasterAirWayBillId == masterAirWayBillId)
                .FirstOrDefaultAsync(cancellationToken);
            if (masterAirWayBill != null)
            {
                masterAirWayBill.State = newState;
                await repository.UpdateAsync(masterAirWayBill, saveChanges, cancellationToken);
            }
        }
       
        public async Task AddMasterEventAsync(int masterAirWayBillId, string name, int state, bool saveChanges = true, CancellationToken cancellationToken = default)
        {
            MasterAirWayBillEvent masterAirWayBillEvent = new MasterAirWayBillEvent
            {
                MasterAirWayBillId = masterAirWayBillId,
                CreatedLogin = name,
                State = state,
                CreatedDate = DateTime.Now
            };
            await repository.AddAsync(masterAirWayBillEvent, saveChanges, cancellationToken);
        }

        public async Task<int> GetPackageTypeAsync(string collectName, CancellationToken cancellationToken = default)
        {
            int? packageType = await repository.GetQuery<Carrier>().Where(c => c.CollectName == collectName).Select(c => c.PackageType).FirstOrDefaultAsync(cancellationToken);
            return packageType.HasValue ? packageType.Value : 0;
        }

        public async Task<string> CreateNewMasterPackButtonClickAsync(int warehouseId, string colisText, string carrierText, string pickPointNumber, string printerName, CancellationToken cancellationToken = default)
        {
            if (String.IsNullOrEmpty(colisText))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ParcelSelectionRequired, cancellationToken);
            }
            string printerParcelUrl = (await printerService.GetPrinterByNameAsync(printerName, cancellationToken))?.Url ?? string.Empty;
            string masterPackId = await CreateMasterPackAsync(warehouseId, carrierText, pickPointNumber, printerParcelUrl, printerName, String.Empty, String.Empty, false, cancellationToken);
            return masterPackId;
        }
       
        public async Task ValidateTriClickAsync(string colisText, string zoneParam,string zoneText,  string carrierText, string pickPointNumber, CancellationToken cancellationToken = default)
        {
            if (String.IsNullOrEmpty(colisText))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ParcelSelectionRequired, cancellationToken);
            }
            Pack? pack = await GetPackByAnyBarCodeAsync(colisText, cancellationToken);
            await IsPackMustBlockedForClientDocumentsAsync(pack!, false, true, cancellationToken);
            await IsPackBlockedByExpeditionRetentionAsync(pack!, true, cancellationToken);
            await IsPackBlockedByExpeditionRetentionNextWorkingDateAsync( pack!, true, cancellationToken);
            if (zoneParam == "2"){
                await UpdateMasterPackClientAsync(colisText, 0, carrierText, cancellationToken);
            }else if(zoneParam == "3"){
                await UpdateMasterPackTrackingAsync(pack!.ParcelBarCode!, 0, carrierText, cancellationToken);
            }else { 
                await UpdateMasterPackAsync(pack!.ParcelBarCode!, 0, carrierText, pickPointNumber, zoneText, cancellationToken);
            }

        }

        public async Task PaletteTextChangedAsync(string paletteText, string colisText, string zoneParam, string zoneText, string carrierText, string pickPointNumber, CancellationToken cancellationToken)
        {
            if (!String.IsNullOrEmpty(paletteText)  && !String.IsNullOrEmpty(colisText))
            {
                Pack? pack = await GetPackByAnyBarCodeAsync(colisText, cancellationToken);
                await IsPackMustBlockedForClientDocumentsAsync(pack!, false, true, cancellationToken);
                await IsPackBlockedByExpeditionRetentionAsync(pack!, true, cancellationToken);
                await IsPackBlockedByExpeditionRetentionNextWorkingDateAsync(pack!, true, cancellationToken);
                if (zoneParam == "2")
                    await UpdateMasterPackClientAsync(colisText, int.Parse(paletteText, CultureInfo.InvariantCulture), carrierText, cancellationToken);
   
                else if (zoneParam == "3")
                    await UpdateMasterPackTrackingAsync(pack!.ParcelBarCode!, int.Parse(paletteText,CultureInfo.InvariantCulture), carrierText, cancellationToken);

                else
                    await UpdateMasterPackAsync(pack!.ParcelBarCode!, int.Parse(paletteText, CultureInfo.InvariantCulture) , carrierText, pickPointNumber, zoneText, cancellationToken);

            }
        }

        //Private Methods
        
        private async Task<Pack?> GetPackByAnyBarCodeAsync(string anyBarCode, CancellationToken cancellationToken)
        {
            string cacheKey = $"pack:{anyBarCode}";
            Pack? cachedPack = await cacheService.GetOrDefaultAsync<Pack>(cacheKey, cancellationToken);

            if (cachedPack != null)
                return cachedPack;

            var pack = await repository.GetQuery<Pack>()
                .Where(p => p.PackNumber == anyBarCode || p.ParcelBarCode == anyBarCode)
                .Select(x => new Pack
                {
                    PackId = x.PackId,
                    CustomerId = x.CustomerId,
                    PackNumber = x.PackNumber,
                    ParcelBarCode = x.ParcelBarCode
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (pack != null)
                await cacheService.SetAsync(cacheKey, pack, TimeSpan.FromHours(1), cancellationToken);

            return pack;
        }

        private async Task<bool> IsPackMustBlockedForClientDocumentsAsync(Pack pack, bool endParceling, bool throwErrorIfTrue, CancellationToken cancellationToken = default)
        {
            if (pack != null)
                return await IsPackMustBlockedForClientDocumentsDBAsync(pack.CustomerId, pack.PackNumber, endParceling, throwErrorIfTrue, cancellationToken);
            else
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TrackingNumberNotFound, cancellationToken);

        }
        
        private async Task<bool> IsPackMustBlockedForClientDocumentsDBAsync(int customerId, string packNumber, bool endParceling, bool throwErrorIfTrue, CancellationToken cancellationToken)
        {
            int[]? blockedStatus;
            if (endParceling)
                blockedStatus = new int[] { 1, 2, 3 };
            else
                blockedStatus = new int[] { 1, 2 };

            Pack? pack = await repository.GetQuery<Pack>().Where(p => p.CustomerId == customerId && p.PackNumber == packNumber)
                                .OrderByDescending(p => p.PackId)
                                .FirstOrDefaultAsync(cancellationToken);
            if (pack != null)
            {
                Order? order = await repository.GetQuery<Order>().Where(o => o.OrderNumber == pack.OrderNumber && o.CustomerId == customerId)
                                        .OrderByDescending(o => o.OrderId)
                                        .FirstOrDefaultAsync(cancellationToken);
                if (order != null)
                {
                    var packMustBlocked = blockedStatus.Contains(order.InstructionDocumentsBlocking);
                    if (packMustBlocked && throwErrorIfTrue)
                    {
                        var customer = await globalCustomerService.GetCustomerByIdAsync(customerId, cancellationToken);
                        if (customer != null)
                        {
                            var parameters = new Dictionary<string, string>
                            {
                                { "[packNumber]", pack.PackNumber.ToString() },
                                { "[customerCode]", customer.Code}
                            };
                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ParcelBlockedPendingDocumentation, parameters, cancellationToken);
                        }
                    }
                    return packMustBlocked;
                }
            }
            return false;
        }

        private async Task<bool> IsPackBlockedByExpeditionRetentionAsync(Pack pack ,bool throwErrorIfTrue, CancellationToken cancellationToken = default)
        {
            if (pack != null)
                return await IsPackMustBlockedByExpeditionRetentionDBAsync(pack.CustomerId, pack.PackNumber, throwErrorIfTrue, cancellationToken);
            else
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ParcelBlockedGreenLetterParameter, cancellationToken);
        }

        private async Task<bool> IsPackMustBlockedByExpeditionRetentionDBAsync(int customerId, string packNumber, bool throwErrorIfTrue, CancellationToken cancellationToken = default)
        {
            bool isBlocked = await repository.GetSqlQuery<bool>(
                    TriColisQueries.SQL_PACK_NOT_BLOCKED_BY_EXPEDITION_RETENTION_GET,
                    new MySqlParameter("CustomerId", customerId),
                    new MySqlParameter("PackNumber", packNumber))
                .AnyAsync(cancellationToken);
            if (!isBlocked && throwErrorIfTrue)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ParcelBlockedGreenLetterParameter, cancellationToken);
            }
            return isBlocked;
        }

        private async Task<bool> IsPackBlockedByExpeditionRetentionNextWorkingDateAsync(Pack pack ,bool throwErrorIfTrue, CancellationToken cancellationToken = default)
        {
            if (pack != null)
            {
                bool isBlocked = await IsPackMustBlockedByExpeditionRetentionNextWorkingDateAsync(pack.CustomerId, pack.PackNumber, throwErrorIfTrue, cancellationToken);
                return isBlocked;
            }
            else
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TrackingNumberNotFound, cancellationToken);
        }

        private async Task<bool> IsPackMustBlockedByExpeditionRetentionNextWorkingDateAsync(int customerId, string packNumber, bool throwErrorIfTrue, CancellationToken cancellationToken = default)
        {
            bool isBlocked = await repository.GetSqlQuery<bool>(
                    TriColisQueries.SQL_PACK_NOT_BLOCKED_BY_EXPEDITION_RETENTION_NEXT_WORKING_DAY_GET,
                    new MySqlParameter("CustomerId", customerId),
                    new MySqlParameter("PackNumber", packNumber))
                .AnyAsync(cancellationToken);
            if (!isBlocked && throwErrorIfTrue)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ParcelBlockedCutoffParameter, cancellationToken);
            return isBlocked;
        }

        private async Task<ColisTextChangedResult> GetCollectNameAsync(string trackingNumber, CancellationToken cancellationToken = default)
        {
            var userName = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            var collectName = await repartitionService.GetCollectNameFromDBAsync(trackingNumber, cancellationToken);

            if (string.IsNullOrEmpty(collectName))
               throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TrackingNumberUnsortable, cancellationToken);
            Pack? pack = await GetPackRepartitionAsync(trackingNumber, cancellationToken);
            if (pack == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ParcelNotFound, cancellationToken);
            else
            {
                if (userContext.SelectedApplication == AppConsts.SelectedApplication.EasyAffret)
                {
                    string orderState = await orderService.GetOrderStateAsync(pack.CustomerId, pack.OrderNumber, cancellationToken);
                    if (orderState != "25")
                    {
                        Event? orderEvent = await repository.GetQuery<Event>()
                                    .Where(e => e.CustomerId == pack.CustomerId && e.OrderNumber == pack.OrderNumber && e.OrderState == "25")
                                    .FirstOrDefaultAsync(cancellationToken);
                        if (orderEvent == null)
                        {
                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.MasterAirWayBillNotArrived, cancellationToken);
                        }
                    }

                    if (pack.CustomsState != 1)
                    {
                        StringBuilder stateLabel = new StringBuilder();

                        if (pack.CustomsState == 2)
                            stateLabel.Append("Non autorisé");

                        else if (pack.CustomsState == 3)
                            stateLabel.Append("En visite");

                        else if (pack.CustomsState == 4 || pack.CustomsState == 5)
                            stateLabel.Append("Déja traité");

                        else
                            stateLabel.Append("Inexistant");

                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ParcelCustomsStatusForbidden, new Dictionary<string, string> { { "[state]", stateLabel.ToString() } }, cancellationToken);
                    }

                    MasterAirWayBill masterAirWayBill = await GetMasterAirWayBillStateAsync(pack.HouseAirWaybillId.Value);

                    if (masterAirWayBill.State == 6)
                    {
                        await UpdateMasterAirWayBillStateAsync(masterAirWayBill.MasterAirWayBillId, 4,false, cancellationToken: cancellationToken);
                        await AddMasterEventAsync(masterAirWayBill.MasterAirWayBillId, userName, 4, false, cancellationToken: cancellationToken);
                    }
                }
                else if (pack.MasterPackId.HasValue && pack.MasterPackId.Value > 0)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TrackingAlreadyScanned, cancellationToken);
                }
            }

            int packageType = await GetPackageTypeAsync(collectName, cancellationToken);
            string pickupPointNumber = string.Empty;
            if (packageType == 2)
            {
                pickupPointNumber = await GetPickupPointCodeAsync(pack.CustomerId, pack.OrderNumber, cancellationToken);
            }
            await repository.SaveChangesAsync(cancellationToken);
            var result = new ColisTextChangedResult
            {
                CollectName = collectName,
                PackageType = packageType.ToString(CultureInfo.InvariantCulture),
                PickupPointNumber = pickupPointNumber
            };
            return result;
        }

        private async Task<ColisTextChangedResult> GetCollectNameAsync(string temporaryPackId, string zone, CancellationToken cancellationToken = default)
        {
            if (!String.IsNullOrEmpty(zone))
            {
                PreparationZone preparationZone = await GetPreparationZoneAsync(zone, cancellationToken);
                if (preparationZone.State < 4)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ZoneNotShippable, cancellationToken);
                }
                if (preparationZone.State == 4)
                {
                    await UpdatePreparationZoneStateAsync(preparationZone.PreparationZoneId, 5, cancellationToken: cancellationToken);
                }
            }
            string? collectName = await repartitionService.GetCollectNameFromDBAsync(temporaryPackId, cancellationToken);
            if (String.IsNullOrEmpty(collectName))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.IndexUnsortable, cancellationToken);
            }
            var result = new ColisTextChangedResult
            {
                CollectName = collectName,
                PackageType = (await GetPackageTypeAsync(collectName, cancellationToken)).ToString(CultureInfo.InvariantCulture)
            };
            return result;
        }

        private async Task<Pack?> GetPackRepartitionAsync(string trackingNumber, CancellationToken cancellationToken)
        {
            Pack? pack = await repository.GetQuery<Pack>().Where(p => p.ParcelBarCode == trackingNumber)
                        .Select(p => new Pack
                        {
                            CustomerId = p.CustomerId,
                            OrderNumber = p.OrderNumber,
                            CustomsState = p.CustomsState,
                            HouseAirWaybillId = p.HouseAirWaybillId,
                            MasterPackId = p.MasterPackId
                        })
                        .FirstOrDefaultAsync(cancellationToken);
            return pack! ;
        }

        private async Task<MasterAirWayBill> GetMasterAirWayBillStateAsync(int houseAirWaybillId,CancellationToken cancellationToken = default)
        {
            MasterAirWayBill? masterAirWayBill = await repository.GetSqlQuery<MasterAirWayBill>(
                    TriColisQueries.SQL_MASTER_AIR_WAYBILL_STATE_GET,
                    new MySqlParameter("HouseAirWaybillId", houseAirWaybillId))
                .FirstOrDefaultAsync(cancellationToken);
            return masterAirWayBill!;
        }

        private async Task<string> GetPickupPointCodeAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            string? pickupPointCode = await repository.GetQuery<DeliveryAddress>().Where(d => d.CustomerId == customerId && d.OrderNumber == orderNumber)
                .Select(d => d.PickupPointNumber)
                .FirstOrDefaultAsync(cancellationToken);
            return pickupPointCode ?? string.Empty;
        }

        private async Task<PreparationZone> GetPreparationZoneAsync(string zone, CancellationToken cancellationToken = default)
        {
            PreparationZone? preparationZone = await repository.GetQuery<PreparationZone>().Where(x => x.Code == zone)
                        .FirstOrDefaultAsync(cancellationToken);
            return preparationZone!;
        }

        private async Task UpdatePreparationZoneStateAsync(int preparationZoneId, int newState, bool saveChanges = true, CancellationToken cancellationToken = default)
        {
            PreparationZone? preparationZone = await repository.GetQuery<PreparationZone>()
                .Where(m => m.PreparationZoneId == preparationZoneId)
                .FirstOrDefaultAsync(cancellationToken);
            if (preparationZone != null)
            {
                preparationZone.State = newState;
                preparationZone.UpdatedDate = DateTime.Now;
                await repository.UpdateAsync(preparationZone, saveChanges, cancellationToken);
            }
        }

        private async Task<string> CreateMasterPackAsync(int warehouseId, string collectName, string pickupPointNumber, string printerUrl, string printerName,
            string customerName, string ssccContent, bool isVirtual, CancellationToken cancellationToken)
        {
            int masterPackId = await repartitionService.CreateMasterPackAsync(warehouseId, collectName, pickupPointNumber,isVirtual,cancellationToken);
            if (!String.IsNullOrEmpty(printerUrl))
            {
                string pickupPoint = string.Empty;
                if (!String.IsNullOrEmpty(pickupPointNumber))
                {
                    pickupPoint = "R:" + pickupPointNumber;
                }
                await printerService.SortAsync(printerUrl, printerName, masterPackId.ToString("0000000"), "P:" + collectName, pickupPoint);
                if (!String.IsNullOrEmpty(ssccContent))
                {
                    await printerService.SortSSCCAsync(printerUrl, printerName, customerName, ssccContent);
                }
            }
            return masterPackId.ToString("0000000");
        }

        private async Task<string> GetCollectNameMasterPackAsync(int masterPackId, CancellationToken cancellationToken = default)
        {
            var collectName = await repository.GetQuery<MasterPack>()
                .Where(mp => mp.MasterPackId == masterPackId && mp.TruckId == null)
                .Select(mp => mp.CollectName)
                .FirstOrDefaultAsync(cancellationToken);

            return collectName ?? string.Empty;
        }
        
        private async Task UpdateMasterPackClientDBAsync(string externalPackId, int masterPackId, string login, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            var pack = await repository.GetQuery<Pack>()
                .Where(p => p.ExternalPackId == externalPackId && p.CustomerId == customerId)
                .FirstOrDefaultAsync(cancellationToken);

            if (pack == null)
                return;

            pack.MasterPackId = masterPackId;
            pack.SortingLogin = login;
            pack.SortingTime = DateTime.Now;
            await repository.UpdateAsync(pack, cancellationToken: cancellationToken);
        }
        
        private async Task UpdateMasterPackClientAsync(string externalPackId, int masterPackId, string collectName, CancellationToken cancellationToken = default)
        {
            var login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            if (masterPackId > 0)
            {
                string collectNameMasterPack = await GetCollectNameMasterPackAsync(masterPackId, cancellationToken);
                if (String.IsNullOrEmpty(collectNameMasterPack))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PalletUnknown, cancellationToken);
                }
                if (collectNameMasterPack != collectName)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SortingErrorOccurred, new Dictionary<string, string> { { "[pallet]", collectNameMasterPack }, { "[parcel]", collectName } }, cancellationToken);
                }
            }
            await UpdateMasterPackClientDBAsync(externalPackId, masterPackId, login, cancellationToken);
        }
        
        private async Task UpdateMasterPackTrackingAsync(string parcelBarCode, int masterPackId, string collectName,CancellationToken cancellationToken = default)
        {
            var login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            if (masterPackId > 0)
            {
                string collectNameMasterPack = await GetCollectNameMasterPackAsync(masterPackId, cancellationToken);
                if (String.IsNullOrEmpty(collectNameMasterPack))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PalletUnknown, cancellationToken);
                }
                if (collectNameMasterPack != collectName)
                {
                   throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SortingErrorOccurred, new Dictionary<string, string> { { "[pallet]", collectNameMasterPack }, { "[parcel]", collectName } }, cancellationToken);
                }
            }
            await UpdateMasterPackTrackingDBAsync(parcelBarCode,masterPackId,login, false, cancellationToken);
        }
        
        private async Task UpdateMasterPackTrackingDBAsync(string parcelBarCode, int masterPackId, string login,bool saveChanges = true,CancellationToken cancellationToken = default)
        { 
            var customerId = userContext.CustomerId;
            var pack = await repository.GetQuery<Pack>()
                .Where(p => p.ParcelBarCode == parcelBarCode && p.CustomerId == customerId)
                .FirstOrDefaultAsync(cancellationToken);

            if (pack == null)
                return;
            pack.MasterPackId = masterPackId;
            pack.SortingLogin = login;
            pack.SortingTime = DateTime.Now;

            await repository.UpdateAsync(pack,saveChanges, cancellationToken:cancellationToken);
        }
        
        private async Task UpdateMasterPackAsync(string parcelBarCode, int masterPackId, string collectName,string pickupPointNumber,string zone,CancellationToken cancellationToken= default )
        {
            if (masterPackId > 0)
            {
                string collectNameMasterPack = await GetCollectNameMasterPackAsync(masterPackId, cancellationToken);
                if (String.IsNullOrEmpty(collectNameMasterPack))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PalletUnknownOrAssigned, cancellationToken);
                }
                if (collectNameMasterPack != collectName)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SortingErrorOccurred, new Dictionary<string, string> { { "[pallet]", collectNameMasterPack }, { "[parcel]", collectName } }, cancellationToken);

                }

                if (!String.IsNullOrEmpty(pickupPointNumber))
                {
                    string? pickupPointNumberMasterPack = await GetPickupPointNumberMasterPackAsync(masterPackId,cancellationToken);
                    if (pickupPointNumberMasterPack.ToUpper(CultureInfo.InvariantCulture) != pickupPointNumber.ToUpper(CultureInfo.InvariantCulture))
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync( ClientErrors.SortingErrorWithPickupNumbers,new Dictionary<string,string>{{ "[pickupPointNumberMasterPack]", collectNameMasterPack},{ "[Colis]", pickupPointNumber } },
                            cancellationToken
                        );

                    }
                }
            }
            if(userContext.SelectedApplication == AppConsts.SelectedApplication.EasyAffret)
            {
                await UpdateMasterPackDBAsync(parcelBarCode, masterPackId, userContext.UserName,4,false ,cancellationToken);
            }
            else
            {
                await UpdateMasterPackDBAsync(parcelBarCode, masterPackId, userContext.UserName, null,false, cancellationToken);
            }
            if(userContext.SelectedApplication == AppConsts.SelectedApplication.EasyAffret)
            {
                Pack? pack = await GetPackRepartitionAsync(parcelBarCode, cancellationToken);
                MasterAirWayBill masterAirWayBill = await GetMasterAirWayBillStateAsync(pack.HouseAirWaybillId!.Value,cancellationToken);
                int packCount = await GetMasterAirWayBillPackWaitAsync(masterAirWayBill.MasterAirWayBillId, cancellationToken);
                if (packCount == 0)
                {
                    await UpdateMasterAirWayBillStateAsync(masterAirWayBill.MasterAirWayBillId, 5,false ,cancellationToken : cancellationToken);
                    await AddMasterEventAsync(masterAirWayBill.MasterAirWayBillId, userContext.UserName, 5 ,false ,cancellationToken : cancellationToken);
                }
            }
            if(!String.IsNullOrEmpty(zone))
            {
                int temporaryPackId = await GetTemporaryPackIdAsync(parcelBarCode, cancellationToken);
                int preparationZoneId = await repository.GetQuery<PreparationZone>()
                    .Where(pz => pz.Code == zone)
                    .Select(pz => pz.PreparationZoneId)
                    .FirstOrDefaultAsync(cancellationToken);
                await DesaffectPreparationZoneFromBurstGlobalAsync(temporaryPackId, cancellationToken);
                if(!await PreparationZoneHaveBurstGlobalAsync(preparationZoneId, cancellationToken))
                {
                    await DesaffectPreparationZoneAsync(preparationZoneId, false ,cancellationToken);
                }
            }
            await repository.SaveChangesAsync(cancellationToken);

        }
        
        private async Task<string> GetPickupPointNumberMasterPackAsync(int masterPackId, CancellationToken cancellationToken = default)
        {
            var pickupPointNumber = await repository.GetQuery<MasterPack>()
                .Where(mp => mp.MasterPackId == masterPackId)
                .Select(mp => mp.PickupPointNumber)
                .FirstOrDefaultAsync(cancellationToken);
            return pickupPointNumber ?? string.Empty;
        }
       
        private async Task UpdateMasterPackDBAsync(string parcelBarCode, int masterPackId, string login, int? customsState,bool saveChanges = true ,CancellationToken cancellationToken = default)
        {
            var pack = await repository.GetQuery<Pack>()
                .FirstOrDefaultAsync(p => p.ParcelBarCode == parcelBarCode, cancellationToken);
            if (pack == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PackNotFound, new Dictionary<string, string> { { "[barcode]", parcelBarCode } }, cancellationToken);

            pack.MasterPackId = masterPackId;
            pack.SortingLogin = login;
            pack.SortingTime = DateTime.UtcNow;
            pack.CustomsState = customsState;

            await repository.UpdateAsync(pack, saveChanges,cancellationToken : cancellationToken);
        }
        
        private async Task<int> GetMasterAirWayBillPackWaitAsync(int masterAirWaybillId, CancellationToken cancellationToken = default)
        {
            var count = await repository.GetQuery<Pack>()
                .Join(repository.GetQuery<HouseAirWaybill>(),
                      pack => pack.HouseAirWaybillId,
                      hawb => hawb.HouseAirWaybillId,
                      (pack, hawb) => new { pack, hawb })
                .CountAsync(x => x.hawb.MasterAirWaybillId == masterAirWaybillId && x.pack.CustomsState < 4, cancellationToken);

            return count;
        }
        
        private async Task<int> GetTemporaryPackIdAsync(string parcelBarCode, CancellationToken cancellationToken = default)
        {
            var temporaryPackId = await repository.GetQuery<Pack>()
                .Where(p => p.ParcelBarCode == parcelBarCode)
                .Select(p => p.TemporaryPackId)
                .FirstOrDefaultAsync(cancellationToken);

            return temporaryPackId;
        }
        
        private async Task DesaffectPreparationZoneFromBurstGlobalAsync(int temporaryPackId, CancellationToken cancellationToken = default)
        {
            var burstGlobal = await repository.GetQuery<BurstGlobal>()
                .FirstOrDefaultAsync(bg => bg.TemporaryPackId == temporaryPackId, cancellationToken);

            if (burstGlobal == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstGlobalNotFound, new Dictionary<string, string> { { "[tempId]", temporaryPackId.ToString(CultureInfo.InvariantCulture) } }, cancellationToken);

            burstGlobal.PreparationZoneId = null;
            await repository.UpdateAsync(burstGlobal, cancellationToken : cancellationToken);
        }

        private async Task<bool> PreparationZoneHaveBurstGlobalAsync(int preparationZoneId, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<BurstGlobal>().AnyAsync(bg => bg.PreparationZoneId == preparationZoneId, cancellationToken);
        }
       
        private async Task DesaffectPreparationZoneAsync(int preparationZoneId, bool saveChanges = true,CancellationToken cancellationToken = default)
        {
            var preparationZone = await repository.GetQuery<PreparationZone>()
                .FirstOrDefaultAsync(pz => pz.PreparationZoneId == preparationZoneId, cancellationToken);

            if (preparationZone == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PreparationZoneNotFound, new Dictionary<string, string> { { "[zoneId]", preparationZoneId.ToString() } }, cancellationToken);

            preparationZone.BurstGlobalGroupId = null;
            preparationZone.State = 0;
            preparationZone.UpdatedDate = null;
            preparationZone.Login = null;

            await repository.UpdateAsync(preparationZone, saveChanges,cancellationToken : cancellationToken);
        }
    }
}
