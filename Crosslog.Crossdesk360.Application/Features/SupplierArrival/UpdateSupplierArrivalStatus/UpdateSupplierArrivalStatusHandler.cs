using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalToHandleById;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.UpdateSupplierArrivalStatus
{
    public class UpdateSupplierArrivalStatusHandler(
       ISupplierArrivalService supplierArrivalService,
       ILogger<UpdateSupplierArrivalStatusHandler> logger,
       IHelperService helperService)
       : IRequestHandler<UpdateSupplierArrivalStatusCommand, Result>
    {
        public async Task<Result> Handle(UpdateSupplierArrivalStatusCommand cmd, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await supplierArrivalService.UpdateSupplierArrivalStatusAsync(cmd, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
