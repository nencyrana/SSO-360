using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Utilities;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.QuickAccess.GetCurrencyList
{
    public class GetCurrencyListHandler(IHelperService helperService, ILogger<GetCurrencyListHandler> logger) : IRequestHandler<GetCurrencyListQuery, Result>
    {
        public async Task<Result> Handle(GetCurrencyListQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<DropdownResult> result = QuickAccessHelper.GetCurrencyList();
                return Result.Success(result);
            }, logger);
        }
    }
}
