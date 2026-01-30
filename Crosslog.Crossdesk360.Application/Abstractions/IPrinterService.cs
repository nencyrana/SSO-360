using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IPrinterService
    {
        Task ProductBarCodeAsync(string printerUrl, string printerName, string barCode, int copies);
        Task OrderingGroupAsync(string printerUrl, string printerName, string groupNumber, string customerCode);
        Task<Result> PrintDocumentAsync(string printerUrl, string printerName, string content, Dictionary<string, string> values, int copies, CancellationToken cancellationToken = default);
        Task<PrinterAddressResult?> GetPrinterByNameAsync(string name, CancellationToken cancellationToken);
        Task SortAsync(string printerUrl, string printerName, string barCode, string carrierName, string pickupPoint);
        Task SortSSCCAsync(string printerUrl, string printerName, string customerName, string ssccContent);
    }
}
