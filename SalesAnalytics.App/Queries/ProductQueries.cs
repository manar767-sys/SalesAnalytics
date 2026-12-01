using System.Collections.Generic;
using System.Linq;
using SalesAnalytics.App.Data;
using static SalesAnalytics.App.Dtos;

namespace SalesAnalytics.App.Queries;

public static class ProductQueries
{
    public static IEnumerable<TopProduct> GetTopProducts(int count)
    {
        //day 29 task1 
        return SampleData.Products
            .Select(p => new TopProduct(
                p.Name,
                SampleData.Sales.Where(s => s.ProductId == p.Id).Sum(s => s.Quantity),
                SampleData.Sales.Where(s => s.ProductId == p.Id).Sum(s => s.Total)))
            .OrderByDescending(t => t.QuantitySold)
            .ThenByDescending(t => t.Revenue)
            .Take(count);
    }
}