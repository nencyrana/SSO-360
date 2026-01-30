using static Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results.OrderReturnResult;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.DecreaseQuantity
{
    public class DecreaseQuantityCommand : IRequest<Result>
    {
        public int OrderReturnId { get; set; }
        public string OrderNumber { get; set; }
        public DecreaseQuantityEntity DecreaseQuantityEntity { get; set; }
    }

    public class DecreaseQuantityEntity
    {
        public string GroupNumber { get; set; }
        public int DecreasedQty { get; set; }
        public Results.OrderReturnResult.LineResult Line { get; set; }
        public DecreaseQuantityEntity()
        {
            Line = new Results.OrderReturnResult.LineResult();
        }
    }
}
