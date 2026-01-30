using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Results
{
    public class ClaimResult
    {
        public int ClaimId
        {
            get; set;
        }
        public int CustomerId
        {
            get; set;
        }
        public string CustomerCode
        {
            get; set;
        }
        public string CarrierServiceName
        {
            get; set;
        }
        public string CustomerName
        {
            get; set;
        }
        public string Code
        {
            get; set;
        }
        public string OrderNumber
        {
            get; set;
        }
        public string OrderState
        {
            get; set;
        }
        public DateTime OrderDate
        {
            get; set;
        }
        public string LastName
        {
            get; set;
        }
        public string ZipCode
        {
            get; set;
        }
        public string CountryCode
        {
            get; set;
        }
        public string CountryName
        {
            get; set;
        }
        public string CreatedLogin
        {
            get; set;
        }
        public DateTime CreatedDate
        {
            get; set;
        }
        public DateTime UpdatedDate
        {
            get; set;
        }
        public string PackNumber
        {
            get; set;
        }
        public string[] TrackingNumber
        {
            get; set;
        }
        public string[] TrackingUrls
        {
            get; set;
        }
        public List<StandardListResult> trackings
        {
            get; set;
        }
        public int GlobalState
        {
            get; set;
        }
        public string State
        {
            get; set;
        }
        public string Login
        {
            get; set;
        }
        public string UpdatedLogin
        {
            get; set;
        }
        public string Comment
        {
            get; set;
        }
        public string Number
        {
            get; set;
        }
        public string CarrierName
        {
            get; set;
        }
        public string NatureName
        {
            get; set;
        }
        public string NatureCode
        {
            get; set;
        }
        public Guid? CustomerInvoiceId
        {
            get; set;
        }
        public Guid? CarrieInvoiceId
        {
            get; set;
        }
        public int OwnerAuthenticationUserId
        {
            get; set;
        }
        public int ClaimRecipientId
        {
            get; set;
        }
        public int? ClaimCategoryId
        {
            get; set;
        }
        public string ClaimCategoryLabel
        {
            get; set;
        }
        public int BrandId
        {
            get; set;
        }
        public string Recipient
        {
            get; set;
        }
        public string Attribution
        {
            get; set;
        }
        public string BrandName
        {
            get; set;
        }
        public string Tracking
        {
            get; set;
        }
        public string ExternalReference
        {
            get; set;
        }
        public List<ReminderResult> Reminders
        {
            get; set;
        }

        public List<EventResult> Events
        {
            get; set;
        }

        public class EventResult
        {
            public DateTime Date
            {
                get; set;
            }
            public string State
            {
                get; set;
            }
            public string LabelState
            {
                get; set;
            }
            public string Comment
            {
                get; set;
            }
            public string Login
            {
                get; set;
            }
            public string TreatmentCode
            {
                get; set;
            }
        }

        public class ReminderResult
        {
            public DateTime ReminderDate
            {
                get; set;
            }
            public string Login
            {
                get; set;
            }
            public string Comment
            {
                get; set;
            }
        }

        public class StandardListResult
        {
            public string Id { get; set; }
            public string Label { get; set; }
            public string Information { get; set; }
            public string ShippingDate { get; set; }

            public StandardListResult()
            {
            }

            public StandardListResult(string id, string label, string information)
            {
                Id = id;
                Label = label;
                Information = information;
            }

            public StandardListResult(string id, string label, string information, string shippingDate)
            {
                Id = id;
                Label = label;
                Information = information;
                ShippingDate = shippingDate;
            }
        }
    }

    public class ClaimByStateResult
    {
        public int ClaimId { get; set; }
        public int Number { get; set; }
        public string OrderNumber { get; set; }
        public int GlobalState { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string Login { get; set; }
        public string Comment { get; set; }
        public string State { get; set; }
        public string CarrierName { get; set; }
        public string CountryName { get; set; }
    }

    public class ToppageClaimQueryResult
    {
        public int State { get; set; }
        public int Total { get; set; }
    }
}
