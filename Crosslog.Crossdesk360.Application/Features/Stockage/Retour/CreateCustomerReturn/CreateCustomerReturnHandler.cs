using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.CreateCustomerReturn
{
    public class CreateCustomerReturnHandler(
    IReturnService returnService,
    IHelperService helperService,
    ILogger<CreateCustomerReturnHandler> logger)
    : IRequestHandler<CreateCustomerReturnCommand, Result>
    {
        public async Task<Result> Handle(CreateCustomerReturnCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                return await returnService.CreateCustomerReturnAsync(
                    request.OrderReturnResult,
                    request.CustomerId,
                    request.Login,
                    cancellationToken);
            }, logger);
        }
    }
}
