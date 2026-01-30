using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Product.CreateProduct;
using Crosslog.Crossdesk360.Application.Features.Product.GetImportModel;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Product.ImportProducts
{
    public class ImportProductsHandler(IImportOrderService importOrderService, ILogger<ImportProductsHandler> logger, IHelperService helperService) : IRequestHandler<ImportProductsCommand, Result>
    {
        public async Task<Result> Handle(ImportProductsCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await importOrderService.ImportProductsAsync(command, cancellationToken);
                return result;
            }, logger);
        }
    }
}
