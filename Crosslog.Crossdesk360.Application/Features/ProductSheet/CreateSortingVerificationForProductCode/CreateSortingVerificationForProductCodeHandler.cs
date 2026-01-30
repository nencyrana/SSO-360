using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.CreateSortingVerificationForProductCode
{
    public class CreateSortingVerificationForProductCodeHandler(
     IReturnService returnService,
     IHelperService helperService,
     ILogger<CreateSortingVerificationForProductCodeHandler> logger)
     : IRequestHandler<CreateSortingVerificationForProductCodeCommand, Result>
    {
        public async Task<Result> Handle(CreateSortingVerificationForProductCodeCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await returnService.CreateSortingVerificationForProductCodeAsync(
                    request.ProductCode,
                    request.Type,
                    request.Origin,
                    cancellationToken);

                return Result.Success();
            }, logger);
        }
    }

}
