namespace CountingSort;

/// <summary>
/// Implements the Counting Sort algorithm for integer arrays.
/// A non-comparison-based sort that counts the occurrences of each distinct value,
/// then reconstructs the sorted array from those counts. It runs in O(n + k) time
/// and O(k) space, where k is the range of values (max − min + 1).
/// Counting Sort is most efficient when k is small relative to n.
/// Negative integers are supported via value shifting.
/// </summary>
public static class CountingSorter
{
    /// <summary>
    /// Sorts an integer array in ascending order using Counting Sort.
    /// </summary>
    /// <param name="array">The array to sort in place.</param>
    public static void Sort(int[] array)
    {
        if (array.Length <= 1)
            return;

        // Determine the value range.
        int min = array[0], max = array[0];
        foreach (int val in array)
        {
            if (val < min) min = val;
            if (val > max) max = val;
        }

        // Build the count array, offset by min to handle negative values.
        int range = max - min + 1;
        int[] count = new int[range];
        foreach (int val in array)
            count[val - min]++;

        // Reconstruct the sorted array from the counts.
        int k = 0;
        for (int i = 0; i < range; i++)
        {
            while (count[i]-- > 0)
                array[k++] = i + min;
        }
    }
}
