using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
namespace Crosslog.Crossdesk360.Application.Features.Person.Get
{
    public class GetPersonsHandler(IPersonsService personsService,IHelperService helperService ,ILogger<GetPersonsHandler> logger) : IRequestHandler<GetPersonsQuery, Result>
    {
        public async Task<Result> Handle(GetPersonsQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetPersonsResult> personsData = await personsService.GetPersonsAsync(request, cancellationToken);
                return Result.Success(personsData);
            }, logger);
        }
    }
}
