using System;

/// <summary>
/// Experiments with how List<T> (and therefore LQueue<T>) increases Capacity
/// as we Enqueue more elements.
/// </summary>
public static class CapacityTest
{
    public static void Run()
    {
        Console.WriteLine("\n=== CAPACITY GROWTH TEST ===");

        var q = new LQueue<int>();

        int previousCapacity = q.Capacity;

        // Enqueue a bunch of items and watch when capacity changes.
        for (int i = 0; i < 10_000; i++)
        {
            q.Enqueue(i);

            if (q.Capacity != previousCapacity)
            {
                Console.WriteLine($"Capacity grew from {previousCapacity} → {q.Capacity} at Size={q.Size}");
                previousCapacity = q.Capacity;
            }
        }

        // Comments for Week 14:
        // Note that List<T> usually doubles its capacity
        // (or uses a similar growth strategy) when it runs out of space.
    }
}
