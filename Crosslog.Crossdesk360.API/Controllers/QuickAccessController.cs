using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetBillingTypes;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetBrandList;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetCarrierList;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetCountries;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetCurrencyList;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetOrderStates;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetParameterValue;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.RefreshCache;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.RefreshCacheVersion;
using Crosslog.Crossdesk360.Application.Features.Warehouse.GetWarehouseList;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/quickaccess")]
    [ApiController]
    public class QuickAccessController(IMediator mediator) : ApiControllerBase
    {
        [HttpGet("get-countries")]
        public async Task<IActionResult> GetCountries()
        {
            return ApiResult(await mediator.Send(new GetCountriesQuery()));
        }
        [HttpGet("get-order-states-for-search")]
        public async Task<IActionResult> GetOrderStatesForSearch()
        {
            return ApiResult(await mediator.Send(new GetOrderStatesForSearchQuery()));
        }
        [HttpGet("get-carrier-list")]
        public async Task<IActionResult> GetCarrierList()
        {
            return ApiResult(await mediator.Send(new GetCarrierListQuery()));
        }
        [HttpGet("get-brand-list")]
        public async Task<IActionResult> GetBrandList()
        {
            return ApiResult(await mediator.Send(new GetBrandListQuery()));
        }

        [HttpGet("get-parameter-value")]
        public async Task<IActionResult> GetParameterValue([FromQuery] GetParameterValueQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("refresh-cache-version")]
        public async Task<IActionResult> RefreshCacheVersion([FromQuery] RefreshCacheVersionCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }

        [HttpGet("get-currency")]
        public async Task<IActionResult> GetCurrency([FromQuery] GetCurrencyListQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpGet("get-order-states")]
        public async Task<IActionResult> GetOrderStates()
        {
            return ApiResult(await mediator.Send(new GetOrderStatesQuery { }));
        }

        [HttpGet("get-billing-types")]
        public async Task<IActionResult> GetBillingTypes()
        {
            return ApiResult(await mediator.Send(new GetBillingTypesQuery { }));
        }

        [HttpPost("refresh-cache")]
        public async Task<IActionResult> RefreshCache([FromBody] RefreshCacheCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }

        [HttpGet("get-warehouse-list")]
        public async Task<IActionResult> GetAffectationZoneList()
        {
            return ApiResult(await mediator.Send(new GetWarehouseListQuery { }));
        }
    }
}
