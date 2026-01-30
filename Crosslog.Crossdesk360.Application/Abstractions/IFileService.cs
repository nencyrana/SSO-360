using Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimAttachments;
using Microsoft.AspNetCore.Http;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IFileService
    {
        byte[] GenerateWeightProof(string trackingNumber, string weight);
        byte[] CancatAndAddByteContent(List<byte[]> pdfBytes);
		Task<string> UploadFileAsync(string claimId ,IFormFile file,CancellationToken ctx);
        Task<List<GetClaimAttachmentsResult>> GetClaimAttachmentsAsync(int claimId, CancellationToken ct = default);
        Task DeleteClaimAttachmentAsync(int claimId, string fileName);

    }
}
