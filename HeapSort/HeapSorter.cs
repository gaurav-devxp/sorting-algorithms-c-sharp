namespace HeapSort;

/// <summary>
/// Implements the Heap Sort algorithm.
/// Builds a max-heap from the array, then repeatedly extracts the maximum element
/// and places it at the end, shrinking the heap by one each time.
/// </summary>
public static class HeapSorter
{
    /// <summary>
    /// Sorts an array in ascending order using Heap Sort.
    /// </summary>
    /// <typeparam name="T">Element type; must implement <see cref="IComparable{T}"/>.</typeparam>
    /// <param name="array">The array to sort in place.</param>
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        int n = array.Length;

        // Phase 1: build a max-heap (heapify every non-leaf node from bottom up).
        for (int i = n / 2 - 1; i >= 0; i--)
            Heapify(array, n, i);

        // Phase 2: extract the root (maximum) one by one and restore the heap property.
        for (int i = n - 1; i > 0; i--)
        {
            (array[0], array[i]) = (array[i], array[0]);
            Heapify(array, i, 0);
        }
    }

    /// <summary>
    /// Restores the max-heap property for the sub-tree rooted at <paramref name="root"/>
    /// within a heap of size <paramref name="heapSize"/>.
    /// </summary>
    private static void Heapify<T>(T[] array, int heapSize, int root) where T : IComparable<T>
    {
        int largest = root;
        int left    = 2 * root + 1;
        int right   = 2 * root + 2;

        if (left  < heapSize && array[left].CompareTo(array[largest])  > 0) largest = left;
        if (right < heapSize && array[right].CompareTo(array[largest]) > 0) largest = right;

        if (largest != root)
        {
            (array[root], array[largest]) = (array[largest], array[root]);
            Heapify(array, heapSize, largest);
        }
    }
}
