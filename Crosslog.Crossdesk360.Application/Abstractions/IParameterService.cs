using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IParameterService
    {
        Task<Dictionary<ParameterName, string>> GetParametersAsync(Guid customerGuid, Guid brandGuid, CancellationToken cancellationToken);
    }
}
