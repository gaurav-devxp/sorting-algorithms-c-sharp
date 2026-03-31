namespace TimSort;

/// <summary>
/// Implements the Tim Sort algorithm.
/// A hybrid stable sort used in Python's built-in sort and Java's Arrays.sort for objects.
/// Splits the array into small runs sorted by Insertion Sort, then merges them with
/// the stable merge step from Merge Sort. Naturally occurring sorted runs in the input
/// are exploited for better real-world performance.
/// </summary>
public static class TimSorter
{
    /// <summary>Minimum size of a run sorted by Insertion Sort before merging begins.</summary>
    private const int MinRun = 32;

    /// <summary>
    /// Sorts an array in ascending order using Tim Sort.
    /// </summary>
    /// <typeparam name="T">Element type; must implement <see cref="IComparable{T}"/>.</typeparam>
    /// <param name="array">The array to sort in place.</param>
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        int n = array.Length;

        // Phase 1: sort each run of MinRun elements with Insertion Sort.
        for (int i = 0; i < n; i += MinRun)
            InsertionSort(array, i, Math.Min(i + MinRun - 1, n - 1));

        // Phase 2: repeatedly merge adjacent runs, doubling the run size each pass.
        for (int size = MinRun; size < n; size *= 2)
        {
            for (int left = 0; left < n; left += 2 * size)
            {
                int mid   = Math.Min(left + size - 1,     n - 1);
                int right = Math.Min(left + 2 * size - 1, n - 1);

                if (mid < right)
                    Merge(array, left, mid, right);
            }
        }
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

    private static void Merge<T>(T[] array, int left, int mid, int right) where T : IComparable<T>
    {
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
