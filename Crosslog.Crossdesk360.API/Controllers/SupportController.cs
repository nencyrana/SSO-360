using Crosslog.Crossdesk360.Application.Features.Support.Ticket.History;
using Crosslog.Crossdesk360.Application.Features.Support.Ticket.Note.Get;
using Crosslog.Crossdesk360.Application.Features.Support.Ticket.View;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Authorize]
    [Route("api/support")]
    [ApiController]
    public class SupportController(IMediator mediator) : ApiControllerBase
    {
        [HttpGet("ticket-history/{id}")]
        public async Task<IActionResult> TicketHistory(int id)
        {
            return ApiResult(await mediator.Send(new TicketHistoryQuery { TicketId = id }));
        }

        [HttpGet("view-ticket/{id}")]
        public async Task<IActionResult> ViewTicket(int id)
        {
            return ApiResult(await mediator.Send(new ViewTicketQuery { Id = id }));
        }

        [HttpGet("ticket/notes/{ticketId}")]
        public async Task<IActionResult> GetTicketNote(int ticketId)
        {
            return ApiResult(await mediator.Send(new GetTicketNoteQuery { TicketId = ticketId }));
        }
    }
}
