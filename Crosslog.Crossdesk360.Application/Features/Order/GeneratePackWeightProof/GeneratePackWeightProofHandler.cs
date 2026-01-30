using Crosslog.Crossdesk360.Application.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GeneratePackWeightProof
{
    public class GeneratePackWeightProofHandler(IFileService fileService,
        ILogger<GeneratePackWeightProofHandler> logger) : IRequestHandler<GeneratePackWeightProofQuery, byte[]>
    {
        public Task<byte[]> Handle(GeneratePackWeightProofQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var file = fileService.GenerateWeightProof(request.TrackingNumber, request.Weight.ToString());
                return Task.FromResult(file);
            }
            catch (Exception ex)
            {

                logger.LogError(ex, $"Error :- {ex.Message}");
                throw ex;
            }
        }
    }
}
