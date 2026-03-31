namespace RadixSort;

/// <summary>
/// Implements the LSD (Least Significant Digit) Radix Sort algorithm for integer arrays.
/// A non-comparison-based sort that processes digits from the least to the most significant,
/// using a stable Counting Sort on each digit position. Runs in O(n · d) time and O(n + 10)
/// space, where d is the number of decimal digits in the maximum value.
/// Negative integers are handled by sorting absolute values separately, reversing the
/// negatives, and concatenating them before the positives.
/// </summary>
public static class RadixSorter
{
    /// <summary>
    /// Sorts an integer array in ascending order using LSD Radix Sort.
    /// </summary>
    /// <param name="array">The array to sort in place.</param>
    public static void Sort(int[] array)
    {
        if (array.Length <= 1)
            return;

        // Partition into non-negatives and negatives (stored as their absolute values).
        int negCount = 0;
        for (int i = 0; i < array.Length; i++)
            if (array[i] < 0) negCount++;

        int[] positives = new int[array.Length - negCount];
        int[] negatives = new int[negCount];
        int pi = 0, ni = 0;
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] < 0) negatives[ni++] = -array[i];
            else               positives[pi++] =  array[i];
        }

        if (positives.Length > 0) RadixSortPositive(positives);
        if (negatives.Length > 0) RadixSortPositive(negatives);

        // Combine: negatives descend when negated (reverse them), then positives.
        int k = 0;
        for (int i = negatives.Length - 1; i >= 0; i--) array[k++] = -negatives[i];
        for (int i = 0; i < positives.Length; i++)       array[k++] =  positives[i];
    }

    /// <summary>
    /// LSD Radix Sort for an array of non-negative integers.
    /// Iterates through each decimal digit position from least to most significant.
    /// </summary>
    private static void RadixSortPositive(int[] array)
    {
        int max = array[0];
        for (int i = 1; i < array.Length; i++)
            if (array[i] > max) max = array[i];

        // Process each digit position (1, 10, 100, …) while significant digits remain.
        for (int exp = 1; max / exp > 0; exp *= 10)
            CountSortByDigit(array, exp);
    }

    /// <summary>
    /// Stable Counting Sort on the digit at position <paramref name="exp"/> (1 = units, 10 = tens, …).
    /// </summary>
    private static void CountSortByDigit(int[] array, int exp)
    {
        int n = array.Length;
        int[] output = new int[n];
        int[] count  = new int[10]; // Digits 0–9.

        for (int i = 0; i < n; i++)
            count[(array[i] / exp) % 10]++;

        // Transform counts into cumulative positions.
        for (int i = 1; i < 10; i++)
            count[i] += count[i - 1];

        // Build the output array right-to-left to preserve stability.
        for (int i = n - 1; i >= 0; i--)
        {
            int digit = (array[i] / exp) % 10;
            output[--count[digit]] = array[i];
        }

        Array.Copy(output, array, n);
    }
}
