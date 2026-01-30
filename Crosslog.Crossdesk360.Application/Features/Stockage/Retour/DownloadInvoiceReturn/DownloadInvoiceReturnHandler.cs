using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.DownloadInvoiceReturn
{
    public class DownloadInvoiceReturnHandler(IReturnService returnService,IHelperService helperService,ILogger<DownloadInvoiceReturnHandler> logger)
    : IRequestHandler<DownloadInvoiceReturnQuery, Result>
    {
        public async Task<Result> Handle(DownloadInvoiceReturnQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var fileData = await returnService.DownloadInvoiceReturnAsync(
                    request.ReturnNumber,
                    request.OrderNumber,
                    cancellationToken);

                return Result.Success(fileData);
            }, logger);
        }
    }

}
