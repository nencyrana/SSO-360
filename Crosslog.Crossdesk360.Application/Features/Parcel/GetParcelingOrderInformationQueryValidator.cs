using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Parcel.Get;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentValidation;

namespace Crosslog.Crossdesk360.Application.Features.Parcel
{
    public class GetParcelingOrderInformationQueryValidator : AbstractValidator<GetParcelingOrderInformationQuery>
    {
        public GetParcelingOrderInformationQueryValidator(IMessageService messageService)
        {
            RuleFor(x => x.Identifier)
                .CustomAsync(async (identifier, context, cancellationToken) =>
                {
                    if (string.IsNullOrEmpty(identifier))
                    {
                        string message = await messageService.GetLocalizedMessageAsync(
                            FluentValidationErrors.IdentifierRequired,
                            cancellationToken
                        );
                        context.AddFailure(message);
                    }
                });

            RuleFor(x => x.WarehouseId)
                 .CustomAsync(async (warehouseId, context, cancellationToken) =>
                 {
                     if (warehouseId == default(int))
                     {
                         string message = await messageService.GetLocalizedMessageAsync(
                             FluentValidationErrors.WarehouseIdRequired,
                             cancellationToken
                         );
                         context.AddFailure(message);
                     }
                 });
        }

    }
}
