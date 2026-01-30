using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.SetAuthorizationNumberPallet
{
    public class SetAuthorizationNumberPalletCommand : IRequest<Result>
    {
        public int OrderGroupingId { get; set; }
        public string AuthorizationNumberPallet { get; set; }
        public DocumentInstructionManagementType DocumentManagementType { get; set; }
    }
}
