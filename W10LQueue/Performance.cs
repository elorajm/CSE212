using System;
using System.Diagnostics;

/// <summary>
/// Measures performance of Enqueue, Dequeue, Peek, and Contains
/// for different queue sizes using Stopwatch.ElapsedTicks.
/// </summary>
public static class Performance
{
    public static void Run()
    {
        Console.WriteLine("\n=== PERFORMANCE TESTING ===");

        // Different queue sizes to test
        int[] sizes = { 10, 100, 1_000, 10_000, 50_000 };

        foreach (int size in sizes)
        {
            var q = new LQueue<int>();

            // Pre-fill queue with 'size' elements
            for (int i = 0; i < size; i++)
                q.Enqueue(i);

            Console.WriteLine($"\nQueue Size: {size}");

            long peekTime = Time(() => q.Peek());
            long enqueueTime = Time(() => q.Enqueue(9999));
            long dequeueTime = Time(() => q.Dequeue());
            long containsTime = Time(() => q.Contains(-1)); // should scan whole list

            Console.WriteLine($"Peek:\t\t{peekTime} ticks (expected O(1))");
            Console.WriteLine($"Enqueue:\t{enqueueTime} ticks (amortized O(1))");
            Console.WriteLine($"Dequeue:\t{dequeueTime} ticks (expected O(n))");
            Console.WriteLine($"Contains:\t{containsTime} ticks (expected O(n))");

            // You will use numbers like these in your Week 14 report
        }
    }

    /// <summary>
    /// Helper method to time a single action.
    /// </summary>
    private static long Time(Action action)
    {
        var sw = Stopwatch.StartNew();
        action();
        sw.Stop();
        return sw.ElapsedTicks;
    }
}
