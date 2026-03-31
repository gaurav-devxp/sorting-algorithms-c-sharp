namespace ShellSort;

/// <summary>
/// Implements the Shell Sort algorithm.
/// A generalisation of Insertion Sort that allows the exchange of elements far apart.
/// Uses Knuth's gap sequence (1, 4, 13, 40, 121, …) for practical performance.
/// </summary>
public static class ShellSorter
{
    /// <summary>
    /// Sorts an array in ascending order using Shell Sort with Knuth's gap sequence.
    /// </summary>
    /// <typeparam name="T">Element type; must implement <see cref="IComparable{T}"/>.</typeparam>
    /// <param name="array">The array to sort in place.</param>
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        int n = array.Length;

        // Compute the largest gap in Knuth's sequence (h = 3h + 1) that fits the array.
        int gap = 1;
        while (gap < n / 3)
            gap = 3 * gap + 1;

        // Reduce the gap and perform a gapped insertion sort for each value.
        while (gap >= 1)
        {
            for (int i = gap; i < n; i++)
            {
                T key = array[i];
                int j = i - gap;

                while (j >= 0 && array[j].CompareTo(key) > 0)
                {
                    array[j + gap] = array[j];
                    j -= gap;
                }

                array[j + gap] = key;
            }

            gap /= 3;
        }
    }
}
