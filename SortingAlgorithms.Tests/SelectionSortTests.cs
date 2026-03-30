using SelectionSort;
using Xunit;

namespace SortingAlgorithms.Tests;

public class SelectionSortTests
{
    [Fact]
    public void Sort_EmptyArray_DoesNotThrow()
    {
        int[] input = [];
        SelectionSorter.Sort(input);
        Assert.Empty(input);
    }

    [Fact]
    public void Sort_SingleElement_Unchanged()
    {
        int[] input = [99];
        SelectionSorter.Sort(input);
        Assert.Equal([99], input);
    }

    [Fact]
    public void Sort_AlreadySorted_Unchanged()
    {
        int[] input = [1, 2, 3, 4, 5];
        SelectionSorter.Sort(input);
        Assert.Equal([1, 2, 3, 4, 5], input);
    }

    [Fact]
    public void Sort_ReverseSorted_ReturnsSorted()
    {
        int[] input = [5, 4, 3, 2, 1];
        SelectionSorter.Sort(input);
        Assert.Equal([1, 2, 3, 4, 5], input);
    }

    [Fact]
    public void Sort_UnsortedArray_ReturnsSorted()
    {
        int[] input = [64, 25, 12, 22, 11];
        SelectionSorter.Sort(input);
        Assert.Equal([11, 12, 22, 25, 64], input);
    }

    [Fact]
    public void Sort_DuplicateElements_ReturnsSorted()
    {
        int[] input = [4, 2, 4, 1, 2];
        SelectionSorter.Sort(input);
        Assert.Equal([1, 2, 2, 4, 4], input);
    }

    [Fact]
    public void Sort_NegativeNumbers_ReturnsSorted()
    {
        int[] input = [-7, -2, -9, -1];
        SelectionSorter.Sort(input);
        Assert.Equal([-9, -7, -2, -1], input);
    }

    [Fact]
    public void Sort_MixedNegativeAndPositive_ReturnsSorted()
    {
        int[] input = [4, -1, 0, -3, 2];
        SelectionSorter.Sort(input);
        Assert.Equal([-3, -1, 0, 2, 4], input);
    }

    [Fact]
    public void Sort_WorksWithStrings()
    {
        string[] input = ["zebra", "mango", "apple"];
        SelectionSorter.Sort(input);
        Assert.Equal(["apple", "mango", "zebra"], input);
    }
}
