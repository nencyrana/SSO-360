using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Declaration.TruckTextChanged
{
    public class TruckTextChangedHandler(
     IDeclarationService declarationService,
     IHelperService helperService,
     ILogger<TruckTextChangedHandler> logger)
     : IRequestHandler<TruckTextChangedCommand, Result>
    {
        public async Task<Result> Handle(TruckTextChangedCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var data = await declarationService.TruckTextChangedAsync(
                    request.TruckTxt,
                    request.TruckLicensePlateTxt,
                    request.TruckLicenseSealNumberTxt,
                    request.PrintName,
                    cancellationToken);

                return Result.Success(data);
            }, logger);
        }
    }

}
