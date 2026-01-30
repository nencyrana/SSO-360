using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalInProblem;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetCommunicationForArrivalId
{
    public class GetCommunicationForArrivalIdHandler(ISupplierArrivalService supplierArrivalService, ILogger<GetCommunicationForArrivalIdHandler> logger, IHelperService helperService) : IRequestHandler<GetCommunicationForArrivalIdQuery, Result>
    {
        public async Task<Result> Handle(GetCommunicationForArrivalIdQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetCommunicationForArrivalIdResult>? result = await supplierArrivalService.GetCommunicationForArrivalIdAsync(query.ArrivalId, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
