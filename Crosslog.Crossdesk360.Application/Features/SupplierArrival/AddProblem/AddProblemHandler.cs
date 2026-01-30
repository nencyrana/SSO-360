using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.AddProblem
{
    public class AddProblemHandler(ISupplierArrivalService supplierArrivalService, ILogger<AddProblemHandler> logger, IHelperService helperService) : IRequestHandler<AddProblemCommand, Result>
    {
        public async Task<Result> Handle(AddProblemCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await supplierArrivalService.AddProblemAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
