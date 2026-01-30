using Crosslog.Crossdesk360.Application.Features.Localization.Get;
using Crosslog.Crossdesk360.Application.Features.Menus.Get;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Menus.GetById
{
    public class GetMenuByIdResult
    {
        public int MenuId { get; set; }
        public int? ParentId { get; set; }
        public int ApplicationId { get; set; }
        public string Path { get; set; }
        public int? IconId { get; set; }
        public int Order { get; set; }
        public int LocalizationLabelId { get; set; }
        public bool IsOnProduction { get; set; }
    }
}
