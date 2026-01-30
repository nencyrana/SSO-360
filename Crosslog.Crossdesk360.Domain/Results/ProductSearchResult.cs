using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Results
{
    public class ProductSearchResult
    {
        #region Propriété
        public int WarehouseId { get; set; }
        public int CustomerId { get; set; }
        public int GroupNumber { get; set; }
        public string OrderNumber { get; set; }
        public string ProductCode { get; set; }
        public string BarCode { get; set; }
        public string BarCodeInternal { get; set; }
        public string ProductCodeExternal { get; set; }
        public int IsFoundByBarCode { get; set; }
        public int Quantity { get; set; }
        public int TotalQuantity { get; set; }
        public int State { get; set; }
        public string PrimaryInformation { get; set; }
        public string SecondaryInformation { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ResolutionLogin { get; set; }
        public int? ProductVariantId { get; set; }
        public string ProductVariantCode { get; set; }
        public string ProductVariantLabel { get; set; }
        public int? ProductVariantQuantity { get; set; }
        #endregion

        #region Constructeur
        public ProductSearchResult()
        {
        }
        #endregion
    }
}
