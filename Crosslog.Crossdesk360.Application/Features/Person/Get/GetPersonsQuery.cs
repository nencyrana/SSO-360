using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Person.Get
{
    public class GetPersonsQuery : IRequest<Result>
    {
        public List<int>? Roles { get; set; }
        public List<int>? Profiles { get; set; }
        public List<int>? Departments { get; set; }
    }
}
