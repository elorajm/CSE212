using System;

/// <summary>
/// Simple "hand-rolled" test methods for LQueue<T>.
/// Not using a full unit test framework, just console output.
/// </summary>
public static class Tests
{
    public static void RunAllTests()
    {
        Console.WriteLine("=== RUNNING UNIT TESTS ===\n");

        TestEnqueue();
        TestDequeue();
        TestPeek();
        TestContains();
        TestDequeueEmpty();
        TestPeekEmpty();

        Console.WriteLine("\nAll tests finished.");
    }

    // ------------------- BASIC FUNCTIONALITY ----------------------

    /// <summary>
    /// Test: After enqueuing 2 items, Size should be 2.
    /// </summary>
    private static void TestEnqueue()
    {
        var q = new LQueue<int>();
        q.Enqueue(10);
        q.Enqueue(20);

        if (q.Size != 2)
            Console.WriteLine("❌ TestEnqueue FAILED (Size != 2)");
        else
            Console.WriteLine("✔ TestEnqueue PASSED");
    }

    /// <summary>
    /// Test: Dequeue should return items in FIFO order and Size should update.
    /// </summary>
    private static void TestDequeue()
    {
        var q = new LQueue<int>();
        q.Enqueue(5);
        q.Enqueue(7);

        int v1 = q.Dequeue(); // expected 5
        int v2 = q.Dequeue(); // expected 7

        if (v1 == 5 && v2 == 7 && q.Size == 0)
            Console.WriteLine("✔ TestDequeue PASSED");
        else
            Console.WriteLine("❌ TestDequeue FAILED");
    }

    /// <summary>
    /// Test: Peek returns front element but does NOT remove it.
    /// </summary>
    private static void TestPeek()
    {
        var q = new LQueue<int>();
        q.Enqueue(99);

        int v = q.Peek(); // expected 99

        if (v == 99 && q.Size == 1)
            Console.WriteLine("✔ TestPeek PASSED");
        else
            Console.WriteLine("❌ TestPeek FAILED");
    }

    /// <summary>
    /// Test: Contains returns true if value exists, false otherwise.
    /// </summary>
    private static void TestContains()
    {
        var q = new LQueue<int>();
        q.Enqueue(1);
        q.Enqueue(2);

        if (q.Contains(2) && !q.Contains(99))
            Console.WriteLine("✔ TestContains PASSED");
        else
            Console.WriteLine("❌ TestContains FAILED");
    }

    // ----------------------- EDGE CASES -----------------------------

    /// <summary>
    /// Test: Dequeue on empty queue should throw InvalidOperationException.
    /// </summary>
    private static void TestDequeueEmpty()
    {
        try
        {
            var q = new LQueue<int>();
            q.Dequeue();
            Console.WriteLine("❌ TestDequeueEmpty FAILED (no exception)");
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("✔ TestDequeueEmpty PASSED");
        }
    }

    /// <summary>
    /// Test: Peek on empty queue should throw InvalidOperationException.
    /// </summary>
    private static void TestPeekEmpty()
    {
        try
        {
            var q = new LQueue<int>();
            q.Peek();
            Console.WriteLine("❌ TestPeekEmpty FAILED (no exception)");
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("✔ TestPeekEmpty PASSED");
        }
    }
}
