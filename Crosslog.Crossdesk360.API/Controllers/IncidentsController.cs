using Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimList;
using Crosslog.Crossdesk360.Application.Features.Incidents.LoadLitige;
using Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimsForCustomer;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Crosslog.Crossdesk360.Application.Features.Incidents.SaveDocumentInvoiceClaim;
using Crosslog.Crossdesk360.Application.Features.Incidents.AddClaimReminder;
using Crosslog.Crossdesk360.Application.Features.Incidents.EditPackageList;
using Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimsForCustomerAndState;
using Crosslog.Crossdesk360.Application.Features.Incidents.LoadReport;
using Crosslog.Crossdesk360.Application.Features.Incidents.CreateInvoiceRetailScheduled;
using Crosslog.Crossdesk360.Application.Features.Incidents.AddClaimEvent;
using Crosslog.Crossdesk360.Application.Features.Incidents.UpdateClaimDestinataire;
using Crosslog.Crossdesk360.Application.Features.Incidents.RequestInvoiceSendMail;
using Crosslog.Crossdesk360.Application.Features.Incidents.ChangeClaimCategory;
using Crosslog.Crossdesk360.Application.Features.Incidents.UploadAttachments;
using Crosslog.Crossdesk360.Application.Features.Incidents.UpdateLitigeState;
using Crosslog.Crossdesk360.Application.Features.Incidents.DownloadFacture;
using Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimsReportForCustomer;
using Microsoft.AspNetCore.Authorization;
using Crosslog.Crossdesk360.Application.Features.Incidents.UpdateSelectedClaimRetail;
using Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimAttachments;
using Crosslog.Crossdesk360.Application.Features.Incidents.DeleteClaimAttachment;
namespace Crosslog.Crossdesk360.API.Controllers
{
    [Route("api/incidents")]
    [ApiController]
    [Authorize]
    public class IncidentsController(IMediator mediator) : ApiControllerBase
    {
        [HttpGet("get-claim-list")]
        public async Task<IActionResult> GetClaimList([FromQuery] GetClaimListQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("load-litige")]
        public async Task<IActionResult> LoadLitige([FromQuery] LoadLitigeQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
		[HttpGet("get-claims-for-customer")]
        public async Task<IActionResult> GetClaimsForCustomer([FromQuery] GetClaimsForCustomerQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("save-document-invoice-claim")]
        public async Task<IActionResult> SaveDocumentInvoiceClaim([FromForm]  SaveDocumentInvoiceClaimCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("add-claim-reminder")]
        public async Task<IActionResult> AddClaimReminder([FromBody] AddClaimReminderCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("edit-package-list")]
        public async Task<IActionResult> EditPackageList([FromQuery] EditPackageListQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
 		[HttpGet("get-claims-for-customer-and-state")]
        public async Task<IActionResult> GetClaimsForCustomerAndState([FromQuery] GetClaimsForCustomerAndStateQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("load-report")]
        public async Task<IActionResult> LoadReport([FromQuery] LoadReportQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("create-invoice-retail-scheduled")]
        public async Task<IActionResult> CreateInvoiceRetailScheduled([FromBody] CreateInvoiceRetailScheduledCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
	    [HttpPost("request-invoice-send-mail")]
        public async Task<IActionResult> RequestInvoiceSendMail([FromBody] RequestInvoiceSendMailCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
		[HttpPost("add-claim-event")]
        public async Task<IActionResult> AddClaimEvent([FromBody] AddClaimEventCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("update-claim-destinataire")]
        public async Task<IActionResult> UpdateClaimDestinataire([FromBody] UpdateClaimDestinataireCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("change-claim-category")]
        public async Task<IActionResult> ChangeClaimCategory([FromBody] ChangeClaimCategoryCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("upload-attachments")]
        public async Task<IActionResult> UploadAttachments([FromForm] UploadAttachmentsCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
		[HttpPost("update-litige-state")]
        public async Task<IActionResult> UpdateLitigeState([FromBody] UpdateLitigeStateCommand query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("download-facture")]
        public async Task<IActionResult> DownloadFacture([FromQuery] DownloadFactureQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-claims-report-for-customer")]
        public async Task<IActionResult> GetClaimsReportForCustomer([FromQuery] GetClaimsReportForCustomerQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("update-selected-claim-retail")]
        public async Task<IActionResult> UpdateSelectedClaimRetail([FromBody] UpdateSelectedClaimRetailCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-claim-attachments")]
        public async Task<IActionResult> GetClaimAttachments([FromQuery] GetClaimAttachmentsQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpDelete("delete-claim-attachment")]
        public async Task<IActionResult> DeleteClaimAttachment([FromQuery] DeleteClaimAttachmentCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }


    }
}
