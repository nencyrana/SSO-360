using Crosslog.Crossdesk360.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Carrier)]
    public class Carrier
    {
        public int CarrierId { get; set; }
        public string CarrierPlateformId { get; set; }
        public string? CarrierPlateformPickupPointId { get; set; } 
        public string CarrierServiceId { get; set; }
        public string CarrierCode { get; set; }
        public string Name { get; set; }
        public int CarrierTypeId { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? FaxNumber { get; set; } 
        public string? Parameter1 { get; set; } 
        public string? Parameter2 { get; set; } 
        public string? InterfaceCode { get; set; }
        public string? CarrierCodeExternal { get; set; } 
        public string CollectName { get; set; }
        public decimal RefundAmount { get; set; } 
        public decimal? MaximumWeightPack { get; set; } 
        public int PackageType { get; set; } 
        public int Type { get; set; } 
        public int PickupPoint { get; set; } 
        public string? TrackingUrl { get; set; }
        public string? ClaimRelationshipEmail { get; set; } 
        public int ClaimTaxRateId { get; set; } 
        public int PackReturn { get; set; }
        public int CarrierOptionRequired { get; set; } 
        public int InternationalPriceRequired { get; set; } 
        public int ClaimInvoice { get; set; } 
        public int Tracking { get; set; } 
        public int? VolumeDivider { get; set; } 
        public short Priority { get; set; } 
        public short PlanningBlocked { get; set; } 
        public short? PlanningBlockedDelay { get; set; }
        public bool Express { get; set; } 
        public bool Pod { get; set; } 
        public short ByPassInvoice { get; set; }
        public short IsReverse { get; set; }

       
    }
}
