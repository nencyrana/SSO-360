using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Declaration.TruckTextChanged;
using Crosslog.Crossdesk360.Common.Abstractions;
using System.Globalization;
using static Crosslog.Crossdesk360.Domain.RequestModels.RepartitionRequests;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class DeclarationService(IRepartitionService repartitionService,
        IUserContext userContext,IPrinterService printerService,IGlobalCustomerService globalCustomerService) : IDeclarationService
    {
        public async Task<TruckTextChangedResult?> TruckTextChangedAsync(string truckTxt, string truckLicensePlateTxt , string truckLicenseSealNumberTxt ,string printName, CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;
            if (!string.IsNullOrEmpty(truckTxt))
            {
                string printerDocumentUrl = (await printerService.GetPrinterByNameAsync(printName, ctx))?.Url ?? string.Empty;
                List<string> documentsId =await repartitionService.DeclareTruckAsync(new DeclareTruckRequest
                {
                    TruckId = int.Parse(truckTxt,CultureInfo.InvariantCulture),
                    LicensePlate = truckLicensePlateTxt,
                    SealNumber = truckLicenseSealNumberTxt,
                    PrinterName = printName,
                    PrinterUrl = printerDocumentUrl,
                    CustomerId = customerId
                }, ctx);
                //if (CurrentUserEntity.HaveShell && CurrentUserEntity.LocalPrint && documentsId.Length > 0)
                if(false)
                {
                    for (int i = 0; i < documentsId.Count; i++)
                    {
                        documentsId[i] += "=1;";
                    }
                }
                string exportTracking = await globalCustomerService.GetParameterValueAsync(customerId, "export_tracking", ctx);
                return new TruckTextChangedResult
                {
                    DocumentsId = documentsId,
                    ExportTracking = exportTracking
                };
            }
            return null;
        }
    
    }
}
