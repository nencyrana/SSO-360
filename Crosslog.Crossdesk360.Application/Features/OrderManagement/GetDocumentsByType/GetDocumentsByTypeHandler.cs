using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.GetDocumentsByType
{
    public class GetDocumentsByTypeHandler(IOrderManagementService orderManagementService, IHelperService helperService, ILogger<GetDocumentsByTypeHandler> logger)
            : IRequestHandler<GetDocumentsByTypeQuery, Result>
    {
        public async Task<Result> Handle(GetDocumentsByTypeQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                GetDocumentsByTypeResult result = await orderManagementService.GetDocumentsByTypeAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
