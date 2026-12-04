
using System;
using System.Collections.Generic;
using System.Linq;
using SalesAnalytics.App.Data;
using static SalesAnalytics.App.Dtos;

namespace SalesAnalytics.App.Practice
{
    internal static class Day30
    {
        public static bool AnySaleAbove(decimal threshold)
        {
            return SampleData.Sales.Any(s => s.Total > threshold);
        }

        public static IEnumerable<Customer> CustomersWithPurchases()
        {
            return SampleData.Customers
                .Where(c => SampleData.Sales.Any(s => s.CustomerId == c.Id));
        }
        //one single feature to put in the dashboard
        public static bool AllProductsHaveValidPrices()
        {
            return SampleData.Products.All(p => p.Price > 0);
        }
        public static Customer? FindCustomerByEmail(string email)
        {
            return SampleData.Customers.FirstOrDefault(c =>
                c.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

       
        private static void OfTypeDemo()
        {
            var mixed = new List<object> { 1, "two", 3, 4.5, "five", new Customer(99, "Test", "t@example.com") };

            // PREDICTION: OfType<int>()      -> 1,3,
            // PREDICTION: OfType<string>()   -> "two", "five"
            // PREDICTION: OfType<double>()   -> 4.5
            // PREDICTION: OfType<Customer>() -> new Customer(99, "Test", "t@example.com")
            Console.WriteLine($"ints:      {string.Join(", ", mixed.OfType<int>())}");
            Console.WriteLine($"strings:   {string.Join(", ", mixed.OfType<string>())}");
            Console.WriteLine($"doubles:   {string.Join(", ", mixed.OfType<double>())}");
            Console.WriteLine($"customers: {string.Join(", ", mixed.OfType<Customer>())}");
        }
    }
}
