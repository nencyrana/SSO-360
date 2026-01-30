using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrdersStatesForInstructionsDocuments
{
    public class GetOrdersStatesForInstructionDocumentaireHandler(ILogger<GetOrdersStatesForInstructionDocumentaireHandler> logger, IOrderManagementService orderManagementService, IHelperService helperService) : IRequestHandler<GetOrdersStatesForInstructionDocumentaireQuery, Result>
    {
        public async Task<Result> Handle(GetOrdersStatesForInstructionDocumentaireQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetOrdersStatesForInstructionDocumentaireResult> result =  await orderManagementService.GetOrdersStatesForInstructionDocumentaireAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
