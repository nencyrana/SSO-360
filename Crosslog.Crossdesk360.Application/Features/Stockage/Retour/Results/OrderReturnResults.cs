namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results
{
    public class OrderReturnBase
    {
        public int OrderReturnId { get; set; }
        public int CustomerId { get; set; }
        public string ReturnNumber { get; set; }
        public string MotiveCode { get; set; }
        public string OrderNumber { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string Comment { get; set; }
        public string CustomerEmail { get; set; }
        public string State { get; set; }
    }

    public class OrderReturnSqlResults : OrderReturnBase
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int ProductQuantity { get; set; }
        public int ProductQuantityReceipt { get; set; }
        public int OrderReturnRetailId { get; set; }
        public string QualityCode { get; set; }
        public string QualityLabel { get; set; }
    }

    public class LinesResult
    {
        public int OrderReturnRetailId { get; set; }
        public string Code { get; set; }
        public string BarCode { get; set; }
        public string BarCodeInternal { get; set; }
        public string ExternalCode { get; set; }
        public string Label { get; set; }
        public string BtnDecreaseQty { get; set; }
        public int InitialQuantity { get; set; } // Qt - returned + Rubbish
        public int CurrentQuantity { get; set; }
        public bool NewProduct { get; set; }
        public string LineInformationTable { get; set; }
        public string QualityCode { get; set; }
        public string QualityLabel { get; set; }
    }


    }
