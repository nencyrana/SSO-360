
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.AddProblem;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.AddSupplierArrivalCommunication;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.AddUpdateContact;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.AddUpdateSupplierArrival;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.CancelAppointments;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.CreateSupplierArrivalReception;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetCommunicationForArrivalId;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetContactsForCustomer;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetCustomerGroups;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalById;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalContact;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalForDay;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalForWeek;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalInProblem;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalInProblemByCustomerGroup;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalsToHandle;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalToHandleById;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.LoadCalendarData;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.UpdateArrivalRetailStatus;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.UpdateSupplierArrivalStatus;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crosslog.Crossdesk360.API.Controllers
{
    [Authorize]
    [Route("api/supplier-arrival")]
    [ApiController]
    public class SupplierArrivalController(IMediator mediator) : ApiControllerBase
    {
        [HttpGet("get-supplier-arrival-in-problem")]
        public async Task<IActionResult> GetSupplierArrivalInProblem([FromQuery] GetSupplierArrivalInProblemQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-communication-for-arrival")]
        public async Task<IActionResult> GetCommunicationForArrivalId([FromQuery] GetCommunicationForArrivalIdQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("load-calendar-data")]
        public async Task<IActionResult> LoadCalendarData([FromQuery] LoadCalendarDataQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-supplier-arrivals-to-handle")]
        public async Task<IActionResult> GetSupplierArrivalsToHandle([FromQuery] GetSupplierArrivalsToHandleQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-supplier-arrival-to-handle-by-id")]
        public async Task<IActionResult> GetSupplierArrivalToHandleById([FromQuery] GetSupplierArrivalToHandleByIdQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-customer-groups")]
        public async Task<IActionResult> GetCustomerGroups([FromQuery] GetCustomerGroupsQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-supplier-arrival-by-id")]
        public async Task<IActionResult> GetSupplierArrivalById([FromQuery] GetSupplierArrivalByIdQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("add-supplier-arrival-communication")]
        public async Task<IActionResult> AddSupplierArrivalCommunication([FromBody] AddSupplierArrivalCommunicationCommand query)
        {
            return ApiResult(await mediator.Send(query));
        }
		[HttpPost("add-update-contact")]
        public async Task<IActionResult> AddUpdateContact([FromBody] AddUpdateContactCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-supplier-arrival-for-week")]
        public async Task<IActionResult> GetSupplierArrivalForWeek([FromQuery] GetSupplierArrivalForWeekQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }

        [HttpGet("get-supplier-arrival-for-day")]
        public async Task<IActionResult> GetSupplierArrivalForDay([FromQuery] GetSupplierArrivalForDayQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpGet("get-supplier-arrival-contact")]
        public async Task<IActionResult> GetSupplierArrivalContact([FromQuery] GetSupplierArrivalContactQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
        [HttpPost("create-supplier-arrival-reception")]
        public async Task<IActionResult> CreateSupplierArrivalReception([FromBody] CreateSupplierArrivalReceptionCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("update-supplier-arrival-status")]
        public async Task<IActionResult> UpdateSupplierArrivalStatus([FromBody] UpdateSupplierArrivalStatusCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("add-update-supplier-arrival")]
        public async Task<IActionResult> AddUpdateSupplierArrival([FromBody] AddUpdateSupplierArrivalCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("cancel-appointments")]
        public async Task<IActionResult> CancelAppointments([FromBody] CancelAppointmentsCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-contacts-for-customer")]
        public async Task<IActionResult> GetContactsForCustomer()
        {
            return ApiResult(await mediator.Send(new GetContactsForCustomerQuery { }));
        }
        [HttpPost("add-problem")]
        public async Task<IActionResult> AddProblem([FromBody] AddProblemCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpPost("update-arrival-retail-status")]
        public async Task<IActionResult> UpdateArrivalRetailStatus([FromBody] UpdateArrivalRetailStatusCommand command)
        {
            return ApiResult(await mediator.Send(command));
        }
        [HttpGet("get-supplier-arrival-in-problem-by-customer-group")]
        public async Task<IActionResult> GetSupplierArrivalInProblemByCustomerGroup([FromQuery] GetSupplierArrivalInProblemByCustomerGroupQuery query)
        {
            return ApiResult(await mediator.Send(query));
        }
    }
} 