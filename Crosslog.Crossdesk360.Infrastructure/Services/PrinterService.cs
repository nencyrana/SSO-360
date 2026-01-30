using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Resources;
using Crosslog.Crossdesk360.Resources.Resources;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class PrinterService(IMessageService messageService,
        IGlobalCustomerRepository repository,
        ICacheService cacheService,
        ICustomExceptionService customExceptionService,
        IPrintService printService) : IPrinterService
    {
        public async Task<PrinterAddressResult?> GetPrinterByNameAsync(string name, CancellationToken cancellationToken)
        {
            const string key = AppConsts.CacheKeys.PrinterAddress;
            List<PrinterAddressResult> cachedPrinters = await cacheService.GetOrDefaultAsync<List<PrinterAddressResult>>(key, cancellationToken)
                                 ?? new List<PrinterAddressResult>();

            PrinterAddressResult? cachedPrinter = cachedPrinters.Find(p => p.Name == name);
            if (cachedPrinter is not null)
            {
                return cachedPrinter;
            }

            PrinterAddressResult? printer = await repository.GetQuery<PrinterAddress>()
                .AsNoTracking()
                .Where(p => p.Name == name)
                .Select(x => new PrinterAddressResult
                {
                    PrinterAddressId = x.PrinterAddressId,
                    Name = x.Name,
                    Url = x.Url,
                    PrivateUrl = x.PrivateUrl,
                    Format = x.Format
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (printer is null)
            {
                return null;
            }

            cachedPrinters.Add(printer);
            await cacheService.SetAsync(key, cachedPrinters, cancellationToken);

            return printer;
        }

        public async Task OrderingGroupAsync(string printerUrl, string printerName, string groupNumber, string customerCode)
        {
            string content = PrinterResourceZpl.OrderingGroup;
            Dictionary<string, string> values = new Dictionary<string, string>()
            {
                ["GroupNumber"] = groupNumber.Replace('"', ' '),
                ["CustomerCode"] = customerCode,
                ["CreationDate"] = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
            };

            await PrintDocumentAsync(printerUrl, printerName, content, values, 1);
        }

        public async Task ProductBarCodeAsync(string printerUrl, string printerName, string barCode, int copies)
        {
            string content = PrinterResourceEpl.Reception;
            Dictionary<string, string> values = new Dictionary<string, string>()
            {
                ["$CAB"] = barCode.Replace('"', ' ')
            };
            await PrintDocumentAsync(printerUrl, printerName, content, values, copies);
        }

        public async Task<Result> PrintDocumentAsync(string printerUrl, string printerName, string content,
            Dictionary<string, string> values,
            int copies,
            CancellationToken cancellationToken = default)
        {
            if (copies > 350)
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.NumberOfLabelsLimited, cancellationToken));
            }

            foreach (KeyValuePair<string, string> pair in values)
            {
                content = content.Replace(pair.Key, pair.Value);
            }

            string soapRequest = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                    <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" 
                                   xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" 
                                   xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                      <soap:Body>
                        <PrintContent xmlns=""http://wswebprinter.crossdesk.com"">
                          <printerName>{printerName}</printerName>
                          <tray>1</tray>
                          <content>{System.Security.SecurityElement.Escape(Convert.ToBase64String(Encoding.UTF8.GetBytes(content)))}</content>
                          <format>ZPL</format>
                          <copies>{copies}</copies>
                        </PrintContent>
                      </soap:Body>
                    </soap:Envelope>";

            StringContent requestContent = new StringContent(soapRequest, Encoding.UTF8, "text/xml");
            requestContent.Headers.Add("SOAPAction", "http://wswebprinter.crossdesk.com/PrintContent");

            HttpResponseMessage response = await printService.PrintContent(requestContent);
            if (!response.IsSuccessStatusCode)
            {
               throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.RemoteServerConnectionFailed, cancellationToken);
            }
            return Result.Success();
        }
        public async Task SortAsync(string printerUrl, string printerName, string barCode, string carrierName, string pickupPoint)
        {
            string content = PrinterResourceZpl.Expedition;
            var values = new Dictionary<string, string>
            {
                ["$IDENTIF"] = barCode.Replace('"', ' '),
                ["$CARRIER"] = carrierName.Replace('"', ' '),
                ["$PICKUP"] = pickupPoint.Replace('"', ' ')
            };

            if (carrierName.Length > 17)
            {
                carrierName = carrierName.Substring(0, 17);
            }


            await PrintDocumentAsync(printerUrl, printerName, content, values, 1);
        }
        public async Task SortSSCCAsync(string printerUrl, string printerName, string customerName, string ssccContent)
        {
            string content = PrinterResourceZpl.ExpeditionSSCC;
            var values = new Dictionary<string, string>
            {
                ["$CUSTOMER"] = customerName.Replace('"', ' '),
                ["$SSCC"] = ssccContent.Replace('"', ' ')
            };
            await PrintDocumentAsync(printerUrl, printerName, content, values, 1);
        }
    }
}

