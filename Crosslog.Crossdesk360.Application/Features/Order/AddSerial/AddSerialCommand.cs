using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.AddSerial
{
    public class AddSerialCommand : IRequest<Result>
    {
        public string OrderNumber { get; set; }
        public string ProductCode { get; set; }
        public string SerialNumber { get; set; }
    }
}
