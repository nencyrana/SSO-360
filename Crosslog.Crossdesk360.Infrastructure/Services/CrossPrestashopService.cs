using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Models.CrossFlow;
using Crosslog.Crossdesk360.Domain.Shared;
using System.Xml;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class CrossPrestashopService(IParameterService parameterService, IUserContext userContext, IHttpXmlRequestService httpXmlRequestService): ICrossPrestashopService
    {
        public async Task<XmlDocument?> GetDataPrestashopAsync(string entityName, string filter, CustomerCrossFlow customer, CancellationToken cancellationToken)
        {
            Dictionary<ParameterName, string> customerParameters = await parameterService.GetParametersAsync(userContext.CustomerGuid, Guid.NewGuid(), cancellationToken);

            string baseUrl = $"{customer.PrestashopWebServiceUrl}/{entityName}";

            Dictionary<string, string> queryParams = new Dictionary<string, string>();

            if (!string.IsNullOrEmpty(filter) || entityName is "products" or "orders")
                queryParams["display"] = "full" + (filter ?? "");

            if (customerParameters.TryGetValue(ParameterName.OvhHostManagement, out string? ovh) && ovh == "1")
                queryParams["ws_key"] = customer.PrestashopWebServiceKey;

            Result result = await httpXmlRequestService.GetXmlAsync(baseUrl, queryParams);
            if (result.IsSuccess && result.Data != null)
                return (XmlDocument)result.Data;
            return null;
        }
    }
}
