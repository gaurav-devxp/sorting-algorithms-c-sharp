namespace CombSort;

/// <summary>
/// Implements the Comb Sort algorithm.
/// An improvement over Bubble Sort that eliminates "turtles" (small values near the end)
/// by comparing and swapping elements separated by a shrinking gap rather than always
/// comparing adjacent elements. The gap starts at the array length and shrinks by a
/// factor of 1.3 each pass until it reaches 1, at which point the algorithm behaves
/// like Bubble Sort. A gap ratio of 1.3 is empirically optimal.
/// </summary>
public static class CombSorter
{
    private const double ShrinkFactor = 1.3;

    /// <summary>
    /// Sorts an array in ascending order using Comb Sort.
    /// </summary>
    /// <typeparam name="T">Element type; must implement <see cref="IComparable{T}"/>.</typeparam>
    /// <param name="array">The array to sort in place.</param>
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        int n    = array.Length;
        int gap  = n;
        bool sorted = false;

        while (!sorted)
        {
            gap = (int)(gap / ShrinkFactor);

            if (gap <= 1)
            {
                gap    = 1;
                sorted = true; // Assume sorted; will be set false if any swap occurs.
            }

            for (int i = 0; i + gap < n; i++)
            {
                if (array[i].CompareTo(array[i + gap]) > 0)
                {
                    (array[i], array[i + gap]) = (array[i + gap], array[i]);
                    sorted = false;
                }
            }
        }
    }
}
