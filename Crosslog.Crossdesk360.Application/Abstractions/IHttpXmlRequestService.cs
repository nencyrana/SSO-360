using Crosslog.Crossdesk360.Common.Shared;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IHttpXmlRequestService
    {
        Task<Result> GetXmlAsync(string url, Dictionary<string, string>? queryParams = null);
    }
}
