

using System;

namespace SalesAnalytics.App;

public record Customer(
    int Id,
    string Name,
    string Email
);

public record Product(
    int Id,
    string Name,
    int CategoryId,
    decimal Price
);

public record Category(
    int Id,
    string Name
);

public record Sale(
    int Id,
    int CustomerId,
    int ProductId,
    int Quantity,
    decimal UnitPrice,
    decimal DiscountPercent,
    DateTime SaleDate)
{
    public decimal Total => Quantity * UnitPrice * (1 - DiscountPercent / 100m);
}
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