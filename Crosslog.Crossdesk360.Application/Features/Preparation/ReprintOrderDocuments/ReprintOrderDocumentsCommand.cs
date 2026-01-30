using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Preparation.ReprintOrderDocuments
{
    public class ReprintOrderDocumentsCommand : IRequest<Result>
    {
        public string OrderNumber { get; set; }
    }
}
