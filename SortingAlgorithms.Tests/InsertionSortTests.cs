using InsertionSort;
using Xunit;

namespace SortingAlgorithms.Tests;

public class InsertionSortTests
{
    [Fact]
    public void Sort_EmptyArray_DoesNotThrow()
    {
        int[] input = [];
        InsertionSorter.Sort(input);
        Assert.Empty(input);
    }

    [Fact]
    public void Sort_SingleElement_Unchanged()
    {
        int[] input = [7];
        InsertionSorter.Sort(input);
        Assert.Equal([7], input);
    }

    [Fact]
    public void Sort_AlreadySorted_Unchanged()
    {
        int[] input = [1, 2, 3, 4, 5];
        InsertionSorter.Sort(input);
        Assert.Equal([1, 2, 3, 4, 5], input);
    }

    [Fact]
    public void Sort_ReverseSorted_ReturnsSorted()
    {
        int[] input = [5, 4, 3, 2, 1];
        InsertionSorter.Sort(input);
        Assert.Equal([1, 2, 3, 4, 5], input);
    }

    [Fact]
    public void Sort_UnsortedArray_ReturnsSorted()
    {
        int[] input = [12, 11, 13, 5, 6];
        InsertionSorter.Sort(input);
        Assert.Equal([5, 6, 11, 12, 13], input);
    }

    [Fact]
    public void Sort_DuplicateElements_ReturnsSorted()
    {
        int[] input = [5, 1, 5, 2, 1];
        InsertionSorter.Sort(input);
        Assert.Equal([1, 1, 2, 5, 5], input);
    }

    [Fact]
    public void Sort_NegativeNumbers_ReturnsSorted()
    {
        int[] input = [-6, -3, -8, -2];
        InsertionSorter.Sort(input);
        Assert.Equal([-8, -6, -3, -2], input);
    }

    [Fact]
    public void Sort_MixedNegativeAndPositive_ReturnsSorted()
    {
        int[] input = [1, -3, 0, 4, -1];
        InsertionSorter.Sort(input);
        Assert.Equal([-3, -1, 0, 1, 4], input);
    }

    [Fact]
    public void Sort_WorksWithStrings()
    {
        string[] input = ["peach", "fig", "date"];
        InsertionSorter.Sort(input);
        Assert.Equal(["date", "fig", "peach"], input);
    }
}
