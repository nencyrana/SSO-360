using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.ValidatePalletization
{
    public class ValidatePalletizationCommand: IRequest<Result>
    {
        public int OrderGroupingId { get; set; }
    }
}
