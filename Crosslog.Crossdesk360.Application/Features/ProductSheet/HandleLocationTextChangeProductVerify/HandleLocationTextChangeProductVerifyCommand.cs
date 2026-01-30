using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleLocationTextChangeProductVerify
{
    public class HandleLocationTextChangeProductVerifyCommand : IRequest<Result>
    {
        public int groupNumber { get; set; }
        public string LocationText { get; set; } = string.Empty;
        public string ProductCodeText { get; set; } = string.Empty;
    }

}
