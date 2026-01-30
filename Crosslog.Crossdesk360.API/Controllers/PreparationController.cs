using Crosslog.Crossdesk360.Application.Features.Preparation.DeclarePacks;
using Crosslog.Crossdesk360.Application.Features.Preparation.GetColisageOrdersComposition;
using Crosslog.Crossdesk360.Application.Features.Preparation.GetLatestBursts;
using Crosslog.Crossdesk360.Application.Features.Preparation.GetLatestCN23;
using Crosslog.Crossdesk360.Application.Features.Preparation.GetOrderPrinterDocuments;
using Crosslog.Crossdesk360.Application.Features.Preparation.GetUndeclaredPacks;
using Crosslog.Crossdesk360.Application.Features.Preparation.LoadRafaleContent;
using Crosslog.Crossdesk360.Application.Features.Preparation.ReprintOrderDocuments;
using Crosslog.Crossdesk360.Application.Features.Preparation.ReprintRafale;
using Crosslog.Crossdesk360.Application.Features.Preparation.ReprintTruck;
using Crosslog.Crossdesk360.Application.Features.Preparation.TestPrinter;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/preparation")]
    [ApiController]
    public class PreparationController(IMediator mediator) : ApiControllerBase
    {
        [HttpPost("declare-packs")]
        public async Task<IActionResult> DeclarePacks([FromBody] DeclarePacksCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("reprint-truck")]
        public async Task<IActionResult> ReprintTruck([FromQuery] ReprintTruckQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("load-rafale-content")]
        public async Task<IActionResult> LoadRafaleContent([FromQuery] LoadRafaleContentQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("reprint-order-documents")]
        public async Task<IActionResult> ReprintOrderDocuments([FromBody] ReprintOrderDocumentsCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("test-printer")]
        public async Task<IActionResult> TestPrinter()
        {
            return ApiResult(await mediator.Send(new TestPrinterCommand {}));
        }
        [HttpGet("get-colisage-orders-composition")]
        public async Task<IActionResult> GetColisageOrdersComposition()
        {
            return ApiResult(await mediator.Send(new GetColisageOrdersCompositionQuery { }));
        }
        [HttpGet("get-undeclared-packs")]
        public async Task<IActionResult> GetUndeclaredPacks()
        {
            return ApiResult(await mediator.Send(new GetUndeclaredPacksQuery { }));
        }
        [HttpGet("get-latest-bursts")]
        public async Task<IActionResult> GetLatestBursts()
        {
            return ApiResult(await mediator.Send(new GetLatestBurstsQuery { }));
        }
        [HttpGet("get-latest-CN23")]
        public async Task<IActionResult> GetLatestCN23()
        {
            return ApiResult(await mediator.Send(new GetLatestCN23Query { }));
        }
		[HttpGet("get-order-printer-documents")]
        public async Task<IActionResult> GetOrderPrinterDocuments([FromQuery] GetOrderPrinterDocumentsQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("reprint-rafale")]
        public async Task<IActionResult> ReprintRafale([FromBody] ReprintRafaleCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
    }
}
