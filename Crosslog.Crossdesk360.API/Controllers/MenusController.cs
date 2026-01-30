using Crosslog.Crossdesk360.Application.Features.Menus.Add;
using Crosslog.Crossdesk360.Application.Features.Menus.Delete;
using Crosslog.Crossdesk360.Application.Features.Menus.Get;
using Crosslog.Crossdesk360.Application.Features.Menus.GetById;
using Crosslog.Crossdesk360.Application.Features.Menus.GetIcons;
using Crosslog.Crossdesk360.Application.Features.Menus.Update;
using Crosslog.Crossdesk360.Application.Features.Menus.UpdateProductionStatus;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/menus")]
    [ApiController]
    public class MenusController(IMediator mediator) : ApiControllerBase
    {
        [Authorize]
        [HttpGet("get-by-role")]
        public async Task<IActionResult> GetMenusByRole([FromQuery] GetMenusQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [Authorize]
        [HttpPost("add-menu")]
        public async Task<IActionResult> AddMenu([FromBody] AddMenuCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [Authorize]
        [HttpPost("update-menu")]
        public async Task<IActionResult> UpdateMenu([FromBody] UpdateMenuCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [Authorize]
        [HttpGet("get-menu-by-id/{id}")]
        public async Task<IActionResult> GetMenuById(int id)
        {
            return ApiResult(await mediator.Send(new GetMenuByIdQuery { MenuId = id }));
        }
        [Authorize]
        [HttpDelete("delete-menu/{id}")]
        public async Task<IActionResult> DeleteMenu(int id)
        {
            return ApiResult(await mediator.Send(new DeleteMenuCommand { MenuId = id }));
        }
        [Authorize]
        [HttpGet("get-menu-icons")]
        public async Task<IActionResult> GetMenuIcons()
        {
            return ApiResult(await mediator.Send(new GetMenuIconsQuery { }));
        }
        [Authorize]
        [HttpPost("update-on-production-status")]
        public async Task<IActionResult> UpdateOnProductionStatus(ProductionStatusCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
    }
}
