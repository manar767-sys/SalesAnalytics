using System;
using System.Collections.Generic;
using System.Linq;
using SalesAnalytics.App.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SalesAnalytics.App.Practice;

internal static class Day29
{
    public static void Run()
    {
        Console.WriteLine("--- 1. Deferred Where ---");
        DeferredExecution();
        // add the others as you finish them
    }

    private static void DeferredExecution()
    {
        var sales = new List<Sale>(SampleData.Sales);

        // PREDICTION: which prints first, "Query created" or the lambda's messages?
        var query = sales.Where(s =>
        {
            Console.WriteLine($"  checking sale {s.Id}");
            return s.Total >= 500;
        });

        Console.WriteLine("Query created");

        Console.WriteLine("Now enumerating:");
        foreach (var s in query)
        {
            Console.WriteLine($"  -> sale {s.Id}, total {s.Total:N2}");
        } }
        public static void MultipleEnumeration()
        { 
        var sales = new List<Sale>(SampleData.Sales);
        int checks = 0;

        var query = sales.Where(s =>
        {
            checks++;                       // counts every time the lambda runs
            return s.Total >= 500;
        });

        // PREDICTION: after these two lines, checks will be ____
        int count = query.Count();          // first enumeration
        Console.WriteLine($"After Count(): checks = {checks}");

        foreach (var s in query) { }        // second enumeration
        Console.WriteLine($"After foreach:  checks = {checks}");

        // Now with a snapshot
        checks = 0;
        var snapshot = query.ToList();      // enumerates once
        int c1 = snapshot.Count;            // no lambda runs
        int c2 = snapshot.Count(s => s.Quantity > 0);   // runs a different lambda, not the one above
        Console.WriteLine($"After ToList and two uses: checks = {checks}");
    }

    public static void PracticeProblems()
    {
        // ---- Problem 1 ----
        {
            var list = new List<int> { 1, 2, 3 };
            var q = list.Select(x => x * 2);
            list.Add(4);
            // PREDICTION: 4
            Console.WriteLine($"P1: {q.Count()}");
        }

        // ---- Problem 2 ----
        {
            var list = new List<int> { 1, 2, 3 };
            var q = list.Select(x => x * 2).ToList();
            list.Add(4);
            // PREDICTION: 3=> to list is deffered
            Console.WriteLine($"P2: {q.Count}");
        }

        // ---- Problem 3 ----
        {
            var list = new List<int> { 1, 2, 3 };
            //this where is deffered
            var q = list.Where(x =>
            {
                Console.WriteLine($"  P3 checking {x}");
                return x > 1;
            });
            // PREDICTION: how many "checking" lines? two =>false,tru  =>only one tru condition for any to run
            //Console.WriteLine($"P3: {q.Any()}") has to build the string first. Building it calls q.Any(), which runs the query and prints the "checking" lines. Only then does WriteLine print the finished string. So the lambda's output comes first, even though it's written inside the line that prints "P3".
            Console.WriteLine($"P3: {q.Any()}");
        }

        // ---- Problem 4 ----
        {
            var list = new List<int> { 1, 2, 3 };
            int checks = 0;
            var q = list.Where(x =>
            {
                checks++;
                return x > 1;
            });
            int count = q.Count(); //count is 2 check is 
            int first = q.First(); //first is 2
            // PREDICTION: total checks = 5 not 3    First() didn't remember anything from Count(). It ran the whole filter again from element 1.
            Console.WriteLine($"P4: count={count}, first={first}, checks={checks}");
        }

        // ---- Problem 5a: for loop ----
        {
            var funcs = new List<Func<int>>();
            for (int i = 0; i < 3; i++)
                funcs.Add(() => i);
            // PREDICTION: 3,3,3
            Console.WriteLine($"P5a: {string.Join(",", funcs.Select(f => f()))}");
        }

        // ---- Problem 5b: foreach loop ----
        {
            var funcs = new List<Func<int>>();
            foreach (int i in new[] { 0, 1, 2 })
                funcs.Add(() => i);
            // PREDICTION: 0,1,2
            Console.WriteLine($"P5b: {string.Join(",", funcs.Select(f => f()))}");
        }

        // ---- Problem 6 ----
        // In one sentence of your own: why is it risky to return a deferred
        // query from a method?
        // ANSWER: when its time to use the variable there might be a chnges that come before a deffered return of a query

        //Two further risks
        //Repeated work: every enumeration reruns the query, as in problem 4(5 checks instead of 3).
        //Late errors: an exception inside the lambda, such as a null value or a failed lookup, surfaces at the enumeration site, not inside the method that built the query. That's confusing to debug.
    }
}
