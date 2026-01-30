using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Preparation.GetOrderPrinterDocuments
{
    public class GetOrderPrinterDocumentsQuery:IRequest<Result>
    {
        public string? OrderNumber {  get; set; }
        public string? PackNumbersFiltered { get; set; } = "";
        public bool AlertGiftCard { get; set;} = false;
        public bool? PrintPackDocuments { get; set;} = null;

    } 
}
