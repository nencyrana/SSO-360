#region Using Directives
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetCarrierList;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetCountries;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetOrderStates;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Security;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using static Crosslog.Crossdesk360.Domain.Results.BillingResult;
#endregion

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class QuickAccessService(IGlobalCustomerRepository repository,
        ICacheService cacheService,
        IMenuService menuService,
        ILocalizationService localizationService,
        IGlobalCustomerService globalCustomerService,
        IUserContext userContext,
        IApplicationService applicationService,
        ISoapRequestService soapRequestService,
        ICustomExceptionService customExceptionService,
        IConfiguration configuration) : IQuickAccessService
    {
        public async Task<List<GetCountriesResult>> GetCountriesCacheAsync(CancellationToken cancellationToken)
        {
            string key = AppConsts.CacheKeys.Countries;
            List<GetCountriesResult>? countries = await cacheService
                .GetOrSetAsync<List<GetCountriesResult>>(key,
                async token => await GetCountriesAsync(token), token: cancellationToken) ?? [];
            return countries;
        }

        public async Task<List<GetCountriesResult>> GetCountriesAsync(CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Country>()
                .Select(x => new GetCountriesResult
                {
                    Name = x.Name,
                    CountryId = x.CountryId,
                    Code = x.Code
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<List<GetOrderStatesResult>> GetOrderStatesForSearchCacheAsync(GetOrderStatesForSearchQuery query, CancellationToken cancellationToken)
        {
            string key = AppConsts.CacheKeys.OrderStates;
            List<GetOrderStatesResult>? orderStates = await cacheService
                .GetOrSetAsync<List<GetOrderStatesResult>>(key,
                async token => await GetOrderStatesForSearchAsync(query, token), token: cancellationToken) ?? [];
            return orderStates;
        }

        public async Task<List<GetOrderStatesResult>> GetOrderStatesForSearchAsync(GetOrderStatesForSearchQuery query, CancellationToken cancellationToken)
        {
            return await repository.GetSqlQuery<GetOrderStatesResult>(string.Format(null, CompositeFormat.Parse(QuickAccessQueries.SQL_ORDER_STATES_FOR_SEARCH_GET),
                new MySqlParameter("LanguageId", query.LanguageId)))
                .ToListAsync(cancellationToken);
        }

        public async Task<List<GetCarrierListResult>> GetCarrierListCacheAsync(GetCarrierListQuery query, CancellationToken cancellationToken)
        {
            string key = AppConsts.CacheKeys.CarrierLists;
            List<GetCarrierListResult>? carrierList = await cacheService
                .GetOrSetAsync<List<GetCarrierListResult>>(key,
                async token => await GetCarrierListAsync(query, token), token: cancellationToken) ?? new List<GetCarrierListResult>();
            return carrierList;
        }

        public async Task<List<GetOrderStatesResult>> GetOrderStatesAsync(CancellationToken ctx)
        {
            string language = userContext.Language;
            string sql = string.Format(null, CompositeFormat.Parse(QuickAccessQueries.SQL_ORDER_STATES_GET), language);

            return await repository.GetSqlQuery<GetOrderStatesResult>(sql).ToListAsync(ctx);
        }

        public async Task<List<GetCarrierListResult>> GetCarrierListAsync(GetCarrierListQuery query, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            string whereReturn = string.Empty;
            if (query.IsReturn)
            {
                whereReturn = " and PackReturn = 1 ";
            }
            return await repository.GetSqlQuery<GetCarrierListResult>(string.Format(null, CompositeFormat.Parse(QuickAccessQueries.SQL_CARRIERS_GET), whereReturn),
                new MySqlParameter("CustomerId", customerId)).ToListAsync(cancellationToken);
        }
        public async Task<Dictionary<string, string>> GetOrderStateFromCodeAsync(List<string> stateCodes, CancellationToken cancellationToken = default)
        {
            List<OrderState> stateData = await repository.GetQuery<OrderState>()
                .Where(x => stateCodes.Contains(x.Code))
                .ToListAsync(cancellationToken);
            return stateData.ToDictionary(x => x.Code, x => x.Label);
        }

        public async Task<Dictionary<string, string>> GetCarrierNameFromCodeAsync(List<string> carrierCodes, CancellationToken cancellationToken = default)
        {
            List<Carrier> carrierData = await repository.GetQuery<Carrier>()
                .Where(x => carrierCodes.Contains(x.CarrierCode))
                .ToListAsync(cancellationToken);
            return carrierData.ToDictionary(x => x.CarrierCode, x => x.Name);
        }

        public async Task<bool> RefreshCacheVersionAsync(string? key = null, CancellationToken ctx = default)
        {
            if (string.IsNullOrEmpty(key))
            {
                HashSet<string> defaultCacheKeys = new HashSet<string>
                                                    {
                                                        AppConsts.CacheKeys.Localizations,
                                                        AppConsts.CacheKeys.Menus,
                                                        AppConsts.CacheKeys.Languages,
                                                        AppConsts.CacheKeys.Applications
                                                    };

                foreach (string defaultKey in defaultCacheKeys)
                {
                    await RefreshCacheDataAsync(defaultKey, ctx);
                }
                return true;
            }

            await RefreshCacheDataAsync(key, ctx);
            return true;
        }

        public async Task<bool> RefreshCacheDataAsync(string key, CancellationToken ctx = default)
        {
            if (key == AppConsts.CacheKeys.Menus)
            {
                List<Application.Features.Menus.Get.MenuCacheResult> data = await menuService.GetAllMenusAsync(ctx);
                await cacheService.SetAsync(key, data, ctx);
            }
            else if (key == AppConsts.CacheKeys.Languages)
            {
                List<Application.Features.Localization.GetLanguage.LanguageResult> data = await localizationService.GetLanguageAsync(ctx);
                await cacheService.SetAsync(key, data, ctx);
            }
            else if (key == AppConsts.CacheKeys.Localizations)
            {
                List<LocalizationLabelResult> data = await localizationService.GetLocalizationAsync(ctx);
                await cacheService.SetAsync(key, data, ctx);
            }
            else if (key == AppConsts.CacheKeys.Applications)
            {
                List<Application.Features.Menus.Get.ApplicationResult> data = await applicationService.GetApplicationAsync(ctx);
                await cacheService.SetAsync(key, data, ctx);
            }
            else
            {
                return false;
            }

            await cacheService.UpdateVersionAsync(key, ctx);
            return true;
        }

        public async Task<List<CustomerParameterValueResult>> GetBillingTypesAsync(CancellationToken ctx = default)
        {
            return await cacheService.GetOrSetAsync(AppConsts.CacheKeys.BillingTypes, async token =>
            {
                List<CustomerParameterValue> billingTypes = await repository.GetQuery<CustomerParameterValue>()
                                   .AsNoTracking()
                                   .Where(x => x.CustomerParameterId == 77)
                                   .ToListAsync(token);
                return billingTypes.Adapt<List<CustomerParameterValueResult>>();
            }, ctx) ?? [];
        }

        public async Task<ShipmentResult> GetShipmentCredentialsAsync(int customerId, CancellationToken ctx = default)
        {
            List<ShipmentResult> shipmentCredentials = await GetShipmentCredentialsByCustomerIdsAsync([customerId], ctx);
            ShipmentResult credential = shipmentCredentials[0];
            return credential;
        }

        public async Task<List<ShipmentResult>> GetShipmentCredentialsByCustomerIdsAsync(int[] customerIds, CancellationToken ctx = default)
        {
            var customers = await globalCustomerService.GetCustomersCacheAsync(ctx);

            List<ShipmentResult> credentials = customers
                .Where(x => customerIds.Contains(x.CustomerId))
                .Select(x => new ShipmentResult
                {
                    Username = x.Username,
                    Password = x.Password,
                    CustomerId = x.CustomerId
                })
                .ToList();

            return credentials;
        }

        public async Task<bool> UpdateOrderStateAsync(int customerId, string orderNumber, string state, CancellationToken cancellationToken = default, bool saveChanges = true)
        {
            Order? order = await repository.GetQuery<Order>()
                       .FirstOrDefaultAsync(o => o.CustomerId == customerId && o.OrderNumber == orderNumber, cancellationToken);

            if (order == null) return false;

            order.StateCode = state;
            await repository.UpdateAsync(order, saveChanges, cancellationToken);

            return true;
        }

        public async Task<Event> CreateOrderEventAsync(CreateOrderEventCommand command, bool saveChanges = true, CancellationToken cancellationToken = default)
        {
            string userName = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            int customerId = userContext.CustomerId;
            DateTime eventDate = command!.Date == null ? DateTime.Now : Convert.ToDateTime(command.Date, CultureInfo.InvariantCulture);
            TimeSpan timeSpan = DateTime.Now.TimeOfDay;
            Event @event = new Event
            {
                OrderNumber = command.OrderNumber,
                Code = command.EventCode,
                Date = eventDate,
                Time = timeSpan,
                OperatorLogin = userName,
                Comment = command.Comment,
                OrderState = command.OrderState,
                StateDate = eventDate,
                StateTime = timeSpan,
                LockCode = command.LockCode,
                CustomerId = customerId
            };

            await repository.AddAsync(@event, saveChanges, cancellationToken: cancellationToken);
            return @event;
        }

        public async Task<Result> WsShipmentCancelOrderAsync(string orderNumber, int customerId, CancellationToken cancellationToken = default)
        {
            string baseUrl = configuration["SoapBaseUrls:WsShipment"]!;
            string body = $@"<CancelOrder xmlns=""{baseUrl}/"">
                      <orderNumber>{orderNumber}</orderNumber>
                    </CancelOrder>";

            ShipmentResult? shipmentCredentials = await GetShipmentCredentialsAsync(customerId, cancellationToken);
            Result result = await soapRequestService.SendAsync(
                baseUrl: baseUrl,
                serviceName: "Pack",
                actionName: "CancelOrder",
                bodyXml: body,
                username: shipmentCredentials!.Username,
                password: shipmentCredentials.Password
            );
            return result;
        }



        public async Task<Result> WsDocumentGetByIdAsync(Guid parcelId, int customerId, CancellationToken cancellationToken = default)
        {
            string baseUrl = configuration["SoapBaseUrls:WsDocument"]!;
            string body = $@" <GetById xmlns=""{baseUrl}"">
                  <documentId>{parcelId}</documentId>
                </GetById>";

            ShipmentResult? shipmentCredentials = await GetShipmentCredentialsAsync(customerId, cancellationToken);
            Result result = await soapRequestService.SendAsync(
                baseUrl: baseUrl,
                serviceName: "Document",
                actionName: "GetById",
                bodyXml: body,
                username: shipmentCredentials!.Username,
                password: shipmentCredentials.Password
            );
            if (result.IsSuccess && result.Data is string xml)
            {
                var docBytes = await ExtractGetByIdContentAsBytes(xml);
                return Result.Success(docBytes);
            }
            return result;

        }

        public async Task<byte[]> ExtractGetByIdContentAsBytes(string soapXml)
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(soapXml);

            XmlNamespaceManager nsmgr = new XmlNamespaceManager(xmlDoc.NameTable);
            nsmgr.AddNamespace("soap", "http://schemas.xmlsoap.org/soap/envelope/");
            nsmgr.AddNamespace("d", "http://wsdocument.crossdesk.com");

            XmlNode? contentNode = xmlDoc.SelectSingleNode("//d:GetByIdResult/d:Content", nsmgr);
            if (contentNode == null || string.IsNullOrWhiteSpace(contentNode.InnerText))
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                {
                    { "[element]", "Content in GetByIdResult" }
                };
                throw await customExceptionService.ThrowCustomExceptionAsync(
                    ClientErrors.MissingSoapElement,
                    errorParams
                );
            }
            return Convert.FromBase64String(contentNode.InnerText);
        }

        public async Task<Result> WsShipmentCreateReturnAsync(XLCarrierCustomerOrderBusinessResult xlCarrierCustomerOrderBusinessResult, XLCarrierShippingServiceBusinessResult xlCarrierShippingServiceBusinessResult, string parcelFormat, XLCarrierPackBusinessResult xLCarrierPackBusinessResult, int customerId, CancellationToken cancellationToken = default)
        {
            string baseUrl = configuration["SoapBaseUrls:WsShipment"]!;
            string body = $@"<CreateReturn xmlns=""{baseUrl}"">
                  <xlCarrierCustomerOrderBusinessEntity>
                    <BillingCustomer>
                      <Id>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.Id}</Id>
                      <Code>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.Code}</Code>
                      <CompanyName>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.CompanyName}</CompanyName>
                      <LastName>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.LastName}</LastName>
                      <FirstName>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.FirstName}</FirstName>
                      <Address1>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.Address1}</Address1>
                      <Address2>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.Address2}</Address2>
                      <Address3>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.Address3}</Address3>
                      <PostalCode>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.PostalCode}</PostalCode>
                      <City>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.City}</City>
                      <State>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.State}</State>
                      <CountryCode>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.CountryCode}</CountryCode>
                      <Country>
                        <Id>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.Country.Id}</Id>
                        <Code>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.Country.Code}</Code>
                        <Name>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.Country.Name}</Name>
                        <CodeIso3Digit>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.Country.CodeIso3Digit}</CodeIso3Digit>
                        <CodeIso3Char>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.Country.CodeIso3Char}</CodeIso3Char>
                        <Zone>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.Country.Zone}</Zone>
                        <ZipCodeRegex>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.Country.ZipCodeRegex}</ZipCodeRegex>
                        <DiallingCode>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.Country.DiallingCode}</DiallingCode>
                      </Country>
                      <PhoneNumber>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.PhoneNumber}</PhoneNumber>
                      <MobileNumber>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.MobileNumber}</MobileNumber>
                      <Email>{xlCarrierCustomerOrderBusinessResult.BillingCustomer.Email}</Email>
                    </BillingCustomer>
                    <OrderNumber>{xlCarrierCustomerOrderBusinessResult.OrderNumber}</OrderNumber>
                    <OrderNumberMother>{xlCarrierCustomerOrderBusinessResult.OrderNumberMother}</OrderNumberMother>
                    <CustomerBillNumber>{xlCarrierCustomerOrderBusinessResult.CustomerBillNumber}</CustomerBillNumber>
                    <BillingTypeCode>{xlCarrierCustomerOrderBusinessResult.BillingTypeCode}</BillingTypeCode>
                    <Brand>{xlCarrierCustomerOrderBusinessResult.Brand}</Brand>
                    <EORINumber>{xlCarrierCustomerOrderBusinessResult.EORINumber}</EORINumber>
                    <VATNumber>{xlCarrierCustomerOrderBusinessResult.VATNumber}</VATNumber>
                    <Language>{xlCarrierCustomerOrderBusinessResult.Language}</Language>
                    <Currency>{xlCarrierCustomerOrderBusinessResult.Currency}</Currency>
                    <OrderWeight>{xlCarrierCustomerOrderBusinessResult.OrderWeight}</OrderWeight>
                    <DiscountTaxRate>{xlCarrierCustomerOrderBusinessResult.DiscountTaxRate}</DiscountTaxRate>
                    <DiscountAmountExcludingTax>{xlCarrierCustomerOrderBusinessResult.DiscountAmountExcludingTax}</DiscountAmountExcludingTax>
                    <FreightTaxRate>{xlCarrierCustomerOrderBusinessResult.FreightTaxRate}</FreightTaxRate>
                    <FreightAmountExcludingTax>{xlCarrierCustomerOrderBusinessResult.FreightAmountExcludingTax}</FreightAmountExcludingTax>
                    <TotalAmountExcludingTax>{xlCarrierCustomerOrderBusinessResult.TotalAmountExcludingTax}</TotalAmountExcludingTax>
                    <PackCount>{xlCarrierCustomerOrderBusinessResult.PackCount}</PackCount>
                    <FinalCustomer>
                      <CustomerCode>{xlCarrierCustomerOrderBusinessResult.FinalCustomer.CustomerCode}</CustomerCode>
                      <CompanyName>{xlCarrierCustomerOrderBusinessResult.FinalCustomer.CompanyName}</CompanyName>
                      <LastName>{xlCarrierCustomerOrderBusinessResult.FinalCustomer.LastName}</LastName>
                      <FirstName>{xlCarrierCustomerOrderBusinessResult.FinalCustomer.FirstName}</FirstName>
                      <Address1>{xlCarrierCustomerOrderBusinessResult.FinalCustomer.Address1}</Address1>
                      <Address2>{xlCarrierCustomerOrderBusinessResult.FinalCustomer.Address2}</Address2>
                      <Address3>{xlCarrierCustomerOrderBusinessResult.FinalCustomer.Address3}</Address3>
                      <PostalCode>{xlCarrierCustomerOrderBusinessResult.FinalCustomer.PostalCode}</PostalCode>
                      <City>{xlCarrierCustomerOrderBusinessResult.FinalCustomer.City}</City>
                      <State>{xlCarrierCustomerOrderBusinessResult.FinalCustomer.State}</State>
                      <CountryCode>{xlCarrierCustomerOrderBusinessResult.FinalCustomer.CountryCode}</CountryCode>
                      <PhoneNumber>{xlCarrierCustomerOrderBusinessResult.FinalCustomer.PhoneNumber}</PhoneNumber>
                      <MobileNumber>{xlCarrierCustomerOrderBusinessResult.FinalCustomer.MobileNumber}</MobileNumber>
                      <Email>{xlCarrierCustomerOrderBusinessResult.FinalCustomer.Email}</Email>
                      <AccessCode>{xlCarrierCustomerOrderBusinessResult.FinalCustomer.AccessCode}</AccessCode>
                      <Comment>{xlCarrierCustomerOrderBusinessResult.FinalCustomer.Comment}</Comment>
                      <PickupPointCode>{xlCarrierCustomerOrderBusinessResult.FinalCustomer.PickupPointCode}</PickupPointCode>
                    </FinalCustomer>
                    <CustomerCode>{xlCarrierCustomerOrderBusinessResult.CustomerCode}</CustomerCode>
                    <OrderDate>{xlCarrierCustomerOrderBusinessResult.OrderDate:o}</OrderDate>
                    <OrderShipmentDate>{xlCarrierCustomerOrderBusinessResult.OrderShipmentDate:o}</OrderShipmentDate>
                    <AppointmentDate>{xlCarrierCustomerOrderBusinessResult.AppointmentDate:o}</AppointmentDate>
                    <AppointmentDateMax>{xlCarrierCustomerOrderBusinessResult.AppointmentDateMax:o}</AppointmentDateMax>
                    <Expeditor>
                      <CompanyName>{xlCarrierCustomerOrderBusinessResult.Expeditor.CompanyName}</CompanyName>
                      <LastName>{xlCarrierCustomerOrderBusinessResult.Expeditor.LastName}</LastName>
                      <FirstName>{xlCarrierCustomerOrderBusinessResult.Expeditor.FirstName}</FirstName>
                      <Address1>{xlCarrierCustomerOrderBusinessResult.Expeditor.Address1}</Address1>
                      <Address2>{xlCarrierCustomerOrderBusinessResult.Expeditor.Address2}</Address2>
                      <Address3>{xlCarrierCustomerOrderBusinessResult.Expeditor.Address3}</Address3>
                      <City>{xlCarrierCustomerOrderBusinessResult.Expeditor.City}</City>
                      <PostalCode>{xlCarrierCustomerOrderBusinessResult.Expeditor.PostalCode}</PostalCode>
                      <CountryCode>{xlCarrierCustomerOrderBusinessResult.Expeditor.CountryCode}</CountryCode>
                      <State>{xlCarrierCustomerOrderBusinessResult.Expeditor.State}</State>
                      <PhoneNumber>{xlCarrierCustomerOrderBusinessResult.Expeditor.PhoneNumber}</PhoneNumber>
                    </Expeditor>
                    <Description>{xlCarrierCustomerOrderBusinessResult.Description}</Description>
                    <InvoiceDocumentId>{xlCarrierCustomerOrderBusinessResult.InvoiceDocumentId}</InvoiceDocumentId>
                    <Parameters>
                      {string.Join("", xlCarrierCustomerOrderBusinessResult.Parameters.Select(p => $@"
                        <XLParameterBusinessEntity>
                          <ParameterName>{p.ParameterName}</ParameterName>
                          <ParameterValue>{p.ParameterValue}</ParameterValue>
                        </XLParameterBusinessEntity>"))}
                    </Parameters>
                    <EstablishmentBackId>{xlCarrierCustomerOrderBusinessResult.EstablishmentBackId}</EstablishmentBackId>
                    <ExternalNumber>{xlCarrierCustomerOrderBusinessResult.ExternalNumber}</ExternalNumber>
                  </xlCarrierCustomerOrderBusinessEntity>
                  <xlCarrierShippingServiceBusinessEntity>
                    <CarrierId>{xlCarrierShippingServiceBusinessResult.CarrierId}</CarrierId>
                    <CarrierServiceId>{xlCarrierShippingServiceBusinessResult.CarrierServiceId}</CarrierServiceId>
                    <CarrierServiceCode>{xlCarrierShippingServiceBusinessResult.CarrierServiceCode}</CarrierServiceCode>
                    <CarrierServiceOptionCode>{xlCarrierShippingServiceBusinessResult.CarrierServiceOptionCode}</CarrierServiceOptionCode>
                  </xlCarrierShippingServiceBusinessEntity>
                  <parcelFormat>{parcelFormat}</parcelFormat>
                  <xlCarrierPackBusinessEntities>
                    <Weight>{xLCarrierPackBusinessResult.Weight}</Weight>
                    <WeightTransmittedToCarrier>{xLCarrierPackBusinessResult.WeightTransmittedToCarrier}</WeightTransmittedToCarrier>
                    <Volume>{xLCarrierPackBusinessResult.Volume}</Volume>
                    <Width>{xLCarrierPackBusinessResult.Width}</Width>
                    <Height>{xLCarrierPackBusinessResult.Height}</Height>
                    <Length>{xLCarrierPackBusinessResult.Length}</Length>
                    <InsuranceAmount>{xLCarrierPackBusinessResult.InsuranceAmount}</InsuranceAmount>
                    <DangerousGoods>{xLCarrierPackBusinessResult.DangerousGoods}</DangerousGoods>
                    <CashOnDeliveryAmount>{xLCarrierPackBusinessResult.CashOnDeliveryAmount}</CashOnDeliveryAmount>
                    <OrderPackNumber>{xLCarrierPackBusinessResult.OrderPackNumber}</OrderPackNumber>
                    <PackRetails>
                      {string.Join("", xLCarrierPackBusinessResult.PackRetails.Select(r => $@"
                        <XLCarrierPackRetailBusinessEntity>
                          <Code>{r.Code}</Code>
                          <Label>{r.Label}</Label>
                          <Quantity>{r.Quantity}</Quantity>
                          <DangerousGoods>{r.DangerousGoods}</DangerousGoods>
                          <OriginCountry>{r.OriginCountry}</OriginCountry>
                          <CustomsNomenclature>{r.CustomsNomenclature}</CustomsNomenclature>
                          <OrderLineNumber>{r.OrderLineNumber}</OrderLineNumber>
                          <UnitPrice>{r.UnitPrice}</UnitPrice>
                          <DiscountedUnitPrice>{r.DiscountedUnitPrice}</DiscountedUnitPrice>
                          <TvaRate>{r.TvaRate}</TvaRate>
                          <UnitWeight>{r.UnitWeight}</UnitWeight>
                          <DangerousIdentificationNumber>{r.DangerousIdentificationNumber}</DangerousIdentificationNumber>
                          <DangerousRiskSymbol>{r.DangerousRiskSymbol}</DangerousRiskSymbol>
                          <DangerousTechnicalName>{r.DangerousTechnicalName}</DangerousTechnicalName>
                          <DangerousPackingInstruction>{r.DangerousPackingInstruction}</DangerousPackingInstruction>
                        </XLCarrierPackRetailBusinessEntity>"))}
                    </PackRetails>
                  </xlCarrierPackBusinessEntities>
                </CreateReturn>";

            ShipmentResult? shipmentCredentials = await GetShipmentCredentialsAsync(customerId, cancellationToken);
            Result result = await soapRequestService.SendAsync(
                baseUrl: baseUrl,
                serviceName: "CarrierParcel",
                actionName: "CreateReturn",
                bodyXml: body,
                username: shipmentCredentials?.Username,
                password: shipmentCredentials?.Password
            );
            return result;
        }

        public async Task<string> GetCustomerNameAsync(int customerId, CancellationToken cancellationToken = default)
        {
            string customerName = await repository.GetQuery<Customer>()
                .Where(x => x.CustomerId == customerId).Select(x => x.Name).FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

            return customerName;
        }

        public async Task<string> GetCustomerGuidAsync(int customerId, CancellationToken cancellationToken = default)
        {
            string customerGuid = await repository
                .GetQuery<Customer>()
                .Where(x => x.CustomerId == customerId)
                .Select(x => x.Guid)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

            return customerGuid;
        }

        public async Task<Result> WsShipmentPickupPointAsync(string pickupPointCode,
            string carrierServiceCode,
            string countryCode,
            int customerId,
            CancellationToken cancellationToken = default)
        {
            string baseUrl = configuration["SoapBaseUrls:WsShipment"]!;
            string body = $@" <Get xmlns=""{baseUrl}"">
                  <pickupPointCode> {pickupPointCode} </pickupPointCode>
                  <carrierServiceCode> {carrierServiceCode} </carrierServiceCode>
                  <countryCode> {countryCode} </countryCode>
                </Get>";

            ShipmentResult? shipmentCredentials = await GetShipmentCredentialsAsync(customerId, cancellationToken);
            Result result = await soapRequestService.SendAsync(
                baseUrl: baseUrl,
                serviceName: "PickupPoint",
                actionName: "Get",
                bodyXml: body,
                username: shipmentCredentials?.Username,
                password: shipmentCredentials?.Password
            );
            return result;
        }

        public async Task<Result> WsCartographySetCMSClosestPickUpPointAsync(string orderNumber, string customerGuid, string carrierCode, CartographyResult.DeliveryAddress deliveryAddress, int maxDistanceSetClosestPickupPoint, int customerId, CancellationToken cancellationToken = default)
        {
            string baseUrl = configuration["SoapBaseUrls:WsCartography"]!;
            string body = $@"<SetCMSClosestPickUpPoint xmlns=""{baseUrl}"">
                  <orderNumber>{orderNumber}</orderNumber>
                  <customerId>{customerGuid}</customerId>
                  <carrierServiceCode>{carrierCode}</carrierServiceCode>
                  <address>
                    <DeliveryAddressId>{deliveryAddress.DeliveryAddressId}</DeliveryAddressId>
                    <CustomerId>{deliveryAddress.CustomerId}</CustomerId>
                    <CustomerNumber>{deliveryAddress.CustomerNumber}</CustomerNumber>
                    <OrderNumber>{deliveryAddress.OrderNumber}</OrderNumber>
                    <Address1>{deliveryAddress.Address1}</Address1>
                    <City>{deliveryAddress.City}</City>
                    <ZipCode>{deliveryAddress.ZipCode}</ZipCode>
                    <LastName>{deliveryAddress.LastName}</LastName>
                    <FirstName>{deliveryAddress.FirstName}</FirstName>
                    <Address2>{deliveryAddress.Address2}</Address2>
                    <Address3>{deliveryAddress.Address3}</Address3>
                    <Country>{deliveryAddress.Country}</Country>
                    <Phone1>{deliveryAddress.Phone1}</Phone1>
                    <Phone2>{deliveryAddress.Phone2}</Phone2>
                    <Phone3>{deliveryAddress.Phone3}</Phone3>
                    <Email>{deliveryAddress.Email}</Email>
                    <CorporateName>{deliveryAddress.CorporateName}</CorporateName>
                    <DoorEntryCode>{deliveryAddress.DoorEntryCode}</DoorEntryCode>
                    <Stairwell>{deliveryAddress.Stairwell}</Stairwell>
                    <Floor>{deliveryAddress.Floor}</Floor>
                    <Date>{deliveryAddress.Date}</Date>
                    <TimeSlot>{deliveryAddress.TimeSlot}</TimeSlot>
                    <Comments>{deliveryAddress.Comments}</Comments>
                    <Province>{deliveryAddress.Province}</Province>
                    <FlagCompany>{deliveryAddress.FlagCompany}</FlagCompany>
                    <TourName>{deliveryAddress.TourName}</TourName>
                    <MobilePhone>{deliveryAddress.MobilePhone}</MobilePhone>
                    <PickupPointNumber>{deliveryAddress.PickupPointNumber}</PickupPointNumber>
                    <PickupPointNumberInitial>{deliveryAddress.PickupPointNumberInitial}</PickupPointNumberInitial>
                    <IdentityCardNumber>{deliveryAddress.IdentityCardNumber}</IdentityCardNumber>
                    <Siret>{deliveryAddress.Siret}</Siret>
                    <PickupPointAddress1></PickupPointAddress1>
                    <PickupPointAddress2></PickupPointAddress2>
                    <PickupPointZipCode></PickupPointZipCode>
                    <PickupPointCity></PickupPointCity>
                    <PickupPointCountry></PickupPointCountry>
                    <PickupPointName></PickupPointName>
                  </address>
                  <distanceLimit>{maxDistanceSetClosestPickupPoint}</distanceLimit>
                </SetCMSClosestPickUpPoint>";

            ShipmentResult? shipmentCredentials = await GetShipmentCredentialsAsync(customerId, cancellationToken);
            Result result = await soapRequestService.SendAsync(
                baseUrl: baseUrl,
                serviceName: "Services/mapprivate",
                actionName: "SetCMSClosestPickUpPoint",
                bodyXml: body,
                username: shipmentCredentials?.Username,
                password: shipmentCredentials?.Password
            );
            return result;
        }

        public async Task<Result> WsCartographyGetPickUpPointSelectionAsync(string token, int customerId, CancellationToken cancellationToken = default)
        {
            string baseUrl = configuration["SoapBaseUrls:WsCartography"]!;
            string body = $@"<GetPickUpPointSelection xmlns=""{baseUrl}"">
                  <token> {token} </token>
                </GetPickUpPointSelection>";

            ShipmentResult? shipmentCredentials = await GetShipmentCredentialsAsync(customerId, cancellationToken);
            Result result = await soapRequestService.SendAsync(
                baseUrl: baseUrl,
                serviceName: "Services/Map",
                actionName: "GetPickUpPointSelection",
                bodyXml: body,
                username: shipmentCredentials?.Username,
                password: shipmentCredentials?.Password
            );
            return result;
        }

        public async Task<Result> WsTrackingCreateTrackingPageShortLinkAsync(string orderNumber, int customerId, CancellationToken cancellationToken = default)
        {
            string baseUrl = configuration["SoapBaseUrls:WsTracking"]!;
            string soapNamespace = "http://wstracking.crossdesk.com";
            string body = $@"<CreateTrackingPageShortLink xmlns=""{soapNamespace}"">
                  <customerId>{customerId}</customerId>
                  <orderNumber>{orderNumber}</orderNumber>
                </CreateTrackingPageShortLink>";

            ShipmentResult? shipmentCredentials = await GetShipmentCredentialsAsync(customerId, cancellationToken);
            Result result = await soapRequestService.SendAsync(
                baseUrl: baseUrl,
                serviceName: "Services/PrivateTracking",
                actionName: "CreateTrackingPageShortLink",
                bodyXml: body,
                username: shipmentCredentials?.Username,
            password: shipmentCredentials?.Password,
                soapNamespace: soapNamespace
            );
            return result;
        }

        public string SerializeResult(object entity)
        {
            XmlSerializerNamespaces namespaces = new XmlSerializerNamespaces();
            namespaces.Add("mob", "http://mobile.crossdesk.com");

            XmlWriterSettings settings = new XmlWriterSettings
            {
                OmitXmlDeclaration = true,
                Indent = true
            };

            StringBuilder stringBuilder = new StringBuilder();
            using (StringWriter stringWriter = new StringWriter(stringBuilder))
            using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter, settings))
            {
                XmlSerializer serializer = new XmlSerializer(entity.GetType());
                serializer.Serialize(xmlWriter, entity, namespaces);
            }

            return stringBuilder.ToString();
        }

        public async Task<Result> WsBillingCalculatePackClaimCarrierAsync(List<PackClaimDeclarationResult> packClaimDeclarations, string orderNumber, int customerId, string env, CancellationToken cancellationToken = default)
        {
            StringBuilder packDeclarationXml = new StringBuilder();
            foreach (PackClaimDeclarationResult pack in packClaimDeclarations)
            {
                packDeclarationXml.AppendLine(CultureInfo.InvariantCulture, $@"
            <PackClaimDeclarationEntity>
                <PackNumber>{SecurityElement.Escape(pack.PackNumber)}</PackNumber>
                <DeclarationValue>{pack.DeclarationValue}</DeclarationValue>
                <CalculateCarrierValue>{pack.CalculateCarrierValue}</CalculateCarrierValue>
                <TrackingNumber>{SecurityElement.Escape(pack.TrackingNumber)}</TrackingNumber>
                <DeclaredAmount>{pack.DeclaredAmount}</DeclaredAmount>
                <CarrierAmount>{pack.CarrierAmount}</CarrierAmount>
            </PackClaimDeclarationEntity>");
            }

            string baseUrl = configuration["SoapBaseUrls:WsBilling"]!;
            string body = $@" <CalculatePackClaimCarrier xmlns=""{baseUrl}"">
                  <customerId>{customerId}</customerId>
                  <orderNumber>{SecurityElement.Escape(orderNumber)}</orderNumber>
                  <packClaimDeclaration>
                    {packDeclarationXml}
                  </packClaimDeclaration>
                  <platform>{SecurityElement.Escape(env)}</platform>
                </CalculatePackClaimCarrier>";

            ShipmentResult? shipmentCredentials = await GetShipmentCredentialsAsync(customerId, cancellationToken);
            Result result = await soapRequestService.SendAsync(
                baseUrl: baseUrl,
                serviceName: "BillingService",
                actionName: "CalculatePackClaimCarrier",
                bodyXml: body,
                username: shipmentCredentials?.Username,
                password: shipmentCredentials?.Password
            );
            return result;
        }

        public async Task<Result> WsBillingCarrierCompensationAsync(string trackingNumber, decimal amount, string login, string env, int customerId, CancellationToken cancellationToken = default)
        {
            string baseUrl = configuration["SoapBaseUrls:WsBilling"]!;
            string body = $@" <CarrierCompensation xmlns=""{baseUrl}"">
                  <trackingNumber>{trackingNumber}</trackingNumber>
                  <amount>{amount}</amount>
                  <login>{login}</login>
                  <platform>{env}</platform>
                </CarrierCompensation>";

            ShipmentResult? shipmentCredentials = await GetShipmentCredentialsAsync(customerId, cancellationToken);
            Result result = await soapRequestService.SendAsync(
                baseUrl: baseUrl,
                serviceName: "BillingService",
                actionName: "CarrierCompensation",
                bodyXml: body,
                username: shipmentCredentials?.Username,
                password: shipmentCredentials?.Password
            );
            return result;
        }

        public async Task<Result> WsDocumentGenerateCustomerAsync(Guid customerGuid, int customerId, string templateCode, string databaseName, string orderNumber, string[] parameters, string format, CancellationToken cancellationToken = default)
        {
            string baseUrl = configuration["SoapBaseUrls:WsDocument"]! + "/DynamicDocument.svc";

            string body = $@"<GenerateCustomer xmlns=""http://tempuri.org/"">
                              <customerId xmlns:q1=""http://schemas.microsoft.com/2003/10/Serialization/"">{customerGuid}</customerId>
                              <templateCode>{System.Security.SecurityElement.Escape(templateCode)}</templateCode>
                              <databaseName>{System.Security.SecurityElement.Escape(databaseName)}</databaseName>
                              <orderNumber>{System.Security.SecurityElement.Escape(orderNumber)}</orderNumber>
                              <parameters xmlns:q2=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                                {string.Join("", parameters.Select(p => $"<q2:string>{System.Security.SecurityElement.Escape(p)}</q2:string>"))}
                              </parameters>
                              <format>{System.Security.SecurityElement.Escape(format)}</format>
                            </GenerateCustomer>";


            ShipmentResult? shipmentCredentials = await GetShipmentCredentialsAsync(customerId, cancellationToken);
            Result result = await soapRequestService.SendAsync(
                baseUrl: baseUrl,
                serviceName: "",
                actionName: "GenerateCustomer",
                bodyXml: body,
                username: shipmentCredentials?.Username,
                password: shipmentCredentials?.Password,
                soapNamespace: "http://tempuri.org",
                soapActionOverride: "http://tempuri.org/IDynamicDocument/GenerateCustomer"
            );

            if (result.IsSuccess && result.Data is string soapXml)
            {
                Guid guid = await ExtractGenerateCustomerResultGuid(soapXml);
                result = Result.Success(guid);
            }
            return result;
        }

        public async Task<Guid> ExtractGenerateCustomerResultGuid(string soapXml)
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(soapXml);

            XmlNamespaceManager nsmgr = new XmlNamespaceManager(xmlDoc.NameTable);
            nsmgr.AddNamespace("s", "http://schemas.xmlsoap.org/soap/envelope/");
            nsmgr.AddNamespace("t", "http://tempuri.org/");

            XmlNode? resultNode = xmlDoc.SelectSingleNode("//t:GenerateCustomerResult", nsmgr);
            if (resultNode != null && Guid.TryParse(resultNode.InnerText, out Guid guid))
            {
                return guid;
            }
            Dictionary<string, string> errorParams = new Dictionary<string, string>
            {
                { "[element]", "GenerateCustomerResult" }
            };

            throw await customExceptionService.ThrowCustomExceptionAsync(
                ClientErrors.InvalidSoapResponseElement,
                errorParams
            );
            return Guid.NewGuid();
        }

        public async Task<Result> WsBillingCreateInvoiceRetailScheduledAsync(string surchargeCode, bool shipment, string username, string description, string orderNumber, decimal? price, string server, int customerId, string customerCode, CancellationToken cancellationToken = default)
        {
            if (price < 0)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PriceMustBePositive, cancellationToken);
            }
            string baseUrl = configuration["SoapBaseUrls:WsBilling"]!;
            price = price == null ? 0 : price.Value * -1;
            int typeInvoice = shipment ? 0 : 1;
            string body = $@" <CreateInvoiceRetailScheduled xmlns=""http://wsbilling.crossdesk.com/"">
                                  <invoiceRetailScheduledEntity>
                                    <SurchargeCode>{surchargeCode}</SurchargeCode>
                                    <BillingDate>{DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture)}</BillingDate>
                                    <CustomerCode>{customerCode}</CustomerCode>
                                    <OrderNumber>{orderNumber}</OrderNumber>
                                    <VAT>true</VAT>
                                    <CostHT>{(0m).ToString(CultureInfo.InvariantCulture)}</CostHT>
                                    <PriceHT>{price?.ToString(CultureInfo.InvariantCulture)}</PriceHT>
                                    <TypeInvoice>{typeInvoice}</TypeInvoice>
                                    <UserName>{username}</UserName>
                                    <Name>{description}</Name>
                                  </invoiceRetailScheduledEntity>
                                  <platform>{server}</platform>
                                </CreateInvoiceRetailScheduled>";

            ShipmentResult? shipmentCredentials = await GetShipmentCredentialsAsync(customerId, cancellationToken);
            Result result = await soapRequestService.SendAsync(
                baseUrl: baseUrl,
                serviceName: "BillingService",
                actionName: "CreateInvoiceRetailScheduled",
                bodyXml: body,
                username: shipmentCredentials?.Username,
                password: shipmentCredentials?.Password
            );
            return result;
        }

        public async Task<Result> WsShipmentDeclarePacksAsync(string username, string password, Guid carrierId, string collectName, string[] packsNumber, string expeditionNumber, CancellationToken cancellationToken)
        {
            string baseUrl = configuration["SoapBaseUrls:WsShipment"]!;
            string body = $@" <DeclarePacks xmlns=""{baseUrl}"">
                  <carrierId>{carrierId}</carrierId>
                  <collectName>{collectName}</collectName>
                  <packsNumber>
                    {string.Join("", packsNumber.Select(p => $"<string>{System.Security.SecurityElement.Escape(p)}</string>"))}
                  </packsNumber>
                  <expeditionNumber>{expeditionNumber}</expeditionNumber>
                </DeclarePacks>
                        ";

            Result result = await soapRequestService.SendAsync(
                baseUrl: baseUrl,
                serviceName: "PackageDeclaration",
                actionName: "DeclarePacks",
                bodyXml: body,
                username: username,
                password: password
            );
            return result;
        }

        public async Task<Result> RefreshCacheAsync(string key, CancellationToken cancellationToken)
        {
            if (key == AppConsts.CacheKeys.Localizations)
            {
                var localizations = await localizationService.GetLocalizationAsync(cancellationToken);
                await cacheService.SetAsync(key, localizations, cancellationToken);
                return Result.Success(message: $"{key} cache has been refreshed");
            }
            else if (key == AppConsts.CacheKeys.Menus)
            {
                var menus = await menuService.GetAllMenusAsync(cancellationToken);
                await cacheService.SetAsync(key, menus, cancellationToken);
                return Result.Success(message: $"{key} cache has been refreshed");
            }

            return Result.Failure(ClientErrors.InvalidCacheKey);
        }

        public async Task<Result> WsDocumentCreateAsync(Guid customerGuid, string documentTypeName, string documentFormatName, byte[] content, int customerId, CancellationToken cancellationToken = default)
        {
            string baseUrl = configuration["SoapBaseUrls:WsDocument"]!;

            string body = $@"<Create xmlns=""{baseUrl}"">
                  <customerId>{customerGuid}</customerId>
                  <documentTypeName>{documentTypeName}</documentTypeName>
                  <documentFormatName>{documentFormatName}</documentFormatName>
                  <content>{Convert.ToBase64String(content)}</content>
                </Create>";


            ShipmentResult? shipmentCredentials = await GetShipmentCredentialsAsync(customerId, cancellationToken);
            Result result = await soapRequestService.SendAsync(
                baseUrl: baseUrl,
                serviceName: "Document",
                actionName: "Create",
                bodyXml: body,
                username: shipmentCredentials?.Username,
                password: shipmentCredentials?.Password
            );

            if (result.IsSuccess && result.Data is string soapXml)
            {
                result = Result.Success(ExtractGuidFromSoap(soapXml, "CreateResult", baseUrl));
            }
            return result;
        }

        public async Task<Result> GenerateGiftCardAsync(Guid customerGuid, int customerId, string orderNumber, string databaseName, CancellationToken token)
        {
            string baseUrl = configuration["SoapBaseUrls:WsDocument"]! + "/SpecificDocument.svc";
            string body = $@"<GenerateGiftCard xmlns=""http://tempuri.org/"">
                              <customerId xmlns:q1=""http://schemas.microsoft.com/2003/10/Serialization/"">{customerGuid}</customerId>
                              <databaseName>{System.Security.SecurityElement.Escape(databaseName)}</databaseName>
                              <orderNumber>{System.Security.SecurityElement.Escape(orderNumber)}</orderNumber>
                            </GenerateGiftCard>";

            ShipmentResult? shipmentCredentials = await GetShipmentCredentialsAsync(customerId, token);
            Result result = await soapRequestService.SendAsync(
                baseUrl: baseUrl,
                serviceName: "",
                actionName: "GenerateGiftCard",
                bodyXml: body,
                username: shipmentCredentials?.Username,
                password: shipmentCredentials?.Password,
                soapNamespace: "http://tempuri.org",
                soapActionOverride: "http://tempuri.org/ISpecificDocument/GenerateGiftCard"
            );

            if (result.IsSuccess && result.Data is string soapXml)
            {
                Guid guid = await ExtractGenerateCustomerResultGuid(soapXml);
                result = Result.Success(guid);
            }
            return result;
        }

        public async Task<Result> DownloadAsync(Guid customerGuid, int customerId, string documentFormatName, string orderNumber, string url, CancellationToken token)
        {
            string baseUrl = configuration["SoapBaseUrls:WsDocument"]! + "/downloadDocument.svc";
            string body = $@"<Download xmlns=""http://tempuri.org/"">
                              <customerId xmlns:q1=""http://schemas.microsoft.com/2003/10/Serialization/"">{customerGuid}</customerId>
                              <documentFormatName>{System.Security.SecurityElement.Escape(documentFormatName)}</documentFormatName>
                              <orderNumber>{System.Security.SecurityElement.Escape(orderNumber)}</orderNumber>
                              <url>{System.Security.SecurityElement.Escape(url)}</url>
                            </Download>";

            ShipmentResult? shipmentCredentials = await GetShipmentCredentialsAsync(customerId, token);
            Result result = await soapRequestService.SendAsync(
                baseUrl: baseUrl,
                serviceName: "",
                actionName: "Download",
                bodyXml: body,
                username: shipmentCredentials?.Username,
                password: shipmentCredentials?.Password,
                soapNamespace: "http://tempuri.org",
                soapActionOverride: "http://tempuri.org/IDownloadDocument/Download"
            );

            if (result.IsSuccess && result.Data is string soapXml)
            {
                Guid guid = await ExtractGenerateCustomerResultGuid(soapXml);
                result = Result.Success(guid);
            }
            return result;
        }

        public async Task<List<GetZoneResult>> GetZonesCacheAsync(CancellationToken cancellationToken)
        {
            string key = AppConsts.CacheKeys.Countries;
            List<GetZoneResult>? zones = await cacheService
                .GetOrSetAsync<List<GetZoneResult>>(key,
                async token => await GetZonesAsync(token), token: cancellationToken) ?? [];
            return zones;
        }

        private static Guid ExtractGuidFromSoap(string soapXml, string resultNodeName, string? ns = null)
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(soapXml);

            XmlNamespaceManager nsmgr = new XmlNamespaceManager(xmlDoc.NameTable);
            nsmgr.AddNamespace("s", "http://schemas.xmlsoap.org/soap/envelope/");

            nsmgr.AddNamespace("ns", ns ?? "http://tempuri.org/");

            XmlNode? resultNode = xmlDoc.SelectSingleNode($"//ns:{resultNodeName}", nsmgr);
            if (resultNode != null && Guid.TryParse(resultNode.InnerText, out var guid))
            {
                return guid;
            }

            throw new Exception($"Invalid SOAP response: Cannot parse {resultNodeName}.");
        }

        private async Task<List<GetZoneResult>> GetZonesAsync(CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Zone>()
                .Select(x => new GetZoneResult
                {
                    ZoneId = x.ZoneId,
                    Label = x.Label
                })
                .ToListAsync(cancellationToken);
        }
        public async Task<List<WarehouseListResult>> GetAllWarehouseListAsync(CancellationToken cancellationToken)
        {
            string key = AppConsts.CacheKeys.Warehouse;
            List<WarehouseListResult>? warehouse = await cacheService
                .GetOrSetAsync<List<WarehouseListResult>>(key,
                async token => await GetWarehouseListAsync(token), token: cancellationToken) ?? [];
            return warehouse;
        }
        private async Task<List<WarehouseListResult>> GetWarehouseListAsync(CancellationToken cancellationToken)
        {
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            string sql = string.Format(null, CompositeFormat.Parse(QuickAccessQueries.SQL_GET_WAREHOUSE_LIST), login);
            return await repository.GetSqlQuery<WarehouseListResult>(sql).ToListAsync(cancellationToken);
        }
    }
}
