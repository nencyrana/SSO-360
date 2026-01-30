using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.ValidateRetour
{
    public class ValidateRetourCommand : IRequest<Result>
    {
        public OrderReturnResult OrderReturnResult { get; set; }
    }
}
