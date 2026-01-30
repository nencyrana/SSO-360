using Crosslog.Crossdesk360.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Results
{
    public class ProductInformationsInGS1Result
    {
        public ProductInformationsInGS1 ProductInformationsInGS1 { get; set; } = new();
        public string ProductCode { get; set; }
        public string LotCode { get; set; }
        public string LotDate { get; set; }
    }
}
