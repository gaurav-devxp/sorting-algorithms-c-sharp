namespace CycleSort;

/// <summary>
/// Implements the Cycle Sort algorithm.
/// An in-place, non-stable sorting algorithm that is theoretically optimal with respect
/// to the number of array writes. It decomposes the permutation into cycles and rotates
/// each cycle, writing every element at most once. The total number of writes is at most
/// n − 1, making it ideal when write operations are extremely expensive (e.g., flash memory).
/// Time complexity is O(n²) regardless of input; its advantage is minimising writes, not speed.
/// </summary>
public static class CycleSorter
{
    /// <summary>
    /// Sorts an array in ascending order using Cycle Sort.
    /// </summary>
    /// <typeparam name="T">Element type; must implement <see cref="IComparable{T}"/>.</typeparam>
    /// <param name="array">The array to sort in place.</param>
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        int n = array.Length;

        for (int cycleStart = 0; cycleStart < n - 1; cycleStart++)
        {
            T item = array[cycleStart];

            // Count how many elements in the remaining unsorted region are less than item.
            // This tells us the correct sorted position of item.
            int pos = cycleStart;
            for (int i = cycleStart + 1; i < n; i++)
            {
                if (array[i].CompareTo(item) < 0)
                    pos++;
            }

            // Item is already in its correct position — nothing to do for this cycle.
            if (pos == cycleStart)
                continue;

            // Skip over duplicates to find the first available slot.
            while (pos < n && item.CompareTo(array[pos]) == 0)
                pos++;

            // Place item in its correct position and take the displaced value.
            (item, array[pos]) = (array[pos], item);

            // Rotate the rest of the cycle until it returns to cycleStart.
            while (pos != cycleStart)
            {
                pos = cycleStart;
                for (int i = cycleStart + 1; i < n; i++)
                {
                    if (array[i].CompareTo(item) < 0)
                        pos++;
                }

                while (pos < n && item.CompareTo(array[pos]) == 0)
                    pos++;

                (item, array[pos]) = (array[pos], item);
            }
        }
    }
}
