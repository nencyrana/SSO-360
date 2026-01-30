using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.TriColis.ValidateTriClick
{
    public class ValidateTriClickHandler(
     ITriColisService triColisService,
     IHelperService helperService,
     ILogger<ValidateTriClickHandler> logger)
     : IRequestHandler<ValidateTriClickCommand, Result>
    {
        public async Task<Result> Handle(ValidateTriClickCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await triColisService.ValidateTriClickAsync(
                    request.ColisText,
                    request.ZoneParam,
                    request.ZoneText,
                    request.CarrierText,
                    request.PickPointNumber,
                    cancellationToken);

                return Result.Success();
            }, logger);
        }
    }
}
