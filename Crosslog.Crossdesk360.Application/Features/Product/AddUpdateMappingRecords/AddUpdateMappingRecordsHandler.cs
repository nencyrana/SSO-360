using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.AddUpdateMappingRecords
{
    public class AddUpdateMappingRecordsHandler(IImportOrderService importOrderService, IHelperService helperService,IMessageService messageService , ILogger<AddUpdateMappingRecordsHandler> logger)
        : IRequestHandler<AddUpdateMappingRecordsCommand, Result>
    {
        public async Task<Result> Handle(AddUpdateMappingRecordsCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {  
                await importOrderService.AddUpdateMappingRecordsAsync(command, cancellationToken);
                return Result.Success(message: await messageService.GetLocalizedMessageAsync(SuccessResult.MappingRecoredSaved));
            }, logger);
        }
    }
}
