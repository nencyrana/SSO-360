using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.CrossDocking.GenerateCrossdocking
{
    public class GenerateCrossdockingHandler(
     ICrossDockingService crossdockingService,
     IHelperService helperService,
     ILogger<GenerateCrossdockingHandler> logger)
     : IRequestHandler<GenerateCrossdockingCommand, Result>
    {
        public async Task<Result> Handle(GenerateCrossdockingCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await crossdockingService.GenerateCrossdockingAsync(
                    request.SupplyOrderNumber,
                    cancellationToken);

                return Result.Success();
            }, logger);
        }
    }

}
