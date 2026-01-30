using Crosslog.Crossdesk360.Application.Features.Warehouse.GetWarehouse;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/warehouse")]
    [ApiController]
    public class WarehouseController(IMediator mediator) : ApiControllerBase
    {
        [HttpGet("get-warehouse")]
        public async Task<IActionResult> GetWarehouse()
        {
            return ApiResult(await mediator.Send(new GetWarehouseQuery { }));
        }
    }

}
