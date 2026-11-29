using System.Collections.Generic;
using System.Linq;
using SalesAnalytics.App.Data;

namespace SalesAnalytics.App.Queries;

public static class SalesQueries
{
    public static IEnumerable<SaleSummary> GetSaleSummaries()
    {
        //tast3 //day31
        return SampleData.Sales.Select(s => new SaleSummary(
            s.Id,
            SampleData.Customers.First(c => c.Id == s.CustomerId).Name,
            SampleData.Products.First(c=>c.Id==s.ProductId).Name,
            s.Quantity,
            s.SaleDate));
    }
}