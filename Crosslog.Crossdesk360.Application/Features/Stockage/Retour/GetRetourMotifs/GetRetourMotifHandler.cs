using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetRetourMotifs
{
    public class GetRetourMotifHandler(
    IReturnService retourMotifService,
    IHelperService helperService,
    ILogger<GetRetourMotifHandler> logger)
    : IRequestHandler<GetRetourMotifQuery, Result>
    {
        public async Task<Result> Handle(GetRetourMotifQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var results = await retourMotifService.GetRetourMotifAsync(request.GetMotiveActive, cancellationToken);
                return Result.Success(results);
            }, logger);
        }
    }
}
