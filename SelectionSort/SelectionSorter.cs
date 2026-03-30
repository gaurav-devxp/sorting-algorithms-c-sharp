namespace SelectionSort;

/// <summary>
/// Implements the Selection Sort algorithm.
/// Divides the array into a sorted and an unsorted region; on each pass
/// selects the minimum element from the unsorted region and moves it to the end
/// of the sorted region.
/// </summary>
public static class SelectionSorter
{
    /// <summary>
    /// Sorts an array in ascending order using Selection Sort.
    /// </summary>
    /// <typeparam name="T">Element type; must implement <see cref="IComparable{T}"/>.</typeparam>
    /// <param name="array">The array to sort in place.</param>
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        int n = array.Length;

        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i;

            for (int j = i + 1; j < n; j++)
            {
                if (array[j].CompareTo(array[minIndex]) < 0)
                    minIndex = j;
            }

            if (minIndex != i)
                (array[i], array[minIndex]) = (array[minIndex], array[i]);
        }
    }
}
