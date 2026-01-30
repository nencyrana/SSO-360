using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderAuthorizationNumber
{
    public class SetOrderAuthorizationNumberCommand: IRequest<Result>
    {
        public DocumentInstructionManagementType DocumentManagementType { get; set; }
        public int OrderId { get; set; }
        public string AuthorizationNumber { get; set; }
    }
}
