namespace TreeSort;

/// <summary>
/// Implements the Tree Sort algorithm using an unbalanced binary search tree (BST).
/// Each element is inserted into the BST in O(log n) average time, then an in-order
/// traversal reads elements back in sorted order in O(n) time.
/// Average complexity is O(n log n); worst case is O(n²) when the input is already
/// sorted (degenerate linear BST). A self-balancing BST (AVL, Red-Black) would
/// guarantee O(n log n) in all cases.
/// </summary>
public static class TreeSorter
{
    private sealed class Node<T>
    {
        public T      Value;
        public Node<T>? Left;
        public Node<T>? Right;

        public Node(T value) => Value = value;
    }

    /// <summary>
    /// Sorts an array in ascending order using Tree Sort.
    /// </summary>
    /// <typeparam name="T">Element type; must implement <see cref="IComparable{T}"/>.</typeparam>
    /// <param name="array">The array to sort in place.</param>
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        if (array.Length <= 1)
            return;

        Node<T>? root = null;
        foreach (T item in array)
            root = Insert(root, item);

        int index = 0;
        InOrder(root, array, ref index);
    }

    private static Node<T> Insert<T>(Node<T>? node, T value) where T : IComparable<T>
    {
        if (node is null)
            return new Node<T>(value);

        if (value.CompareTo(node.Value) <= 0)
            node.Left  = Insert(node.Left,  value);
        else
            node.Right = Insert(node.Right, value);

        return node;
    }

    private static void InOrder<T>(Node<T>? node, T[] array, ref int index)
    {
        if (node is null)
            return;

        InOrder(node.Left,  array, ref index);
        array[index++] = node.Value;
        InOrder(node.Right, array, ref index);
    }
}
