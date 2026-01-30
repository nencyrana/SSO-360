using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface ICrossDockingService
    {
        Task GenerateCrossdockingAsync(string supplyOrderNumber, CancellationToken cancellationToken);
    }
}
