using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using DocumentFormat.OpenXml.Bibliography;
using System.Net;
using System.Text;
using System.Xml;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class SoapRequestService : ISoapRequestService
    {
        private readonly IHttpClientFactory httpClientFactory;

        public SoapRequestService(IHttpClientFactory httpClientFactory)
        {
            this.httpClientFactory = httpClientFactory;
        }

        public async Task<Result> SendAsync(string baseUrl, string serviceName, string actionName, string bodyXml, string? username = null, string? password = null, string? soapNamespace = null, string? soapActionOverride = null)
        {
            var envelope = $@"<?xml version=""1.0"" encoding=""utf-8""?>
        <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance""
                       xmlns:xsd=""http://www.w3.org/2001/XMLSchema""
                       xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
            {(username != null && password != null ? $@"
            <soap:Header>
                <AuthenticationHeader xmlns=""{soapNamespace ?? baseUrl}/"">
                    <Username>{username}</Username>
                    <Password>{password}</Password>
                </AuthenticationHeader>
            </soap:Header>" : "")}
            <soap:Body>
                {bodyXml}
            </soap:Body>
        </soap:Envelope>";

            var content = new StringContent(envelope, Encoding.UTF8, "text/xml");
            content.Headers.Clear();
            content.Headers.Add("Content-Type", "text/xml; charset=utf-8");
            //content.Headers.Add("SOAPAction", $"\"{baseUrl}/{actionName}\"");
            var soapAction = soapActionOverride ?? $"{(baseUrl).TrimEnd('/')}/{actionName}";
            content.Headers.Add("SOAPAction", $"\"{soapAction}\"");

            //var url = $"{baseUrl}/{serviceName}.asmx";
            var url = baseUrl.EndsWith(".asmx") || baseUrl.EndsWith(".svc") ? baseUrl : $"{baseUrl}/{serviceName}.asmx";
            var httpClient = httpClientFactory.CreateClient(GetClientKeyFromBaseUrl(baseUrl));

            var response = await httpClient.PostAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                string errorMessage;
                try
                {
                    var xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(responseContent);

                    var ns = new XmlNamespaceManager(xmlDoc.NameTable);
                    ns.AddNamespace("soap", "http://schemas.xmlsoap.org/soap/envelope/");

                    var faultNode = xmlDoc.SelectSingleNode("//soap:Fault/faultstring", ns);
                    errorMessage = faultNode?.InnerText ?? "Unknown SOAP error";
                }
                catch (Exception ex)
                {
                    errorMessage = ex.Message;
                }

                return Result.Failure(new Error("500", errorMessage, (int)HttpStatusCode.InternalServerError));
            }

            return Result.Success(responseContent);
        }

        private string GetClientKeyFromBaseUrl(string baseUrl)
        {
            return baseUrl switch
            {
                var url when url.Contains("wsshipment") => "WsShipment",
                var url when url.Contains("wsdocument") => "WsDocument",
                var url when url.Contains("printer") => "WsPrinter",
                var url when url.Contains("cartography") => "WsCartography",
                var url when url.Contains("tracking") => "WsTracking",
                var url when url.Contains("wsbilling") => "WsBilling",
                _ => throw new InvalidOperationException("Unknown base URL")
            };
        }
    }

}
