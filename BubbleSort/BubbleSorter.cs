namespace BubbleSort;

/// <summary>
/// Implements the Bubble Sort algorithm.
/// Repeatedly compares adjacent elements and swaps them if out of order,
/// bubbling the largest unsorted element to its correct position each pass.
/// </summary>
public static class BubbleSorter
{
    /// <summary>
    /// Sorts an array in ascending order using Bubble Sort.
    /// Includes an early-exit optimisation: stops if no swaps occurred in a pass.
    /// </summary>
    /// <typeparam name="T">Element type; must implement <see cref="IComparable{T}"/>.</typeparam>
    /// <param name="array">The array to sort in place.</param>
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        int n = array.Length;

        for (int i = 0; i < n - 1; i++)
        {
            bool swapped = false;

            for (int j = 0; j < n - i - 1; j++)
            {
                if (array[j].CompareTo(array[j + 1]) > 0)
                {
                    (array[j], array[j + 1]) = (array[j + 1], array[j]);
                    swapped = true;
                }
            }

            // Array is already sorted — no further passes needed.
            if (!swapped)
                break;
        }
    }
}
