using System;


namespace SalesAnalytics.App
{
    public class Dtos
    {
        //==========================================================Report shapes (query results)===========================================================
        public record CatalogItem(
            string Category,
            string Product,
            decimal Price);

        public record SaleSummary(
            int SaleId,
            string Customer,
            string Product,
            int Quantity,
            decimal Total,
            DateTime SaleDate);

        public record TopProduct(
            string Product, 
            int QuantitySold, 
            decimal Revenue);
    }
}
