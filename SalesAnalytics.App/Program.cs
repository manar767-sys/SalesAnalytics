using System;
using SalesAnalytics.App.Queries;
using System.Globalization;

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== Sales Analytics Dashboard ===");
    Console.WriteLine("1. Product catalog by category");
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