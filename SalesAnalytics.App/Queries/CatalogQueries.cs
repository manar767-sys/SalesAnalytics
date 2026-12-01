using System.Collections.Generic;
using System.Linq;
using SalesAnalytics.App.Data;
using static SalesAnalytics.App.Dtos;


namespace SalesAnalytics.App.Queries;

public static class CatalogQueries
{
    public static IEnumerable<CatalogItem> GetCatalog()
    {
        //task3 //day31
        var categoriesWithProducts = SampleData.Categories.SelectMany(       //outer is category
        c => SampleData.Products.Where(p => c.Id == p.CategoryId),           // inner => products of THIS category ---lambda 1 is reterving all products  that belong to a THIS category
       (c, p) => new CatalogItem(c.Name, p.Name, p.Price));
        return categoriesWithProducts;
    }
}