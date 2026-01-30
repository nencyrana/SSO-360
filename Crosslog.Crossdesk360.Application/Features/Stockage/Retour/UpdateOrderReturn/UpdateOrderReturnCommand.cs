using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.UpdateOrderReturn
{
    public class UpdateOrderReturnCommand : IRequest<Result>
    {
        public int OrderReturnId { get; set; }
        public string MotiveCode { get; set; }
        public string Comment { get; set; }
    }
}
