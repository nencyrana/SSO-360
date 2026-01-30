using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Person.Get
{
    public class GetPersonsResult
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Email { get; set; }
        public bool Active { get; set; }
        public int LanguageId { get; set; }
        public string Password { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string Token { get; set; }
    }

}
