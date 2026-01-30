using Crosslog.Crossdesk360.Application.Features.Localization.Add;
using Crosslog.Crossdesk360.Application.Features.Localization.Delete;
using Crosslog.Crossdesk360.Application.Features.Localization.Get;
using Crosslog.Crossdesk360.Application.Features.Localization.GetApplication;
using Crosslog.Crossdesk360.Application.Features.Localization.GetbyId;
using Crosslog.Crossdesk360.Application.Features.Localization.GetLanguage;
using Crosslog.Crossdesk360.Application.Features.Localization.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Authorize]
    [Route("api/localization")]
    [ApiController]
    public class LocalizationController(IMediator mediator) : ApiControllerBase
    {
        [AllowAnonymous]
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll()
        {
            return ApiResult(await mediator.Send(new GetAllLocalizationsQuery { }));
        }

        [HttpPost("add-localization")]
        public async Task<IActionResult> AddLocalization([FromBody] AddLocalizationCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetLocalizationById(int id)
        {
            return ApiResult(await mediator.Send(new GetLocalizationByIdQuery { LocalizationLabelId = id }));
        }

        [HttpPost("update-localization")]
        public async Task<IActionResult> UpdateLocalization([FromBody] UpdateLocalizationCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpDelete("delete-localization/{id}")]
        public async Task<IActionResult> DeleteLocalization(int id)
        {
            return ApiResult(await mediator.Send(new DeleteLocalizationCommand { LocalizationLabelId = id }));
        }
        [HttpGet("get-all-languages")]
        public async Task<IActionResult> GetAllLanguages()
        {
            return ApiResult(await mediator.Send(new GetAllLanguagesQuery()));
        }
        [HttpGet("get-all-applications")]
        public async Task<IActionResult> GetAllApplications()
        {
            return ApiResult(await mediator.Send(new GetAllApplicationsQuery()));
        }

    }
}
