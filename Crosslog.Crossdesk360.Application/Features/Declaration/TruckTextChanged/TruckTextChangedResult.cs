namespace Crosslog.Crossdesk360.Application.Features.Declaration.TruckTextChanged
{
    public class TruckTextChangedResult
    {
        public List<string> DocumentsId { get; set; } = new List<string>();
        public string ExportTracking { get; set; } = string.Empty;
    }
}
