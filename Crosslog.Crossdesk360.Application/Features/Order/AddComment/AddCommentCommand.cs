using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.AddComment
{
    public class AddCommentCommand : IRequest<Result>
    {
        public string OrderNumber { get; set; }
        public string OrderStateCode { get; set; }
        public string Comment { get; set; }
        public DateTime Date { get; set; }
    }
}
