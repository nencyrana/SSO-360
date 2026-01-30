using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.UpdateCustomerReturn
{
    public class UpdateCustomerReturnHandler(
    IReturnService returnService,
    IHelperService helperService,
    ILogger<UpdateCustomerReturnHandler> logger)
    : IRequestHandler<UpdateCustomerReturnCommand, Result>
    {
        public async Task<Result> Handle(UpdateCustomerReturnCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await returnService.UpdateCustomerReturnAsync(
                    request.OrderReturnResult,
                    request.Login,
                    cancellationToken);

                return Result.Success();
            }, logger);
        }
    }

}
