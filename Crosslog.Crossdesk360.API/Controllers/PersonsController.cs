using Crosslog.Crossdesk360.Application.Features.Person.Get;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/persons")]
    [ApiController]
    public class PersonsController(IMediator mediator) : ApiControllerBase
    {
        [HttpPost("get-persons")]
        public async Task<IActionResult> GetPersons([FromBody] GetPersonsQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
    }
}
