using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.TerminateSortingVerification
{
    public class LocationProductVerifyResponse
    {
       public string LocationCode { get; set; } = string.Empty;
       public int DDLProductVariantId { get; set; }
    }
}
