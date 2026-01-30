using Crosslog.Crossdesk360.Domain.Models.CrossFlow;
using System.Xml;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface ICrossPrestashopService
    {
        Task<XmlDocument> GetDataPrestashopAsync(string entityName, string filter, CustomerCrossFlow customer, CancellationToken cancellationToken);
    }
}
