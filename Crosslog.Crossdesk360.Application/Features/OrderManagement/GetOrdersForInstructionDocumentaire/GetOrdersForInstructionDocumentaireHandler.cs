using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrdersForInstructionDocumentaire
{
    public class GetOrdersForInstructionDocumentaireHandler(ILogger<GetOrdersForInstructionDocumentaireHandler> logger, IOrderManagementService orderManagementService, IHelperService helperService) : IRequestHandler<GetOrdersForInstructionDocumentaireQuery, Result>
    {
        public async Task<Result> Handle(GetOrdersForInstructionDocumentaireQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetOrdersForInstructionDocumentaireResult> result = await orderManagementService.GetOrdersForInstructionDocumentaireAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
