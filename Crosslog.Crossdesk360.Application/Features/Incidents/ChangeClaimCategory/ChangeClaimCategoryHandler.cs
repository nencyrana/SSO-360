using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.ChangeClaimCategory
{
    public class ChangeClaimCategoryHandler(IIncidentService incidentService, IHelperService helperService, ILogger<ChangeClaimCategoryHandler> logger)
        : IRequestHandler<ChangeClaimCategoryCommand, Result>
    {
        public async Task<Result> Handle(ChangeClaimCategoryCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await incidentService.ChangeClaimCategoryAsync(request.ClaimId, request.CategoryId, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
