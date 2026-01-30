using Crosslog.Crossdesk360.Application.Features.Support.Ticket.View;
using System.Text.Json.Serialization;
namespace Crosslog.Crossdesk360.Application.Features.Support.Ticket.History
{
    public class TicketHistoryResult
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("ticket_id")]
        public int TicketId { get; set; }

        [JsonPropertyName("user_id")]
        public int UserId { get; set; }

        [JsonPropertyName("assigned_by")]
        public int AssignedBy { get; set; }

        [JsonPropertyName("assigned_at")]
        public string AssignedAt { get; set; }

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [JsonPropertyName("deleted_at")]
        public DateTime? DeletedAt { get; set; }
        [JsonPropertyName("ticket")]
        public ViewTicketResult Ticket { get; set; }
    }

    public record TicketAssignmentHistoryResult
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int AssignedBy { get; set; }
        public string AssignedUserName { get; set; }
        public string AssignedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public ViewTicketResult? Ticket { get; set; }
    }
}
