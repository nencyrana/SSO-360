using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Crosslog.Crossdesk360.Common.Shared;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface ISoapRequestService
    {
        Task<Result> SendAsync(string baseUrl, string serviceName, string actionName, string bodyXml, string? username = null, string? password = null, string? soapNamespace = null, string? soapActionOverride = null);
    }

}
