using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Results
{
    public class GetOrderNumberResult
    {
        public int CustomerId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;

    }
}
