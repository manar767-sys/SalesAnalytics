using System;
using System.Collections.Generic;
using SalesAnalytics.App.Data;
using SalesAnalytics.App.Practice;
using SalesAnalytics.App.Queries;
using static SalesAnalytics.App.Dtos;

namespace SalesAnalytics.App;

internal class Program
{
    static void Main()
    {
        RunMenu();
    }

    static void RunMenu()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Sales Analytics Dashboard ===");
            Console.WriteLine("1. Product catalog by category");
            Console.WriteLine("2. Sales sorted by date, then amount");
            Console.WriteLine("4. Top products");
            Console.WriteLine("5. Practice: Day 29 demos");
            Console.WriteLine("6. Browse sales");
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
                case 4:
                    ShowTopProducts();
                    break;
                case 5:
                    Day29.Run();
                    break;
                case 6:
                    BrowseSales();
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("That option is not available yet.");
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

    static void ShowTopProducts()
    {
        int maxProducts = SampleData.Products.Count;
        int count = ConsoleHelper.ReadIntInRange(
            $"How many top products to show (1-{maxProducts})? ", 1, maxProducts);

        Console.WriteLine();
        Console.WriteLine($"{"Product",-18} {"Qty",5} {"Revenue",12}");
        Console.WriteLine(new string('-', 37));

        foreach (var t in ProductQueries.GetTopProducts(count))
        {
            Console.WriteLine($"{t.Product,-18} {t.QuantitySold,5} {t.Revenue,12:N2}");
        } }
        public static void PrintSales(IEnumerable<SaleSummary> sales)
        {
            Console.WriteLine($"{"Id",-4} {"Customer",-10} {"Product",-18} {"Qty",4} {"Total",10} {"Date",12}");
            Console.WriteLine(new string('-', 62));

            foreach (var s in sales)
            {
                Console.WriteLine($"{s.SaleId,-4} {s.Customer,-10} {s.Product,-18} {s.Quantity,4} {s.Total,10:N2} {s.SaleDate,12:yyyy-MM-dd}");
            }
        }

        public static void BrowseSales()
        {
            const int pageSize = 5;
            int totalPages = SalesQueries.GetTotalPages(pageSize);
            int page = 1;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine($"--- Sales, page {page} of {totalPages} ---");
                PrintSales(SalesQueries.GetSalesPage(page, pageSize));

                Console.WriteLine("[N]ext   [P]revious   [B]ack to menu");
                string key = ConsoleHelper.ReadRequiredString("Choose: ").ToUpperInvariant();

                switch (key)
                {
                    case "N":
                        if (page < totalPages) page++;
                        else Console.WriteLine("You are already on the last page.");
                        break;
                    case "P":
                        if (page > 1) page--;
                        else Console.WriteLine("You are already on the first page.");
                        break;
                    case "B":
                        return;
                    default:
                        Console.WriteLine("Please enter N, P or B.");
                        break;
                }
            }
        }
    }
