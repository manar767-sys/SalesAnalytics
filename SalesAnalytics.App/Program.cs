using System;
using SalesAnalytics.App.Queries;
using System.Globalization;

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== Sales Analytics Dashboard ===");
    Console.WriteLine("1. Product catalog by category");
    Console.WriteLine("2. Sales Summary");
    Console.WriteLine("0. Exit");
    Console.Write("Choose an option: ");

    string? input = Console.ReadLine();

    if (!int.TryParse(input, out int choice))
    {
        Console.WriteLine("Please enter a number.");
        continue;
    }

    switch (choice)
    {
        case 1:
            ShowCatalog();
            break;
        case 2:
            ShowSales();
            break;
        case 0:
            return;
        default:
            Console.WriteLine("Unknown option.");
            break;
    }
}

static void ShowCatalog()
{
    foreach (var item in CatalogQueries.GetCatalog())
    {
        Console.WriteLine($"{item.Category,-12} {item.Product,-18} {item.Price,10:N2}");   // <- this line
    }
}
static void ShowSales()
{
    Console.WriteLine($"{"Id",-4} {"Customer",-10} {"Product",-18} {"Qty",4} {"Total",10} {"Date",12}");
    Console.WriteLine(new string('-', 62));

    foreach (var s in SalesQueries.GetSalesSortedByDateThenAmount())
    {
        Console.WriteLine($"{s.SaleId,-4} {s.Customer,-10} {s.Product,-18} {s.Quantity,4} {s.Total,10:N2} {s.SaleDate,12:yyyy-MM-dd}");
    }

}