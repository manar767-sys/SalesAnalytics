using System.Collections.Generic;
using System.Linq;
using SalesAnalytics.App.Data;
using static SalesAnalytics.App.Dtos;

namespace SalesAnalytics.App.Queries;

public static class SalesQueries
{
    
        //task3 //day31 //day32
        public static IEnumerable<SaleSummary> GetSalesSortedByDateThenAmount()
    {
        return SampleData.Sales
            .OrderByDescending(s=>s.SaleDate)
            .ThenByDescending(s=>s.Total)
            .Select(s => new SaleSummary(
            s.Id,
            SampleData.Customers.First(c => c.Id == s.CustomerId).Name,
            SampleData.Products.First(c => c.Id == s.ProductId).Name,
            s.Quantity,
            s.Total,
            s.SaleDate));
    }

}
