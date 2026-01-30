namespace Crosslog.Crossdesk360.Domain.Results
{
    public class PackageDeclarationResult
    {
        public Guid DocumentId { get; set; }
        public byte[] DocumentContent { get; set; }
        public string[] PackNumbers { get; set; }
    }
}
