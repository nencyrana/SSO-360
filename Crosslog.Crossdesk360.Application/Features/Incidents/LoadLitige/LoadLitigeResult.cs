using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.LoadLitige
{
    public class LoadLitigeResult
    {
        public ClaimResult claimResult { get; set; }
        public List<ItemListResult> ddlDestinataire { get; set; }
        public List<ItemListResult> ddlAffectation { get; set; }
        public List<ItemListResult> ddlInternalState { get; set; }
        public List<StandardListResult> ddlClaimState { get; set; }
        public List<DocumentGridResult> ddlFacture { get; set; }
        public List<StandardListResult> ddlStateManual { get; set; }
    }
 
    public class ClaimTrackingInfo
    {
        public string TrackingNumber { get; set; }
        public string Name { get; set; }
        public string TrackingUrl { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class ClaimEventInfo
    {
        public string Comment { get; set; }
        public DateTime EventDate { get; set; }
        public string Login { get; set; }
        public int StateCode { get; set; }
        public string Label { get; set; }
        public string TreatmentCode { get; set; }
    }
    public class ClaimReminderInfo
    {
        public DateTime ReminderDate { get; set; }
        public string Login { get; set; }
        public string Comment { get; set; }
    }


}
