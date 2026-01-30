using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.GenerateReturnLabel
{
    public class GenerateReturnLabelCommand : IRequest<Result>
    {
        public string OrderNumber { get; set; }
        public string CarrierReturn { get; set; }
        public bool AllowMultipleReturns { get; set; }
        public string Email { get; set; }
        public string EmailCc { get; set; }

        public bool ToSend { get; set; }
    }
}
