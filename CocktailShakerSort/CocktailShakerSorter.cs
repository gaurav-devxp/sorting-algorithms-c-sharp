namespace CocktailShakerSort;

/// <summary>
/// Implements the Cocktail Shaker Sort algorithm (also known as Bidirectional Bubble Sort).
/// A variant of Bubble Sort that traverses the array in both directions alternately —
/// left-to-right to move the largest element to the end, then right-to-left to move
/// the smallest element to the front. This eliminates the "turtle" problem in Bubble Sort
/// where small elements near the end of the array take many passes to reach the front.
/// </summary>
public static class CocktailShakerSorter
{
    /// <summary>
    /// Sorts an array in ascending order using Cocktail Shaker Sort.
    /// Includes an early-exit optimisation: stops as soon as a full bidirectional pass
    /// completes with no swaps.
    /// </summary>
    /// <typeparam name="T">Element type; must implement <see cref="IComparable{T}"/>.</typeparam>
    /// <param name="array">The array to sort in place.</param>
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        int left  = 0;
        int right = array.Length - 1;

        while (left < right)
        {
            bool swapped = false;

            // Forward pass: bubble the largest unsorted element to the right boundary.
            for (int i = left; i < right; i++)
            {
                if (array[i].CompareTo(array[i + 1]) > 0)
                {
                    (array[i], array[i + 1]) = (array[i + 1], array[i]);
                    swapped = true;
                }
            }
            right--;

            if (!swapped) break;
            swapped = false;

            // Backward pass: bubble the smallest unsorted element to the left boundary.
            for (int i = right; i > left; i--)
            {
                if (array[i].CompareTo(array[i - 1]) < 0)
                {
                    (array[i], array[i - 1]) = (array[i - 1], array[i]);
                    swapped = true;
                }
            }
            left++;

            if (!swapped) break;
        }
    }
}
