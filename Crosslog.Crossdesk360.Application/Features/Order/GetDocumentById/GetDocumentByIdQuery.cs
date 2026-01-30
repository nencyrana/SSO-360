using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetDocumentById
{
    public class GetDocumentByIdQuery:IRequest<Result>
    {
        public string DocumentId {  get; set; }
    }
}
