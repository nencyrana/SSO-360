using System.Text.Json.Serialization;

namespace Crosslog.Crossdesk360.Application.Features.Support.Ticket.Note.Get
{
    public class TicketNoteResult
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("note")]
        public string Note { get; set; } = string.Empty;

        [JsonPropertyName("user_id")]
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}
