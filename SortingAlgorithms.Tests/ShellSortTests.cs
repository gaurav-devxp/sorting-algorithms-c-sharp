using ShellSort;
using Xunit;

namespace SortingAlgorithms.Tests;

public class ShellSortTests
{
    [Fact]
    public void Sort_EmptyArray_DoesNotThrow()
    {
        int[] input = [];
        ShellSorter.Sort(input);
        Assert.Empty(input);
    }

    [Fact]
    public void Sort_SingleElement_Unchanged()
    {
        int[] input = [42];
        ShellSorter.Sort(input);
        Assert.Equal([42], input);
    }

    [Fact]
    public void Sort_AlreadySorted_Unchanged()
    {
        int[] input = [1, 2, 3, 4, 5];
        ShellSorter.Sort(input);
        Assert.Equal([1, 2, 3, 4, 5], input);
    }

    [Fact]
    public void Sort_ReverseSorted_ReturnsSorted()
    {
        int[] input = [5, 4, 3, 2, 1];
        ShellSorter.Sort(input);
        Assert.Equal([1, 2, 3, 4, 5], input);
    }

    [Fact]
    public void Sort_UnsortedArray_ReturnsSorted()
    {
        int[] input = [5, 3, 1, 4, 2];
        ShellSorter.Sort(input);
        Assert.Equal([1, 2, 3, 4, 5], input);
    }

    [Fact]
    public void Sort_DuplicateElements_ReturnsSorted()
    {
        int[] input = [3, 1, 3, 2, 1];
        ShellSorter.Sort(input);
        Assert.Equal([1, 1, 2, 3, 3], input);
    }

    [Fact]
    public void Sort_NegativeNumbers_ReturnsSorted()
    {
        int[] input = [-3, -1, -4, -1, -5];
        ShellSorter.Sort(input);
        Assert.Equal([-5, -4, -3, -1, -1], input);
    }

    [Fact]
    public void Sort_MixedNegativeAndPositive_ReturnsSorted()
    {
        int[] input = [3, -2, 0, -5, 7];
        ShellSorter.Sort(input);
        Assert.Equal([-5, -2, 0, 3, 7], input);
    }

    [Fact]
    public void Sort_WorksWithStrings()
    {
        string[] input = ["banana", "apple", "cherry"];
        ShellSorter.Sort(input);
        Assert.Equal(["apple", "banana", "cherry"], input);
    }
}
