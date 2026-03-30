namespace InsertionSort;

/// <summary>
/// Implements the Insertion Sort algorithm.
/// Builds a sorted sub-array one element at a time by taking each new element
/// and shifting it left into its correct position among already-sorted elements.
/// </summary>
public static class InsertionSorter
{
    /// <summary>
    /// Sorts an array in ascending order using Insertion Sort.
    /// </summary>
    /// <typeparam name="T">Element type; must implement <see cref="IComparable{T}"/>.</typeparam>
    /// <param name="array">The array to sort in place.</param>
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        int n = array.Length;

        for (int i = 1; i < n; i++)
        {
            T key = array[i];
            int j = i - 1;

            while (j >= 0 && array[j].CompareTo(key) > 0)
            {
                array[j + 1] = array[j];
                j--;
            }

            array[j + 1] = key;
        }
    }
}
