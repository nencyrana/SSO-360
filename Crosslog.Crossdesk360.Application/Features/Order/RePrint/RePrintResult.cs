using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Order.RePrint
{
    public class RePrintResult
    {
        public List<string> PrinterParcelDocuments { get; set; } = new List<string>();
        public List<string> PrinterA4Documents { get; set; } = new List<string>();
        public List<string> PrinterDirectOrder { get; set; } = new List<string>();
        public List<string> PrinterDirectPcl { get; set; } = new List<string>();
    }
}
