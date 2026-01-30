using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.ReopenCustomerReturn
{
    public class ReopenCustomerReturnHandler(
     IReturnService returnService,
     IHelperService helperService,
     ILogger<ReopenCustomerReturnHandler> logger)
     : IRequestHandler<ReopenCustomerReturnCommand, Result>
    {
        public async Task<Result> Handle(ReopenCustomerReturnCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await returnService.ReopenCustomerReturnAsync(
                    request.ReturnNumber,
                    request.Login,
                    cancellationToken);

                return Result.Success();
            }, logger);
        }
    }

}
