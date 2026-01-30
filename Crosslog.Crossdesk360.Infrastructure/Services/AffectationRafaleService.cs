using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.AffectationRafale;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class AffectationRafaleService(IGlobalCustomerRepository repository, 
        ICustomExceptionService customExceptionService) : IAffectationRafaleService
    {
        public async Task<bool> AllocateBurstToBoxAsync(UpdateBurstBoxCommand command, CancellationToken cancellationToken)
        {
            int affectedRows = await repository.GetQuery<Burst>().Where(x => x.BurstId == command.BurstId)
                .ExecuteUpdateAsync(x => x.SetProperty(s => s.BoxNumber, command.BoxNumber), cancellationToken);
            if(affectedRows == 0)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string> { { "[burstId]", command.BurstId.ToString(CultureInfo.InvariantCulture) } };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstNotFound, errorParams, cancellationToken);
            }
            return affectedRows == 1;
        }
    }
}
