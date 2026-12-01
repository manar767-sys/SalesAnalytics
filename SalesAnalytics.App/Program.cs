using System;
using SalesAnalytics.App.Practice;
using SalesAnalytics.App.Queries;

namespace SalesAnalytics.App;

internal class Program
{
    static void Main()
    {
        Day29.MultipleEnumeration();
        Day29.PracticeProblems();
    }

    static void RunMenu()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Sales Analytics Dashboard ===");
            Console.WriteLine("1. Product catalog by category");
            Console.WriteLine("2. Sales sorted by date, then amount");
            Console.WriteLine("0. Exit");

            int choice = ConsoleHelper.ReadIntInRange("Choose an option: ", 0, 9);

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
    }

    static void ShowCatalog()
    {
        Console.WriteLine($"{"Category",-12} {"Product",-18} {"Price",10}");
        Console.WriteLine(new string('-', 42));

        foreach (var item in CatalogQueries.GetCatalog())
        {
            Console.WriteLine($"{item.Category,-12} {item.Product,-18} {item.Price,10:N2}");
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
}