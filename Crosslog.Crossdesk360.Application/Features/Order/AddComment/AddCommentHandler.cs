using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.AddComment
{
    public class AddCommentHandler(IOrderService orderService, ILogger<AddCommentHandler> logger,IHelperService helperService) : IRequestHandler<AddCommentCommand, Result>
    {
        public async Task<Result> Handle(AddCommentCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                return await orderService.AddCommentAsync(command, cancellationToken);
            }, logger);
        }
    }
}
