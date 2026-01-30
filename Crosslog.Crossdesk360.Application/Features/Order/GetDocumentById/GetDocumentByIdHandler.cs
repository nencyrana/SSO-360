using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetDocumentById
{
    public class GetDocumentByIdHandler(IOrderService orderService, ILogger<GetDocumentByIdHandler> logger, IMessageService messageService,IHelperService helperService) : IRequestHandler<GetDocumentByIdQuery, Result>
    {
        public async Task<Result> Handle(GetDocumentByIdQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await orderService.GetDocumentByIdAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
