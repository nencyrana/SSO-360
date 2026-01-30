using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.EasyColis.GetCollectes;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Infrastructure.Utilities;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Xml.Linq;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class WsShipmentService(ISoapRequestService soapRequestService,
        IConfiguration configuration) : IWsShipmentService
    {
        string url = configuration["SoapBaseUrls:WsShipment"]!;
        public async Task<Result> DeclarePacksAsync(DeclarePacksSoapRequest request)
        {
            string packsNumbersXml = string.Join("",
                request!.PacksNumbers.Select(p => $"<string>{p}</string>"));

            var bodyXml = $@"<DeclarePacks xmlns=""http://wsshipment.crossdesk.com/"">
                            <carrierId>{request.CarrierId}</carrierId>
                            <collectName>{request.CollectName}</collectName>
                            <packsNumber>
                                {packsNumbersXml}
                            </packsNumber>
                            <expeditionNumber>{request.ExpeditionNumber}</expeditionNumber>
                        </DeclarePacks>";

            Result result = await soapRequestService.SendAsync(
               baseUrl: url,
               serviceName: "PackageDeclaration",
               actionName: "DeclarePacks",
               bodyXml: bodyXml,
               username: request.UserName,
               password: request.Password
           );

            return result;
        }

        public async Task<List<XLCollectionReturnV2Result>> GetAvailableSlotsV2Async(
            ShipmentResult shipmentResult,
            AvailableSlotsV2SoapRequest availableSlotsV2SoapRequest,
            EstablishmentResult establishment,
            short type, CancellationToken ctx)
        {

            var bodyXml = $@" <GetAvailableSlotsV2 xmlns=""http://wsshipment.crossdesk.com/"">
                      <establishmentCollect>
                        <CompanyName>{establishment.Name}</CompanyName>
                        <Address1>{establishment.Address1}</Address1>
                        <Address2>{establishment.Address2}</Address2>
                        <Address3>{establishment.Address3}</Address3>
                        <PostalCode>{establishment.PostalCode}</PostalCode>
                        <City>{establishment.City}</City>
                        <CountryCode>{establishment.CountryCode}</CountryCode>
                        <ContactName>{establishment.ContactName}</ContactName>
                        <PhoneNumber>{establishment.PhoneNumber}</PhoneNumber>
                      </establishmentCollect>
                      <availableSlotsRequestEntityV2>
                        <CarrierCode>{availableSlotsV2SoapRequest.CarrierCode}</CarrierCode>
                        <PickupDate>{availableSlotsV2SoapRequest.PickupDate.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture)}</PickupDate>
                        <TotalQuantity>{availableSlotsV2SoapRequest.TotalQuantity}</TotalQuantity>
                        <TotalWeight>{availableSlotsV2SoapRequest.TotalWeight}</TotalWeight>
                        <SpecialInstruction>{availableSlotsV2SoapRequest.SpecialInstruction}</SpecialInstruction>
                        <BrandId>{availableSlotsV2SoapRequest.BrandId}</BrandId>
                      </availableSlotsRequestEntityV2>
                      <type>{type}</type>
                    </GetAvailableSlotsV2>";

            Result result = await soapRequestService.SendAsync(
               baseUrl: url,
               serviceName: "Collect",
               actionName: "GetAvailableSlotsV2",
               bodyXml: bodyXml,
               username: shipmentResult.Username,
               password: shipmentResult.Password
           );

            if (result.IsFailure || result.Data == null)
                throw CustomExceptionHelper.ThrowCustomException(result.Error);

            XDocument doc = XDocument.Parse(result.Data.ToString());
            XNamespace ns = "http://wsshipment.crossdesk.com/";

            var data = doc.Descendants(ns + "XLCollectionReturnV2")
                .Select(x => new XLCollectionReturnV2Result
                {
                    CollectTemporaryId = Guid.Parse(x.Element(ns + "CollectTemporaryId").Value),
                    CollectionTimeStart = DateTime.Parse(x.Element(ns + "CollectionTimeStart").Value),
                    CollectionTimeEnd = DateTime.Parse(x.Element(ns + "CollectionTimeEnd").Value)
                })
                .ToList();

            return data;
        }

        public async Task<CollectRetailResult> CreateCollectAsync(ShipmentResult shipmentResult, Guid collectTemporaryId, short type)
        {
            string bodyXml = @$" <CreateCollectV2 xmlns=""http://wsshipment.crossdesk.com/"">
                                  <collectTemporary>
                                    <CollectTemporaryId>{collectTemporaryId}</CollectTemporaryId>
                                  </collectTemporary>
                                  <type>{type}</type>
                                </CreateCollectV2>";

            Result result = await soapRequestService.SendAsync(
               baseUrl: url,
               serviceName: "Collect",
               actionName: "CreateCollectV2",
               bodyXml: bodyXml,
               username: shipmentResult.Username,
               password: shipmentResult.Password
           );

            if (result.IsFailure || result.Data == null)
                throw CustomExceptionHelper.ThrowCustomException(result.Error);

            XDocument doc = XDocument.Parse(result.Data.ToString());
            XNamespace ns = "http://wsshipment.crossdesk.com/";

            Guid collectId = Guid.Parse(doc.Descendants(ns + "CollectId").First().Value);

            CollectRetailResult collectRetail = await GetCollectV2Async(shipmentResult, collectId);
            return collectRetail;
        }

        public async Task<CollectRetailResult> GetCollectV2Async(ShipmentResult shipmentResult, Guid collectId)
        {
            string bodyXml = $@"<GetCollectV2 xmlns=""http://wsshipment.crossdesk.com/"">
                      <collectCreationEntityV2>
                        <CollectId>{collectId}</CollectId>
                      </collectCreationEntityV2>
                    </GetCollectV2>";

            Result result = await soapRequestService.SendAsync(
               baseUrl: url,
               serviceName: "Collect",
               actionName: "GetCollectV2",
               bodyXml: bodyXml,
               username: shipmentResult.Username,
               password: shipmentResult.Password
           );

            if (result.IsFailure || result.Data == null)
                throw CustomExceptionHelper.ThrowCustomException(result.Error);

            XDocument doc = XDocument.Parse(result.Data.ToString());
            XNamespace ns = "http://wsshipment.crossdesk.com/";

            var resultNode = doc.Descendants(ns + "GetCollectV2Result").FirstOrDefault();
            if (resultNode != null)
            {
                var collect = new CollectRetailResult
                {
                    CollectId = Guid.Parse(resultNode.Element(ns + "CollectId")?.Value ?? Guid.Empty.ToString()),
                    CustomerId = Guid.Parse(resultNode.Element(ns + "CustomerId")?.Value ?? Guid.Empty.ToString()),
                    CollectNumber = resultNode.Element(ns + "CollectNumber")?.Value,
                    StartDate = DateTime.Parse(resultNode.Element(ns + "StartDate")?.Value ?? DateTime.MinValue.ToString()),
                    EndDate = DateTime.Parse(resultNode.Element(ns + "EndDate")?.Value ?? DateTime.MinValue.ToString()),
                    CarrierServiceCode = resultNode.Element(ns + "CarrierServiceCode")?.Value,
                    Quantity = int.Parse(resultNode.Element(ns + "Quantity")?.Value ?? "0"),
                    Weight = decimal.Parse(resultNode.Element(ns + "Weight")?.Value ?? "0"),
                    Type = short.Parse(resultNode.Element(ns + "Type")?.Value ?? "0"),
                    ContactName = resultNode.Element(ns + "ContactName")?.Value,
                    CompanyName = resultNode.Element(ns + "CompanyName")?.Value,
                    Address1 = resultNode.Element(ns + "Address1")?.Value,
                    Address2 = resultNode.Element(ns + "Address2")?.Value,
                    Address3 = resultNode.Element(ns + "Address3")?.Value,
                    ZipCode = resultNode.Element(ns + "ZipCode")?.Value,
                    City = resultNode.Element(ns + "City")?.Value,
                    CountryCode = resultNode.Element(ns + "CountryCode")?.Value,
                    PhoneNumber = resultNode.Element(ns + "PhoneNumber")?.Value,
                    Billed = short.Parse(resultNode.Element(ns + "Billed")?.Value ?? "0"),
                    BrandId = Guid.Parse(resultNode.Element(ns + "BrandId")?.Value ?? Guid.Empty.ToString()),
                    UserId = Guid.Parse(resultNode.Element(ns + "UserId")?.Value ?? Guid.Empty.ToString()),
                    SpecialInstruction = resultNode.Element(ns + "SpecialInstruction")?.Value
                };

                return collect;
            }

            return null;
        }

        public async Task<Result> CancelCollectV2Async(ShipmentResult credentials, Guid collectTemporaryId, short type)
        {
            string bodyXml = @$" <CancelCollectV2 xmlns=""http://wsshipment.crossdesk.com/"">
                                  <collectTemporary>
                                    <CollectTemporaryId>{collectTemporaryId}</CollectTemporaryId>
                                  </collectTemporary>
                                  <type>{type}</type>
                                </CancelCollectV2>";


            Result result = await soapRequestService.SendAsync(
              baseUrl: url,
              serviceName: "Collect",
              actionName: "CancelCollectV2",
              bodyXml: bodyXml,
              username: credentials.Username,
              password: credentials.Password
          );

            return result;
        }
    }
}
