using BucketSort;
using Xunit;

namespace SortingAlgorithms.Tests;

public class BucketSortTests
{
    [Fact]
    public void Sort_EmptyArray_DoesNotThrow()
    {
        double[] input = [];
        BucketSorter.Sort(input);
        Assert.Empty(input);
    }

    [Fact]
    public void Sort_SingleElement_Unchanged()
    {
        double[] input = [42.0];
        BucketSorter.Sort(input);
        Assert.Equal([42.0], input);
    }

    [Fact]
    public void Sort_AlreadySorted_Unchanged()
    {
        double[] input = [1.0, 2.0, 3.0, 4.0, 5.0];
        BucketSorter.Sort(input);
        Assert.Equal([1.0, 2.0, 3.0, 4.0, 5.0], input);
    }

    [Fact]
    public void Sort_ReverseSorted_ReturnsSorted()
    {
        double[] input = [5.0, 4.0, 3.0, 2.0, 1.0];
        BucketSorter.Sort(input);
        Assert.Equal([1.0, 2.0, 3.0, 4.0, 5.0], input);
    }

    [Fact]
    public void Sort_UnsortedArray_ReturnsSorted()
    {
        double[] input = [3.5, 1.5, 4.5, 2.5, 0.5];
        BucketSorter.Sort(input);
        Assert.Equal([0.5, 1.5, 2.5, 3.5, 4.5], input);
    }

    [Fact]
    public void Sort_DuplicateElements_ReturnsSorted()
    {
        double[] input = [3.0, 1.0, 3.0, 2.0, 1.0];
        BucketSorter.Sort(input);
        Assert.Equal([1.0, 1.0, 2.0, 3.0, 3.0], input);
    }

    [Fact]
    public void Sort_NegativeNumbers_ReturnsSorted()
    {
        double[] input = [-3.0, -1.0, -4.0, -1.0, -5.0];
        BucketSorter.Sort(input);
        Assert.Equal([-5.0, -4.0, -3.0, -1.0, -1.0], input);
    }

    [Fact]
    public void Sort_MixedNegativeAndPositive_ReturnsSorted()
    {
        double[] input = [3.5, -2.5, 0.0, -5.5, 7.5];
        BucketSorter.Sort(input);
        Assert.Equal([-5.5, -2.5, 0.0, 3.5, 7.5], input);
    }

    [Fact]
    public void Sort_AllSameElements_Unchanged()
    {
        double[] input = [4.0, 4.0, 4.0, 4.0];
        BucketSorter.Sort(input);
        Assert.Equal([4.0, 4.0, 4.0, 4.0], input);
    }
}
