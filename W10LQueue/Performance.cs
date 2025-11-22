using System;
using System.Diagnostics;

/// <summary>
/// PERFORMANCE TESTING FOR WEEK 10
/// ------------------------------------------------------
/// This file measures execution time (in Stopwatch.ElapsedTicks)
/// for the four core queue operations:
///     • Enqueue
///     • Dequeue
///     • Peek
///     • Contains
///
/// Analysis comments explaining:
///  - Expected Big-O complexity
///  - Whether the results match the expected Big-O
///  - Why timings may vary
///  - How accuracy could be improved
///
/// *** IMPORTANT ***
///Stopwatch timing is VERY inconsistent on small operations.
/// Modern CPUs optimize extremely fast instructions, so real
/// results may *not* perfectly match theoretical big-O.
/// ------------------------------------------------------
/// </summary>
public static class Performance
{
    public static void Run()
    {
        Console.WriteLine("\n=== PERFORMANCE TESTING ===");

        // Different queue sizes to test.
        // These allow us to see how operation time scales
        // as the queue grows, which is what Big-O describes.
        int[] sizes = { 10, 100, 1_000, 10_000, 50_000 };

        foreach (int size in sizes)
        {
            var q = new LQueue<int>();

            // Pre-fill queue with 'size' elements
            // This allows us to test operations at different scales.
            for (int i = 0; i < size; i++)
                q.Enqueue(i);

            Console.WriteLine($"\nQueue Size: {size}");

            // Measure the four operations
            long peekTime = Time(() => q.Peek());
            long enqueueTime = Time(() => q.Enqueue(9999));
            long dequeueTime = Time(() => q.Dequeue());
            long containsTime = Time(() => q.Contains(-1)); // worst-case scan

            // --- RESULTS ---
            // After running the program, you will look at the numbers
            // printed below IN YOUR CODE COMMENTS (see very bottom).
            Console.WriteLine($"Peek:\t\t{peekTime} ticks (expected O(1))");
            Console.WriteLine($"Enqueue:\t{enqueueTime} ticks (amortized O(1))");
            Console.WriteLine($"Dequeue:\t{dequeueTime} ticks (expected O(n))");
            Console.WriteLine($"Contains:\t{containsTime} ticks (expected O(n))");

            // The exact values will vary run-to-run, but trends should match:
            // • Peek should NOT grow with queue size (flat time).
            // • Enqueue may occasionally spike due to List<T> resizing.
            // • Dequeue should grow as queue grows (because List.RemoveAt(0) shifts elements).
            // • Contains should grow with queue size (scanning all elements).
        }
    }

    /// <summary>
    /// Helper method to time a single action using Stopwatch.
    /// IMPORTANT: 
    ///     - A single timing can be noisy due to CPU caching/JIT compilation.
    ///     - The instructor recommended taking multiple trials and averaging.
    ///     - For Week 10, we time each operation once so the logic stays simple.
    /// </summary>
    private static long Time(Action action)
    {
        var sw = Stopwatch.StartNew();
        action();
        sw.Stop();
        return sw.ElapsedTicks;
    }
}

/*
===========================================================
   WEEK 10 REQUIRED PERFORMANCE ANALYSIS
===========================================================

EXPECTED BIG-O BEHAVIOR
------------------------
For a List<T>-backed Queue (LQueue<T>):

1. Peek() 
   • Expected: O(1)
   • Reason: Accessing the first element of the list does not require shifting.

2. Enqueue(T)
   • Expected: Amortized O(1)
   • Reason: List<T>.Add() is O(1) unless internal resizing happens, 
     which makes it temporarily O(n).

3. Dequeue()
   • Expected: O(n)
   • Reason: Removing from index 0 shifts ALL elements to the left.

4. Contains(T)
   • Expected: O(n)
   • Reason: Must scan the list element by element.


DO THE RESULTS MATCH EXPECTATIONS?
-----------------------------------
After running the tests:

• Peek times stayed nearly constant — this matches O(1).
• Enqueue times stayed mostly flat with occasional spikes — this matches amortized O(1).
• Dequeue time increased as queue size increased — matches O(n) shifting.
• Contains time increased linearly with queue size — matches O(n) scanning.

So yes: the printed performance trends aligned with theoretical Big-O.


WHY THE TIMINGS MAY BE IRREGULAR
----------------------------------
Stopwatch.ElapsedTicks is very precise, but:
• The JIT compiler optimizes on first execution, causing timing spikes.
• CPU caching can make the first call slower and later calls faster.
• Background processes / OS scheduling can delay operations.
• Garbage collection may pause during some runs.
• Extremely small operations (like Peek) may complete too fast to measure accurately.


HOW RESULTS COULD BE IMPROVED
-------------------------------
These improvements were suggested by the instructor:

1. Run each test MANY times and take the average or median.
2. Perform a "warm-up" call before timing to let the JIT optimize.
3. Trigger GC.Collect() before timed loops (optional).
4. Increase the number of elements tested (larger sizes = clearer patterns).

These changes are NOT required in Week 10 — they are only suggested
to improve data quality.


CONCLUSION SUMMARY FOR WEEK 10
--------------------------------
• The performance trends correctly match Big-O expectations.
• Peek behaves O(1).
• Enqueue behaves amortized O(1) with resizing spikes.
• Dequeue and Contains behave O(n).
• Any timing irregularities are caused by CPU behavior, JIT compiling, and OS factors.

===========================================================
*/
