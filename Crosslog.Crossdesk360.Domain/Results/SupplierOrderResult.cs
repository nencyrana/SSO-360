using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Crosslog.Crossdesk360.Domain.Results
{
    public class SupplierOrderResult : IRequest<Result>
    {
        public int SupplierOrderId
        {
            get; set;
        }
        public DateTime? ArrivalDate
        {
            get; set;
        }
        public DateTime? OrderedDate
        {
            get; set;
        }
        public string OrderNumber
        {
            get; set;
        }
        public string? ExternalOrderNumber
        {
            get; set;
        }
        public string? OrderNumberMother
        {
            get; set;
        }
        public string? State
        {
            get; set;
        }
        public string? DeliveryOrderNumber
        {
            get; set;
        }
        public string? DeliveryOrderState
        {
            get; set;
        }
        public DateTime? DeliveryDate
        {
            get; set;
        }
        public string? StateLabel
        {
            get; set;
        }
        public string SupplierName
        {
            get; set;
        }
        public string? CustomsDeclarationNumber
        {
            get; set;
        }
        public string Comment
        {
            get; set;
        }
        public int? CustomsDeclarationId
        {
            get; set;
        }
        public int TotalInitialQuantity
        {
            get; set;
        }
        public int TotalCurrentQuantity
        {
            get; set;
        }
        public int TotalQuantity
        {
            get; set;
        }
        public int TotalOrderedQuantity
        {
            get; set;
        }
        public List<LineResults> Lines
        {
            get; set;
        }
        public List<EventResults>? Events
        {
            get; set;
        }
        public List<OrderedResult>? Ordereds
        {
            get; set;
        }
        public DateTime? CreatedDate
        {
            get; set;
        }
        public int ToleratedRetailCount
        {
            get; set;
        }

        public string ReceptionTolerance
        {
            get { return ToleratedRetailCount > 0 ? "Oui" : "Non"; }
        }

        public class LineResults
        {
            public string Code
            {
                get; set;
            }
            public string? LotCode
            {
                get; set;
            }
            public DateTime? ExpiredDate
            {
                get; set;
            }
            public string Label
            {
                get; set;
            }
            public int InitialQuantity
            {
                get; set;
            }
            public int CurrentQuantity
            {
                get; set;
            }
            public int OrderedQuantity
            {
                get; set;
            }
            public string BarCode
            {
                get; set;
            }
            public string Supplier
            {
                get; set;
            }
            public string ExternalCode
            {
                get; set;
            }
            public int TaxCode
            {
                get; set;
            }
            public decimal UnitPrice
            {
                get; set;
            }
            public List<productSerialNumberResult>? ProductSerialNumbers
            {
                get; set;
            }
        }

        public class EventResults
        {
            public string StateLabel
            {
                get; set;
            }
            public int SupplierOrderEventId
            {
                get; set;
            }
            public string Code
            {
                get; set;
            }
            public DateTime CreatedDate
            {
                get; set;
            }
            public string CreatedLogin
            {
                get; set;
            }
            public string State
            {
                get; set;
            }
            public string Comment
            {
                get; set;
            }
            public string OrderNumber
            {
                get; set;
            }
        }

        public class OrderedResult
        {
            public string SupplierArrivalId
            {
                get; set;
            }
            public string SupplierArrivalRetailId
            {
                get; set;
            }
            public DateTime SupplierArrivalRetailDate
            {
                get; set;
            }
            public string ProductCode
            {
                get; set;
            }
            public string ProductLabel
            {
                get; set;
            }
            public string Quantity
            {
                get; set;
            }
            public string ArrivalDate
            {
                get; set;
            }
            public string OrderedDate
            {
                get; set;
            }
        }
        public class productSerialNumberResult
        {
            public string ProductCode
            {
                get; set;
            }
            public int ProductId
            {
                get; set;
            }
            public string SerialNumber
            {
                get; set;
            }
            public string SupplierOrder
            {
                get; set;
            }
            public int SupplierOrderId
            {
                get; set;
            }
            public string StockState
            {
                get; set;
            }
            public int StockStateId
            {
                get; set;
            }
            public string SerialNumberInternalState
            {
                get; set;
            }
            public int SerialNumberInternalStateId
            {
                get; set;
            }
            public DateTime CreatedDate
            {
                get; set;
            }
            public string CreatedLogin
            {
                get; set;
            }
            public DateTime LastModifDate
            {
                get; set;
            }
            public string LastModifLogin
            {
                get; set;
            }
        }
    }
}
