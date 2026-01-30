using Crosslog.Crossdesk360.Application.Features.ControlePesee.HandleBoxNumberChange;
using Crosslog.Crossdesk360.Application.Features.ControlePesee.HandleBoxWeightChange;
using Crosslog.Crossdesk360.Application.Features.ControlePesee.HandleValidateClick;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IControlePeseeService
    {
        Task<HandleBoxNumberChangeResult> HandleBoxNumberChangeAsync(HandleBoxNumberChangeCommand command, CancellationToken cancellationToken = default);
        Task<HandleValidateClickResult> HandleValidateClickAsync(HandleValidateClickCommand command, CancellationToken cancellationToken = default);
        Task<HandleBoxWeightChangeResult> HandleBoxWeightChangeAsync(HandleBoxWeightChangeCommand command, CancellationToken cancellationToken = default);
    }
}
