using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using System.Net;
using System.Xml;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class HttpXmlRequestService(IHttpClientFactory httpClientFactory, ICustomExceptionService customExceptionService) : IHttpXmlRequestService
    {
        public async Task<Result> GetXmlAsync(string url, Dictionary<string, string>? queryParams = null)
        {
            HttpClient httpClient = httpClientFactory.CreateClient();

            // Append query params if provided
            if (queryParams != null && queryParams.Count > 0)
            {
                string query = string.Join("&", queryParams.Select(kvp => $"{WebUtility.UrlEncode(kvp.Key)}={WebUtility.UrlEncode(kvp.Value)}"));
                url += (url.Contains("?") ? "&" : "?") + query;
            }

            using HttpResponseMessage response = await httpClient.GetAsync(url);

            string content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
                throw await customExceptionService.ThrowCustomExceptionAsync(new Error(response.StatusCode.ToString(), content, (int)response.StatusCode));

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(content);

            return Result.Success(xmlDoc);
        }
    }
}
