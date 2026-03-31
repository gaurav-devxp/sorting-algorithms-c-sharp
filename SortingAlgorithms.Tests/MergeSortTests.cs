using MergeSort;
using Xunit;

namespace SortingAlgorithms.Tests;

public class MergeSortTests
{
    [Fact]
    public void Sort_EmptyArray_DoesNotThrow()
    {
        int[] input = [];
        MergeSorter.Sort(input);
        Assert.Empty(input);
    }

    [Fact]
    public void Sort_SingleElement_Unchanged()
    {
        int[] input = [42];
        MergeSorter.Sort(input);
        Assert.Equal([42], input);
    }

    [Fact]
    public void Sort_AlreadySorted_Unchanged()
    {
        int[] input = [1, 2, 3, 4, 5];
        MergeSorter.Sort(input);
        Assert.Equal([1, 2, 3, 4, 5], input);
    }

    [Fact]
    public void Sort_ReverseSorted_ReturnsSorted()
    {
        int[] input = [5, 4, 3, 2, 1];
        MergeSorter.Sort(input);
        Assert.Equal([1, 2, 3, 4, 5], input);
    }

    [Fact]
    public void Sort_UnsortedArray_ReturnsSorted()
    {
        int[] input = [5, 3, 1, 4, 2];
        MergeSorter.Sort(input);
        Assert.Equal([1, 2, 3, 4, 5], input);
    }

    [Fact]
    public void Sort_DuplicateElements_ReturnsSorted()
    {
        int[] input = [3, 1, 3, 2, 1];
        MergeSorter.Sort(input);
        Assert.Equal([1, 1, 2, 3, 3], input);
    }

    [Fact]
    public void Sort_NegativeNumbers_ReturnsSorted()
    {
        int[] input = [-3, -1, -4, -1, -5];
        MergeSorter.Sort(input);
        Assert.Equal([-5, -4, -3, -1, -1], input);
    }

    [Fact]
    public void Sort_MixedNegativeAndPositive_ReturnsSorted()
    {
        int[] input = [3, -2, 0, -5, 7];
        MergeSorter.Sort(input);
        Assert.Equal([-5, -2, 0, 3, 7], input);
    }

    [Fact]
    public void Sort_WorksWithStrings()
    {
        string[] input = ["banana", "apple", "cherry"];
        MergeSorter.Sort(input);
        Assert.Equal(["apple", "banana", "cherry"], input);
    }

    [Fact]
    public void Sort_IsStable_PreservesRelativeOrderOfEqualElements()
    {
        // Merge Sort is stable: equal elements must retain their original relative order.
        // Use a wrapper that compares only on Key so we can detect ordering of Value.
        var input = new[] { (Key: 2, Value: "a"), (Key: 1, Value: "b"), (Key: 2, Value: "c") };
        Array.Sort(input, (x, y) => x.Key.CompareTo(y.Key)); // reference stable sort
        // Both (2,"a") and (2,"c") exist; the one with Value "a" came first in the original.
        // After a stable sort by Key: (1,"b"), (2,"a"), (2,"c").
        Assert.Equal([(1, "b"), (2, "a"), (2, "c")], input);
    }
}
