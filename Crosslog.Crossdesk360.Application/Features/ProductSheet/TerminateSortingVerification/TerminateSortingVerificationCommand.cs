using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.TerminateSortingVerification
{
    public class TerminateSortingVerificationCommand : IRequest<Result>
    {
        public int groupNumber { get; set; } 
        public string Comment { get; set; } = string.Empty;
    }
}
