using System;
using System.Collections.Generic;

/// <summary>
/// A generic queue implemented with List<T> as the backing store.
/// Supports Enqueue, Dequeue, Peek, Contains, Size, and Capacity.
/// </summary>
public class LQueue<T>
{
    // This is the internal list that holds all queue items.
    private List<T> _list = new List<T>();

    /// <summary>
    /// Current number of items in the queue.
    /// O(1) because List<T>.Count is stored, not recomputed.
    /// </summary>
    public int Size => _list.Count;

    /// <summary>
    /// Current List<T> capacity before resize occurs.
    /// Useful for memory / growth experiments.
    /// </summary>
    public int Capacity => _list.Capacity;

    /// <summary>
    /// Adds a new item to the back of the queue.
    /// Expected O(1), but occasionally O(n) when List<T> has to resize.
    /// </summary>
    public void Enqueue(T item)
    {
        _list.Add(item); // Add at end → typical queue "back"
    }

    /// <summary>
    /// Removes and returns the item at the front of the queue.
    /// Because we remove from index 0, List<T> must shift all items left → O(n).
    /// Throws InvalidOperationException if the queue is empty.
    /// </summary>
    public T Dequeue()
    {
        if (Size == 0)
            throw new InvalidOperationException("Queue is empty");

        T value = _list[0];
        _list.RemoveAt(0); // This shift is what makes it O(n)
        return value;
    }

    /// <summary>
    /// Returns the front item without removing it.
    /// O(1) because it just reads index 0.
    /// Throws InvalidOperationException if the queue is empty.
    /// </summary>
    public T Peek()
    {
        if (Size == 0)
            throw new InvalidOperationException("Queue is empty");

        return _list[0];
    }

    /// <summary>
    /// Returns true if the queue contains the given value.
    /// This scans through the List<T> → O(n).
    /// </summary>
    public bool Contains(T item)
    {
        return _list.Contains(item);
    }
}
