namespace Crosslog.Crossdesk360.Domain.SqlQueries
{
    public class ManageReturnQueries
    {
        public const string SQL_PRODUCTCODE_GET =
                @"select	 
                            product.ProductCode, 
product.CustomerId,  
0 IsFoundByBarCode, 
null ProductVariantId, 
null ProductVariantCode, 
null ProductVariantLabel, 
null ProductVariantQuantity       
            from 
	            product 
                inner join ({0}) params on product.CustomerId = params.pCustomerId
							               and product.ProductCode = params.pPRoductCode                                                                              
            union all
            select	 
                product.ProductCode, 
                product.CustomerId,  
                1 IsFoundByBarCode, 
                null ProductVariantId, 
                null ProductVariantCode, 
                null ProductVariantLabel, 
                null ProductVariantQuantity           
            from 
	            product  
                inner join ({0}) params on product.CustomerId = params.pCustomerId
							               and product.BarCode = params.pPRoductCode                                                                                                                                                             
            union all
            select	 
                product.ProductCode, 
                product.CustomerId,  
                1 IsFoundByBarCode, 
                null ProductVariantId, 
                null ProductVariantCode, 
                null ProductVariantLabel, 
                null ProductVariantQuantity           
            from 
	            product  
                inner join ({0}) params on product.CustomerId = params.pCustomerId
							               and product.BarCodeInternal = params.pPRoductCode                                                                                                       
            union all
            select	 
                product.ProductCode, 
                product.CustomerId, 
                1 IsFoundByBarCode, 
                null ProductVariantId, 
                null ProductVariantCode, 
                null ProductVariantLabel, 
                null ProductVariantQuantity           
            from 
	            product  
                inner join ({0}) params on product.CustomerId = params.pCustomerId
							               and product.ExternalCode = params.pPRoductCode                                                                                               
            union all
            select	 
                product.ProductCode, 
                product.CustomerId,  
                1 IsFoundByBarCode, 
                null ProductVariantId, 
                null ProductVariantCode, 
                null ProductVariantLabel, 
                null ProductVariantQuantity           
            from 
	            product                       
                inner join ({0}) params on product.CustomerId = params.pCustomerId
							               and (product.ProductId, pProductCode) in (select 
																			            productid, 
																			            productbarcode.BarCode 
																	  	             from 
																			            productbarcode)
            union all
            select	 
                product.ProductCode, 
                product.CustomerId,  
                0 IsFoundByBarCode, 
                productvariant.ProductVariantId, 
                productvariant.ProductVariantCode, 
                productvariant.Label ProductVariantLabel, 
                productvariant.Quantity ProductVariantQuantity           
            from 
	            productvariant
                inner join ({0}) params on productvariant.CustomerId = params.pCustomerId
							               and productvariant.ProductVariantCode = params.pPRoductCode
	            inner join product on product.CustomerId = productvariant.CustomerId
						              and product.ProductCode = productvariant.ProductCode
						              and productvariant.Quantity > 0";
    }
}
