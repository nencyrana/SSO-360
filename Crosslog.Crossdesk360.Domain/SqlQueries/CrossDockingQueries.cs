namespace Crosslog.Crossdesk360.Domain.SqlQueries
{
    public static class CrossDockingQueries
    {
        public const string SQL_ORDER_LINES_GET =
            "select Product.ProductId, Product.ProductCode as Code, orderline.Quantity, CurrentQuantity as ReservedQuantity from orderline" +
            " inner join product on Product.ProductId = orderline.ProductId where orderline.CustomerId=?CustomerId" +
            " and OrderNumber=?OrderNumber and Type='P'";

    }
}
