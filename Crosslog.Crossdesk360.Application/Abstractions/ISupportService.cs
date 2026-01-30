using Refit;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface ISupportService
    {
        [Post("/ticket/assignment-history/{id}")]
        Task<ApiResponse<string>> TicketAssignmentHistory([Body(buffered: true)] int id);

        [Get("/ticket/show/{id}")]
        Task<ApiResponse<string>> GetTicketInfo([AliasAs("id")] int id);

        [Get("/ticket/notes?ticket_id={ticketId}")]
        Task<ApiResponse<string>> GetTicketNote([AliasAs("ticketId")] int ticketId);
    }
}
