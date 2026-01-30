namespace Crosslog.Crossdesk360.Application.Features.Product.GetStatistics
{
    public class GetProductStatisticsResult
    {
        public int Total
        {
            get; set;
        }
        public required string OperationLabel
        {
            get; set;
        }
        public required string OperationType
        {
            get; set;
        }
    }
}
