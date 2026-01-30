using Crosslog.Crossdesk360.Application.Features.MonoProduct.Conditionnement.ConditionnementProductCodeChange;
using Crosslog.Crossdesk360.Application.Features.MonoProduct.Conditionnement.Validate;

namespace Crosslog.Crossdesk360.Application.Abstractions.MonoProductService
{
    public interface IConditionnementService
    {
        Task<ConditionnementProductCodeChangeResult> ProductTextChangeAsync(ConditionnementProductCodeChangeCommand command, CancellationToken cancellationToken);
        Task<bool> ValidateConditionnementAsync(ValidateCommand command, CancellationToken cancellationToken);
    }
}
