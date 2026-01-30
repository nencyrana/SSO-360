using Crosslog.Crossdesk360.Application.Features.GenerationEnsemble.GenerateOrderingGroup;
using Crosslog.Crossdesk360.Application.Features.Reception.CheckArrivalState;
using Crosslog.Crossdesk360.Application.Features.Reception.GetCommandeFournisseurList;
using Crosslog.Crossdesk360.Application.Features.Reception.GetMaxAndToleratedQuantity;
using Crosslog.Crossdesk360.Application.Features.Reception.GetNewGroupNumber;
using Crosslog.Crossdesk360.Application.Features.Reception.GetProductAssortment;
using Crosslog.Crossdesk360.Application.Features.Reception.GetProductAssortmentSector;
using Crosslog.Crossdesk360.Application.Features.Reception.GetProductBillingTypes;
using Crosslog.Crossdesk360.Application.Features.Reception.GetProductCategories;
using Crosslog.Crossdesk360.Application.Features.Reception.GetProductLocationTypes;
using Crosslog.Crossdesk360.Application.Features.Reception.GetProductVariant;
using Crosslog.Crossdesk360.Application.Features.Reception.HandleLotChange;
using Crosslog.Crossdesk360.Application.Features.Reception.HandleQuantityChange;
using Crosslog.Crossdesk360.Application.Features.Reception.HaveLockRecord;
using Crosslog.Crossdesk360.Application.Features.Reception.ReadLotDate;
using Crosslog.Crossdesk360.Application.Features.Reception.UnLockRecord;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateCommandeFournisseurProduct;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductAssortment;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductBillingType;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductCategory;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductLocationType;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductReserve;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductStockRatio;
using Crosslog.Crossdesk360.Application.Features.Reception.ValidateReception;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Authorize]
    [Route("api/reception")]
    [ApiController]
    public class ReceptionController(IMediator mediator) : ApiControllerBase
    {
        [HttpPost("generate-ordering-group")]
        public async Task<IActionResult> GenerateOrderingGroup([FromBody] GenerateOrderingGroupCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("get-commande-fournisseur-list")]
        public async Task<IActionResult> GetCommandeFournisseurList([FromBody] GetCommandeFournisseurListCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("check-arrival-state")]
        public async Task<IActionResult> CheckArrivalState([FromQuery] CheckArrivalStateQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-product-categories")]
        public async Task<IActionResult> GetProductCategories()
        {
            return ApiResult(await mediator.Send(new GetProductCategoriesQuery { }));
        }
        [HttpGet("get-product-assortment")]
        public async Task<IActionResult> GetProductAssortment()
        {
            return ApiResult(await mediator.Send(new GetProductAssortmentQuery { }));
        }
        [HttpGet("get-product-location-types")]
        public async Task<IActionResult> GetProductLocationTypes()
        {
            return ApiResult(await mediator.Send(new GetProductLocationTypesQuery { }));
        }
        [HttpGet("get-product-billing-types")]
        public async Task<IActionResult> GetProductBillingTypes()
        {
            return ApiResult(await mediator.Send(new GetProductBillingTypesQuery { }));
        }
        [HttpGet("get-product-variant")]
        public async Task<IActionResult> GetProductVariant([FromQuery] GetProductVariantQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("have-lock-record")]
        public async Task<IActionResult> HaveLockRecord([FromBody] HaveLockRecordCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("update-commande-fournisseur-product")]
        public async Task<IActionResult> UpdateCommandeFournisseurProduct([FromBody] UpdateCommandeFournisseurProductCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-max-and-tolerated-quantity")]
        public async Task<IActionResult> GetMaxAndToleratedQuantity([FromQuery] GetMaxAndToleratedQuantityQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-product-assortment-sector")]
        public async Task<IActionResult> GetProductAssortmentSector([FromQuery] GetProductAssortmentSectorQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("update-product-reserve")]
        public async Task<IActionResult> UpdateProductReserve([FromBody] UpdateProductReserveCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("get-new-group-number")]
        public async Task<IActionResult> GetNewGroupNumber([FromBody] GetNewGroupNumberCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("update-product-category")]
        public async Task<IActionResult> UpdateProductCategory([FromBody] UpdateProductCategoryCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("update-product-location-type")]
        public async Task<IActionResult> UpdateProductLocationType([FromBody] UpdateProductLocationTypeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("update-product-billing-type")]
        public async Task<IActionResult> UpdateProductBillingType([FromBody] UpdateProductBillingTypeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("update-product-stock-ratio")]
        public async Task<IActionResult> UpdateProductStockRatio([FromBody] UpdateProductStockRatioCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("read-lot-date")]
        public async Task<IActionResult> ReadLotDate([FromQuery] ReadLotDateQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("update-product-assortment")]
        public async Task<IActionResult> UpdateProductAssortment([FromBody] UpdateProductAssortmentCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("validate-reception")]
        public async Task<IActionResult> ValidateReception([FromBody] ValidateReceptionCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("unlock-record")]
        public async Task<IActionResult> UnLockRecord([FromBody] UnLockRecordCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("handle-lot-change")]
        public async Task<IActionResult> HandleLotChange([FromBody] HandleLotChangeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("handle-quantity-change")]
        public async Task<IActionResult> HandleQuantityChange([FromBody] HandleQuantityChangeCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
    }
}
