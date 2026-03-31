namespace Introsort;

/// <summary>
/// Implements the Introsort algorithm.
/// A hybrid sort that begins with Quick Sort and switches to Heap Sort when
/// recursion depth exceeds 2·⌊log₂(n)⌋ — guaranteeing O(n log n) worst-case
/// behaviour while retaining Quick Sort's excellent average-case performance.
/// Sub-arrays of 16 or fewer elements are finished with Insertion Sort for
/// cache-friendly performance on small ranges (the same technique used by
/// the C++ Standard Library's std::sort).
/// </summary>
public static class IntroSorter
{
    private const int InsertionSortThreshold = 16;

    /// <summary>
    /// Sorts an array in ascending order using Introsort.
    /// </summary>
    /// <typeparam name="T">Element type; must implement <see cref="IComparable{T}"/>.</typeparam>
    /// <param name="array">The array to sort in place.</param>
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        if (array.Length <= 1)
            return;

        int depthLimit = 2 * (int)Math.Log2(array.Length);
        IntroSortRecursive(array, 0, array.Length - 1, depthLimit);
    }

    private static void IntroSortRecursive<T>(T[] array, int low, int high, int depthLimit)
        where T : IComparable<T>
    {
        int size = high - low + 1;

        if (size <= InsertionSortThreshold)
        {
            InsertionSort(array, low, high);
            return;
        }

        if (depthLimit == 0)
        {
            HeapSort(array, low, high);
            return;
        }

        int pivotIndex = Partition(array, low, high);
        IntroSortRecursive(array, low,           pivotIndex - 1, depthLimit - 1);
        IntroSortRecursive(array, pivotIndex + 1, high,          depthLimit - 1);
    }

    /// <summary>
    /// Lomuto partition with median-of-three pivot selection.
    /// </summary>
    private static int Partition<T>(T[] array, int low, int high) where T : IComparable<T>
    {
        if (high - low >= 2)
        {
            int mid = low + (high - low) / 2;
            if (array[low].CompareTo(array[mid])  > 0) (array[low],  array[mid])  = (array[mid],  array[low]);
            if (array[low].CompareTo(array[high]) > 0) (array[low],  array[high]) = (array[high], array[low]);
            if (array[mid].CompareTo(array[high]) > 0) (array[mid],  array[high]) = (array[high], array[mid]);
            (array[mid], array[high]) = (array[high], array[mid]);
        }

        T pivot = array[high];
        int i = low - 1;

        for (int j = low; j < high; j++)
        {
            if (array[j].CompareTo(pivot) <= 0)
            {
                i++;
                (array[i], array[j]) = (array[j], array[i]);
            }
        }

        (array[i + 1], array[high]) = (array[high], array[i + 1]);
        return i + 1;
    }

    private static void InsertionSort<T>(T[] array, int left, int right) where T : IComparable<T>
    {
        for (int i = left + 1; i <= right; i++)
        {
            T key = array[i];
            int j = i - 1;

            while (j >= left && array[j].CompareTo(key) > 0)
            {
                array[j + 1] = array[j];
                j--;
            }

            array[j + 1] = key;
        }
    }

    /// <summary>
    /// Heap Sort scoped to the sub-array [low..high], used as the depth-limit fallback.
    /// </summary>
    private static void HeapSort<T>(T[] array, int low, int high) where T : IComparable<T>
    {
        int n = high - low + 1;

        for (int i = n / 2 - 1; i >= 0; i--)
            Heapify(array, n, i, low);

        for (int i = n - 1; i > 0; i--)
        {
            (array[low], array[low + i]) = (array[low + i], array[low]);
            Heapify(array, i, 0, low);
        }
    }

    private static void Heapify<T>(T[] array, int heapSize, int root, int offset)
        where T : IComparable<T>
    {
        int largest = root;
        int left    = 2 * root + 1;
        int right   = 2 * root + 2;

        if (left  < heapSize && array[offset + left].CompareTo(array[offset + largest])  > 0) largest = left;
        if (right < heapSize && array[offset + right].CompareTo(array[offset + largest]) > 0) largest = right;

        if (largest != root)
        {
            (array[offset + root], array[offset + largest]) = (array[offset + largest], array[offset + root]);
            Heapify(array, heapSize, largest, offset);
        }
    }
}
