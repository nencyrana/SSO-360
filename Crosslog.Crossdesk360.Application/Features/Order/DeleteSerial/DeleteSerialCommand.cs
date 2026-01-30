using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.DeleteSerial
{
    public class DeleteSerialCommand : IRequest<Result>
    {
        public string OrderNumber { get; set; }
        public string ProductCode { get; set; }
        public string SerialNumber { get; set; }
    }
}
