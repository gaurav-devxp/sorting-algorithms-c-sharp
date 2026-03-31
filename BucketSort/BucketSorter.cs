namespace BucketSort;

/// <summary>
/// Implements the Bucket Sort algorithm for double-precision floating-point arrays.
/// Distributes elements into n equally-sized buckets based on their position within
/// the value range [min, max], sorts each bucket individually using the built-in sort,
/// then concatenates the buckets. Average time complexity is O(n + k) when elements
/// are uniformly distributed; worst case is O(n²) when all elements fall into one bucket.
/// </summary>
public static class BucketSorter
{
    /// <summary>
    /// Sorts a double array in ascending order using Bucket Sort.
    /// </summary>
    /// <param name="array">The array to sort in place.</param>
    public static void Sort(double[] array)
    {
        int n = array.Length;
        if (n <= 1)
            return;

        double min = array[0], max = array[0];
        for (int i = 1; i < n; i++)
        {
            if (array[i] < min) min = array[i];
            if (array[i] > max) max = array[i];
        }

        // All elements are equal — already sorted.
        if (min == max)
            return;

        // Create n buckets and distribute elements.
        double range = max - min;
        var buckets = new List<double>[n];
        for (int i = 0; i < n; i++)
            buckets[i] = [];

        for (int i = 0; i < n; i++)
        {
            // Map value to bucket index in [0, n-1].
            int bucketIndex = (int)((array[i] - min) / range * (n - 1));
            buckets[bucketIndex].Add(array[i]);
        }

        // Sort each bucket and write back to the array.
        int k = 0;
        foreach (List<double> bucket in buckets)
        {
            bucket.Sort();
            foreach (double val in bucket)
                array[k++] = val;
        }
    }
}
