using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrdersForInstructionDocumentaire
{
    public class GetOrdersForInstructionDocumentaireQuery : IRequest<Result>
    {
        public string? OrderNumber { get; set; }
        public string? StateCode { get; set; }
        public string? FilterInstructionDocumentsBlocking { get; set; }
    }
}
