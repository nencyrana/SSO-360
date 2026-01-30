using Crosslog.Crossdesk360.Application.Features.Support.Ticket.History;
using System.Text.Json.Serialization;

namespace Crosslog.Crossdesk360.Application.Features.Support.Ticket.View
{
    public class SupportCategoryResult
    {
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;
    }

    public class ViewTicketResult
    {
        public int Id { get; set; }

        [JsonPropertyName("user_id")]
        public int UserId { get; set; }

        [JsonPropertyName("category_id")]
        public int CategoryId { get; set; }
        [JsonPropertyName("is_featured")]
        public int IsFeatured { get; set; }
        public TicketCustomerDetailResult? User { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("status_id")]
        public int StatusId { get; set; }

        [JsonPropertyName("ticket_comments")]
        public List<TicketCommentResult> TicketComments { get; set; } = new();

        public SupportCategoryResult Category { get; set; } = new();
        public PriorityResult Priority { get; set; } = new();
        public List<MediaResult> Media { get; set; } = new();
        public StatusResult Status { get; set; } = new();
        [JsonPropertyName("ticket_assignment")]
        public TicketHistoryResult[] TicketAssignment { get; set; }
    }

    public class TicketCustomerDetailResult
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
    }

    public class TicketCommentResult
    {
        public int Id { get; set; }

        [JsonPropertyName("ticket_id")]
        public int TicketId { get; set; }

        [JsonPropertyName("user_id")]
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Comment { get; set; } = string.Empty;

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [JsonPropertyName("deleted_at")]
        public DateTime? DeletedAt { get; set; }
        public List<MediaResult> Media { get; set; } = new();
    }

    public class PriorityResult
    {
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }

    public class MediaResult
    {
        public int Id { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("parent_type")]
        public string ParentType { get; set; } = string.Empty;

        [JsonPropertyName("parent_id")]
        public int ParentId { get; set; }

        [JsonPropertyName("user_id")]
        public int UserId { get; set; }

        [JsonPropertyName("file_path")]
        public string FilePath { get; set; } = string.Empty;

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [JsonPropertyName("deleted_at")]
        public DateTime? DeletedAt { get; set; }
    }

    public class StatusResult
    {
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }
}
