using System;
using System.Collections.Generic;
using System.Linq;
using SalesAnalytics.App.Data;
using static SalesAnalytics.App.Dtos;

namespace SalesAnalytics.App.Queries;

public static class SalesQueries
{
    public static IEnumerable<SaleSummary> GetSaleSummaries()
    {
        return SampleData.Sales
            .Select(ToSummary);
    }

    public static IEnumerable<SaleSummary> GetSalesSortedByDateThenAmount()
    {
        return SampleData.Sales
            .OrderBy(s => s.SaleDate)
            .ThenByDescending(s => s.Total)
            .Select(ToSummary);
    }

    // Turns one Sale into one SaleSummary (looks up the customer and product names)
    public static SaleSummary ToSummary(Sale s)
    {
        string customer = SampleData.Customers.First(c => c.Id == s.CustomerId).Name;
        string product = SampleData.Products.First(p => p.Id == s.ProductId).Name;

        return new SaleSummary(
            s.Id,
            customer,
            product,
            s.Quantity,
            s.Total,
            s.SaleDate);
    }
    public static IEnumerable<SaleSummary> GetSalesPage(int page, int pageSize)
    {
        return SampleData.Sales
            .OrderBy(s => s.SaleDate)
            .ThenBy(s => s.Id)                  // tie-breaker so the order is always the same
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(SalesQueries.ToSummary);
    }

    public static int GetTotalPages(int pageSize)
    {
        return (int)Math.Ceiling(SampleData.Sales.Count / (double)pageSize);
    }
}