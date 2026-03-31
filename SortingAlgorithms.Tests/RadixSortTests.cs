using RadixSort;
using Xunit;

namespace SortingAlgorithms.Tests;

public class RadixSortTests
{
    [Fact]
    public void Sort_EmptyArray_DoesNotThrow()
    {
        int[] input = [];
        RadixSorter.Sort(input);
        Assert.Empty(input);
    }

    [Fact]
    public void Sort_SingleElement_Unchanged()
    {
        int[] input = [42];
        RadixSorter.Sort(input);
        Assert.Equal([42], input);
    }

    [Fact]
    public void Sort_AlreadySorted_Unchanged()
    {
        int[] input = [1, 2, 3, 4, 5];
        RadixSorter.Sort(input);
        Assert.Equal([1, 2, 3, 4, 5], input);
    }

    [Fact]
    public void Sort_ReverseSorted_ReturnsSorted()
    {
        int[] input = [5, 4, 3, 2, 1];
        RadixSorter.Sort(input);
        Assert.Equal([1, 2, 3, 4, 5], input);
    }

    [Fact]
    public void Sort_UnsortedArray_ReturnsSorted()
    {
        int[] input = [5, 3, 1, 4, 2];
        RadixSorter.Sort(input);
        Assert.Equal([1, 2, 3, 4, 5], input);
    }

    [Fact]
    public void Sort_DuplicateElements_ReturnsSorted()
    {
        int[] input = [3, 1, 3, 2, 1];
        RadixSorter.Sort(input);
        Assert.Equal([1, 1, 2, 3, 3], input);
    }

    [Fact]
    public void Sort_NegativeNumbers_ReturnsSorted()
    {
        int[] input = [-3, -1, -4, -1, -5];
        RadixSorter.Sort(input);
        Assert.Equal([-5, -4, -3, -1, -1], input);
    }

    [Fact]
    public void Sort_MixedNegativeAndPositive_ReturnsSorted()
    {
        int[] input = [3, -2, 0, -5, 7];
        RadixSorter.Sort(input);
        Assert.Equal([-5, -2, 0, 3, 7], input);
    }

    [Fact]
    public void Sort_MultiDigitNumbers_ReturnsSorted()
    {
        int[] input = [170, 45, 75, 90, 802, 24, 2, 66];
        RadixSorter.Sort(input);
        Assert.Equal([2, 24, 45, 66, 75, 90, 170, 802], input);
    }
}
