using Crosslog.Crossdesk360.Domain.Models;

namespace Crosslog.Crossdesk360.Application.Features.ControleColis.GetControlPack
{
    public class GetControlPackResult
    {
        public ControlPackResult ControlPack { get; set; }
        public string ProductCode { get; set; }
    }

    public class ControlPackResult
    {
        #region Customs Entities
        public class OrderRetail
        {
            public int ProductId
            { get; set; }
            public string ProductCode
            {
                get; set;
            }
            public string BarCode
            {
                get; set;
            }
            public string ProductName
            {
                get; set;
            }
            public string Model
            {
                get; set;
            }
            public string Size
            {
                get; set;
            }
            public string Color
            {
                get; set;
            }
            public int TotalQuantity
            {
                get; set;
            }
            public int Quantity
            {
                get; set;
            }
            public int LeftQuantity
            {
                get; set;
            }
            public int QuantityToTransfert { get; set; }
            public int RemainingTransfertQuantity { get; set; }
            public decimal ProductWeight { get; set; }
        }
        #endregion

        public int CustomerId
        {
            get;
            set;
        }

        public string OrderNumber
        {
            get;
            set;
        }

        public bool ControlBtoB
        {
            get;
            set;
        }

        public string ControlType
        {
            get;
            set;
        }

        public List<OrderRetail> OrderRetails
        {
            get;
            set;
        }

        public List<TemporaryPack> TemporaryPacks
        {
            get;
            set;
        }

        public List<TemporaryPackRetail> TemporaryPackRetails
        {
            get;
            set;
        }
    }
}
