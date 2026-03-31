namespace QuickSort;

/// <summary>
/// Implements the Quick Sort algorithm.
/// Selects a pivot using median-of-three, partitions the array around it,
/// then recursively sorts each partition.
/// </summary>
public static class QuickSorter
{
    /// <summary>
    /// Sorts an array in ascending order using Quick Sort.
    /// Uses median-of-three pivot selection to reduce the likelihood of worst-case O(n²) behaviour.
    /// </summary>
    /// <typeparam name="T">Element type; must implement <see cref="IComparable{T}"/>.</typeparam>
    /// <param name="array">The array to sort in place.</param>
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        if (array.Length <= 1)
            return;

        QuickSortRecursive(array, 0, array.Length - 1);
    }

    private static void QuickSortRecursive<T>(T[] array, int low, int high) where T : IComparable<T>
    {
        if (low >= high)
            return;

        int pivotIndex = Partition(array, low, high);
        QuickSortRecursive(array, low, pivotIndex - 1);
        QuickSortRecursive(array, pivotIndex + 1, high);
    }

    /// <summary>
    /// Partitions the sub-array using Lomuto's scheme with median-of-three pivot selection.
    /// Returns the final sorted position of the pivot.
    /// </summary>
    private static int Partition<T>(T[] array, int low, int high) where T : IComparable<T>
    {
        // Median-of-three: sort low, mid, high indices so the median lands at high.
        if (high - low >= 2)
        {
            int mid = low + (high - low) / 2;
            if (array[low].CompareTo(array[mid])  > 0) (array[low],  array[mid])  = (array[mid],  array[low]);
            if (array[low].CompareTo(array[high]) > 0) (array[low],  array[high]) = (array[high], array[low]);
            if (array[mid].CompareTo(array[high]) > 0) (array[mid],  array[high]) = (array[high], array[mid]);
            // array[mid] is now the median — move it to high to serve as the Lomuto pivot.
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
}
