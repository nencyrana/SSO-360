namespace Crosslog.Crossdesk360.Application.Features.Order.AddComment
{
    public class AddCommentRestult
    {
        public string OrderNumber { get; set; }
        public string Comment { get; set; } = string.Empty;
        public string StateCode { get; set; } = string.Empty;
        public int EventId { get; set; }
    }
}
