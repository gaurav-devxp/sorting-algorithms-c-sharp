namespace MergeSort;

/// <summary>
/// Implements the Merge Sort algorithm.
/// Recursively divides the array into halves, sorts each half, then merges
/// the sorted halves back together in order.
/// </summary>
public static class MergeSorter
{
    /// <summary>
    /// Sorts an array in ascending order using Merge Sort.
    /// </summary>
    /// <typeparam name="T">Element type; must implement <see cref="IComparable{T}"/>.</typeparam>
    /// <param name="array">The array to sort in place.</param>
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        if (array.Length <= 1)
            return;

        MergeSortRecursive(array, 0, array.Length - 1);
    }

    private static void MergeSortRecursive<T>(T[] array, int left, int right) where T : IComparable<T>
    {
        if (left >= right)
            return;

        int mid = left + (right - left) / 2;
        MergeSortRecursive(array, left, mid);
        MergeSortRecursive(array, mid + 1, right);
        Merge(array, left, mid, right);
    }

    private static void Merge<T>(T[] array, int left, int mid, int right) where T : IComparable<T>
    {
        // Copy both halves into temporary arrays.
        T[] leftHalf  = array[left..(mid + 1)];
        T[] rightHalf = array[(mid + 1)..(right + 1)];

        int i = 0, j = 0, k = left;

        while (i < leftHalf.Length && j < rightHalf.Length)
        {
            if (leftHalf[i].CompareTo(rightHalf[j]) <= 0)
                array[k++] = leftHalf[i++];
            else
                array[k++] = rightHalf[j++];
        }

        while (i < leftHalf.Length)  array[k++] = leftHalf[i++];
        while (j < rightHalf.Length) array[k++] = rightHalf[j++];
    }
}
