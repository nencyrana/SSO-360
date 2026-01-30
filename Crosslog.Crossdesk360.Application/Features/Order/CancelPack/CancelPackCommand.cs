using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.CancelPack
{
    public class CancelPackCommand : IRequest<Result>
    {
        public string OrderNumber { get; set; }
        public string PackNumber { get; set; }
        public string PrinterParcelFormat { get; set; }

    }
}
