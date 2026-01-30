using Crosslog.Crossdesk360.Application.Features.Person.Get;
using Crosslog.Crossdesk360.Common.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IPersonsService
    {
        Task<List<GetPersonsResult>> GetPersonsAsync(GetPersonsQuery query, CancellationToken cancellationToken = default);
    }
}
