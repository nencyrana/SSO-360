using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Domain.Models.CrossFlow;
using Crosslog.Crossdesk360.Domain.Shared;
using Microsoft.EntityFrameworkCore;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class ParameterService(ICrossFlowRepository repository) : IParameterService
    {
        public async Task<Dictionary<ParameterName, string>> GetParametersAsync(Guid customerGuid, Guid brandGuid, CancellationToken cancellationToken)
        {
            List<CustomerParameterValueCrossFlow> parameters = await repository.GetQuery<CustomerParameterValueCrossFlow>().Include(v => v.CustomerParameter)
            .Where(v => v.CustomerId == customerGuid &&
                        (v.BrandId == null || v.BrandId == brandGuid))
            .ToListAsync(cancellationToken);

            Dictionary<ParameterName, string> dicoParameters = new();

            foreach (CustomerParameterValueCrossFlow paramValue in parameters)
            {
                if (Enum.TryParse<ParameterName>(paramValue.CustomerParameter!.Code, out var paramName))
                {
                    dicoParameters[paramName] = paramValue.Value;
                }
            }

            return dicoParameters;
        }
    }
}
