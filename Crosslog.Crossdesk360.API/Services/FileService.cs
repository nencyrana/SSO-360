using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimAttachments;
using Crosslog.Crossdesk360.Common.Shared;
using iText.Kernel.Pdf;
using iText.Kernel.Utils;
using Spire.Doc;
using Spire.Doc.Documents;
using System.Text.RegularExpressions;

namespace Crosslog.Crossdesk360.API.Services
{
    public class FileService : IFileService
    {
        public byte[] GenerateWeightProof(string trackingNumber, string weight)
        {
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Docx");
            var docxFilePath = Path.Combine(uploadPath, "proof.docx");

            using (Document document = new Document())
            {
                document.LoadFromFile(docxFilePath);

                document.Sections
                .Cast<Section>()
                .SelectMany((Section section) => section.Paragraphs.Cast<Paragraph>()) // Explicitly cast paragraphs
                .Where(paragraph => !string.IsNullOrEmpty(paragraph.Text))
                .ToList()
                .ForEach(paragraph =>
                {
                    var replacements = new Dictionary<string, string>
                    {
                        { "{DATE}", DateTime.Now.ToString("dd/MM/yyyy") },
                        { "{POIDS}", weight },
                        { "{TRACKING}", trackingNumber }
                    };

                    foreach (var replacement in replacements)
                    {
                        paragraph.Text = paragraph.Text.Replace(replacement.Key, replacement.Value);
                    }
                });

                using (MemoryStream ms = new MemoryStream())
                {
                    document.SaveToStream(ms, FileFormat.PDF);
                    byte[] pdfBytes = ms.ToArray();
                    return pdfBytes;
                }
            }
        }

        public byte[] CancatAndAddByteContent(List<byte[]> pdfBytes)
        {
            byte[] all;

            using (MemoryStream ms = new MemoryStream())
            {
                PdfDocument mergedPdf = new PdfDocument(new PdfWriter(ms));
                PdfMerger merger = new PdfMerger(mergedPdf);

                foreach (byte[] p in pdfBytes)
                {
                    using (MemoryStream pdfStream = new MemoryStream(p))
                    {
                        PdfDocument sourcePdf = new PdfDocument(new PdfReader(pdfStream));
                        merger.Merge(sourcePdf, 1, sourcePdf.GetNumberOfPages());
                        sourcePdf.Close();
                    }
                }

                mergedPdf.Close();
                all = ms.ToArray();
            }

            return all;
        }

        public async Task<string> UploadFileAsync(string claimID, IFormFile file, CancellationToken ct = default)
        {
            var allowedExtensions = new[] { ".zip", ".pdf", ".png", ".jpg", ".jpeg" };
            const long maxFileSize = 5 * 1024 * 1024; // 5 MB

            if (file == null)
                throw new CustomException(nameof(file));
            if (file.Length == 0)
                throw new CustomException("Uploaded file is empty.");
            if (file.Length > maxFileSize)
                throw new CustomException($"File exceeds {maxFileSize / (1024 * 1024)} MB.");

            var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || !allowedExtensions.Contains(ext))
                throw new CustomException(
                    $"Extension '{ext}' not allowed. Allowed: {string.Join(", ", allowedExtensions)}"
                );

            var originalName = Path.GetFileNameWithoutExtension(file.FileName) ?? "file";
            var cleanedName = Regex.Replace(originalName, @"[^a-zA-Z0-9_\-]", "_");

            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            var safeFileName = $"{cleanedName}_{timestamp}{ext}";

            var rootUploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "upload");
            if (!Directory.Exists(rootUploadFolder))
                Directory.CreateDirectory(rootUploadFolder);

            var claimUploadFolder = Path.Combine(rootUploadFolder, claimID);
            if (!Directory.Exists(claimUploadFolder))
                Directory.CreateDirectory(claimUploadFolder);

            var destinationPath = Path.Combine(claimUploadFolder, safeFileName);
            await using (var stream = new FileStream(destinationPath, FileMode.CreateNew))
            {
                await file.CopyToAsync(stream, ct);
            }

            return $"/upload/{claimID}/{safeFileName}";
        }



        public async Task<List<GetClaimAttachmentsResult>> GetClaimAttachmentsAsync(int claimId, CancellationToken ct = default)
        {
            string _rootUploadFolder =Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "upload");

            var folder = Path.Combine(_rootUploadFolder, claimId.ToString());
            if (!Directory.Exists(folder))
                return new List<GetClaimAttachmentsResult>();

            var files = Directory.GetFiles(folder);
            var list = new List<GetClaimAttachmentsResult>(files.Length);

            foreach (var path in files)
            {
                var bytes = await File.ReadAllBytesAsync(path, ct);
                var ext = Path.GetExtension(path).ToLowerInvariant();
                var ctStr = ext switch
                {
                    ".pdf" => "application/pdf",
                    ".zip" => "application/zip",
                    ".png" => "image/png",
                    ".jpg" => "image/jpeg",
                    ".jpeg" => "image/jpeg",
                    _ => "application/octet-stream"
                };

                list.Add(new GetClaimAttachmentsResult
                {
                    FileName = Path.GetFileName(path),
                    Base64 = Convert.ToBase64String(bytes),
                    ContentType = ctStr
                });
            }

            return list;
        }
        public Task DeleteClaimAttachmentAsync(int claimId, string fileName)
        {
            string _rootUploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "upload");

            var filePath = Path.Combine(_rootUploadFolder, claimId.ToString(), fileName);
            if (File.Exists(filePath))
                File.Delete(filePath);
            return Task.CompletedTask;
        }
    }
}
