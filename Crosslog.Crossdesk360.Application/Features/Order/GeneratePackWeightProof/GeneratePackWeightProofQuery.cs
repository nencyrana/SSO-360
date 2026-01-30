using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.GeneratePackWeightProof
{
    public class GeneratePackWeightProofQuery : IRequest<byte[]>
    {
        public string TrackingNumber { get; set; }
        public decimal Weight { get; set; }
    }
}
