using CycleSort;
using Xunit;

namespace SortingAlgorithms.Tests;

public class CycleSortTests
{
    [Fact]
    public void Sort_EmptyArray_DoesNotThrow()
    {
        int[] input = [];
        CycleSorter.Sort(input);
        Assert.Empty(input);
    }

    [Fact]
    public void Sort_SingleElement_Unchanged()
    {
        int[] input = [42];
        CycleSorter.Sort(input);
        Assert.Equal([42], input);
    }

    [Fact]
    public void Sort_AlreadySorted_Unchanged()
    {
        int[] input = [1, 2, 3, 4, 5];
        CycleSorter.Sort(input);
        Assert.Equal([1, 2, 3, 4, 5], input);
    }

    [Fact]
    public void Sort_ReverseSorted_ReturnsSorted()
    {
        int[] input = [5, 4, 3, 2, 1];
        CycleSorter.Sort(input);
        Assert.Equal([1, 2, 3, 4, 5], input);
    }

    [Fact]
    public void Sort_UnsortedArray_ReturnsSorted()
    {
        int[] input = [5, 3, 1, 4, 2];
        CycleSorter.Sort(input);
        Assert.Equal([1, 2, 3, 4, 5], input);
    }

    [Fact]
    public void Sort_DuplicateElements_ReturnsSorted()
    {
        int[] input = [3, 1, 3, 2, 1];
        CycleSorter.Sort(input);
        Assert.Equal([1, 1, 2, 3, 3], input);
    }

    [Fact]
    public void Sort_NegativeNumbers_ReturnsSorted()
    {
        int[] input = [-3, -1, -4, -1, -5];
        CycleSorter.Sort(input);
        Assert.Equal([-5, -4, -3, -1, -1], input);
    }

    [Fact]
    public void Sort_MixedNegativeAndPositive_ReturnsSorted()
    {
        int[] input = [3, -2, 0, -5, 7];
        CycleSorter.Sort(input);
        Assert.Equal([-5, -2, 0, 3, 7], input);
    }

    [Fact]
    public void Sort_WorksWithStrings()
    {
        string[] input = ["banana", "apple", "cherry"];
        CycleSorter.Sort(input);
        Assert.Equal(["apple", "banana", "cherry"], input);
    }

    [Fact]
    public void Sort_AllSameElements_Unchanged()
    {
        int[] input = [7, 7, 7, 7];
        CycleSorter.Sort(input);
        Assert.Equal([7, 7, 7, 7], input);
    }
}
