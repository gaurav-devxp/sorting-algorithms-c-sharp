# Sorting Algorithms

A .NET 10 command-line demo of sixteen sorting algorithms — comparison-based, hybrid, and non-comparison — each implemented as a separate class library with generic support (where applicable) and full unit test coverage.

## Solution Structure

```
SortingAlgorithms/
├── BubbleSort/               # Class library — BubbleSorter<T>
├── SelectionSort/            # Class library — SelectionSorter<T>
├── InsertionSort/            # Class library — InsertionSorter<T>
├── MergeSort/                # Class library — MergeSorter<T>
├── QuickSort/                # Class library — QuickSorter<T>
├── TimSort/                  # Class library — TimSorter<T>
├── Introsort/                # Class library — IntroSorter<T>
├── HeapSort/                 # Class library — HeapSorter<T>
├── ShellSort/                # Class library — ShellSorter<T>
├── CocktailShakerSort/       # Class library — CocktailShakerSorter<T>
├── CombSort/                 # Class library — CombSorter<T>
├── CycleSort/                # Class library — CycleSorter<T>
├── TreeSort/                 # Class library — TreeSorter<T>
├── CountingSort/             # Class library — CountingSorter  (int[] only)
├── RadixSort/                # Class library — RadixSorter      (int[] only)
├── BucketSort/               # Class library — BucketSorter     (double[] only)
├── SortingAlgorithms/        # Console host (references all sixteen libraries)
└── SortingAlgorithms.Tests/  # xUnit test project
```

## Running the CLI

```bash
cd SortingAlgorithms
dotnet run
```

Follow the interactive prompts to choose an algorithm and supply a list of numbers.

## Running the Tests

```bash
dotnet test
```

---

## Algorithms

### — Comparison-based O(n²) —

---

### 1. Bubble Sort

**How it works**
Repeatedly steps through the array comparing each pair of adjacent elements, swapping them if they are in the wrong order. After each full pass the largest unsorted element has "bubbled" to its correct position at the end. An early-exit flag stops the algorithm as soon as a pass completes with no swaps.

**Implementation** — `BubbleSort/BubbleSorter.cs`

| Case    | Time       | Notes                                     |
|---------|------------|-------------------------------------------|
| Best    | O(n)       | Array already sorted; early-exit triggers |
| Average | O(n²)      | Random order                              |
| Worst   | O(n²)      | Reverse order                             |

**Space:** O(1) — in-place. **Stable:** Yes. **Adaptive:** Yes.

---

### 2. Selection Sort

**How it works**
Divides the array into a growing sorted region and a shrinking unsorted region. On each pass it finds the minimum in the unsorted region and swaps it into the next sorted position. No early-exit; all n−1 passes always run.

**Implementation** — `SelectionSort/SelectionSorter.cs`

| Case    | Time  | Notes                                   |
|---------|-------|-----------------------------------------|
| Best    | O(n²) | No early exit                           |
| Average | O(n²) | Random order                            |
| Worst   | O(n²) | Reverse order                           |

**Space:** O(1) — in-place. **Stable:** No\*. **Adaptive:** No.

> Makes at most **n−1 swaps** — useful when write operations are expensive.

\* Not stable in this swap-based implementation.

---

### 3. Insertion Sort

**How it works**
Builds the sorted array one element at a time by taking each new element and shifting all larger sorted elements one position right, then inserting the element into the gap. Efficient on small or nearly-sorted arrays; used as the final stage in Timsort and Introsort.

**Implementation** — `InsertionSort/InsertionSorter.cs`

| Case    | Time  | Notes                                      |
|---------|-------|--------------------------------------------|
| Best    | O(n)  | Already sorted; inner loop never runs      |
| Average | O(n²) | Random order                               |
| Worst   | O(n²) | Reverse order                              |

**Space:** O(1) — in-place. **Stable:** Yes. **Adaptive:** Yes.

---

### — Divide-and-Conquer / Hybrid —

---

### 4. Merge Sort

**How it works**
Recursively splits the array in half until sub-arrays are trivially sorted (length 1), then merges adjacent sorted sub-arrays by comparing front elements in order. The merge step preserves the relative order of equal elements, making Merge Sort stable.

**Implementation** — `MergeSort/MergeSorter.cs`

| Case    | Time       | Notes                                 |
|---------|------------|---------------------------------------|
| Best    | O(n log n) | Always divides and merges             |
| Average | O(n log n) | Random order                          |
| Worst   | O(n log n) | Guaranteed regardless of input order  |

**Space:** O(n) — requires a temporary array for the merge step. **Stable:** Yes. **Adaptive:** No.

> Preferred when stability is required and extra memory is acceptable.

---

### 5. Quick Sort

**How it works**
Selects a pivot element and rearranges the array so elements ≤ pivot are to its left and elements > pivot are to its right (Lomuto partition). Recursively sorts each partition. Uses **median-of-three** pivot selection (median of first, middle, and last) to reduce worst-case probability.

**Implementation** — `QuickSort/QuickSorter.cs`

| Case    | Time       | Notes                                                        |
|---------|------------|--------------------------------------------------------------|
| Best    | O(n log n) | Balanced partitions                                          |
| Average | O(n log n) | Random order; median-of-three keeps partitions balanced      |
| Worst   | O(n²)      | Adversarial input; very unlikely with median-of-three        |

**Space:** O(log n) average — implicit recursion stack. **Stable:** No. **Adaptive:** No.

> Fastest in practice due to excellent cache locality; the basis of most standard-library sorts.

---

### 6. Tim Sort

**How it works**
Splits the array into small runs of up to 32 elements, sorts each run with Insertion Sort, then repeatedly merges adjacent runs using the stable merge step from Merge Sort. Naturally ascending runs in the input are exploited for better real-world performance. Used in Python's `sorted()` / `list.sort()` and Java's `Arrays.sort()` for objects.

**Implementation** — `TimSort/TimSorter.cs`

| Case    | Time       | Notes                                                    |
|---------|------------|----------------------------------------------------------|
| Best    | O(n)       | Input consists of a single sorted run                    |
| Average | O(n log n) | Random order                                             |
| Worst   | O(n log n) | Guaranteed; falls back to plain Merge Sort behaviour     |

**Space:** O(n) — temporary arrays used during the merge phase. **Stable:** Yes. **Adaptive:** Yes.

> The go-to general-purpose sort when both stability and real-world performance matter.

---

### 7. Introsort

**How it works**
Begins with Quick Sort. When recursion depth exceeds 2·⌊log₂(n)⌋, switches to Heap Sort to guarantee O(n log n) worst-case behaviour. Sub-arrays of ≤ 16 elements are finished with Insertion Sort for cache-friendly performance. This three-way hybrid is used by the C++ Standard Library's `std::sort`.

**Implementation** — `Introsort/IntroSorter.cs`

| Case    | Time       | Notes                                           |
|---------|------------|-------------------------------------------------|
| Best    | O(n log n) | Quick Sort dominates on random data             |
| Average | O(n log n) | Quick Sort with median-of-three pivot           |
| Worst   | O(n log n) | Heap Sort fallback prevents O(n²) degeneration  |

**Space:** O(log n) — recursion stack. **Stable:** No. **Adaptive:** No.

> Best of all worlds: Quick Sort speed on average, Heap Sort worst-case guarantee, Insertion Sort finish.

---

### — Other Comparison-based —

---

### 8. Heap Sort

**How it works**
Builds a max-heap in-place, then repeatedly extracts the root (maximum) by swapping it to the end and restoring the heap property, shrinking the heap by one each time.

**Implementation** — `HeapSort/HeapSorter.cs`

| Case    | Time       | Notes                                       |
|---------|------------|---------------------------------------------|
| Best    | O(n log n) | Build heap O(n); each extraction O(log n)   |
| Average | O(n log n) | Random order                                |
| Worst   | O(n log n) | Guaranteed; no early exit                   |

**Space:** O(1) — in-place. **Stable:** No. **Adaptive:** No.

> Combines Merge Sort's O(n log n) guarantee with O(1) space; used as Introsort's fallback.

---

### 9. Shell Sort

**How it works**
A generalisation of Insertion Sort that compares elements separated by a shrinking gap rather than always comparing adjacent elements. Uses **Knuth's sequence** (1, 4, 13, 40, …; h = 3h + 1) for practical performance.

**Implementation** — `ShellSort/ShellSorter.cs`

| Case    | Time           | Notes                              |
|---------|----------------|------------------------------------|
| Best    | O(n log n)     | Nearly-sorted with Knuth's sequence |
| Average | O(n log² n)    | Empirical result                   |
| Worst   | O(n^(3/2))     | Theoretical bound                  |

**Space:** O(1) — in-place. **Stable:** No. **Adaptive:** Yes.

> Simple to implement, no extra memory, good on medium-sized arrays.

---

### 10. Cocktail Shaker Sort

**How it works**
A bidirectional variant of Bubble Sort. Alternates between a left-to-right pass (moves the largest element to the right) and a right-to-left pass (moves the smallest element to the left). Eliminates the "turtle" problem where small values near the end of the array take many passes to reach the front.

**Implementation** — `CocktailShakerSort/CocktailShakerSorter.cs`

| Case    | Time  | Notes                                                |
|---------|-------|------------------------------------------------------|
| Best    | O(n)  | Already sorted; both passes exit immediately         |
| Average | O(n²) | Random order                                         |
| Worst   | O(n²) | Reverse order                                        |

**Space:** O(1) — in-place. **Stable:** Yes. **Adaptive:** Yes.

---

### 11. Comb Sort

**How it works**
Like Bubble Sort but comparisons are made between elements separated by a gap that shrinks by a factor of **1.3** each pass (empirically optimal). Large gaps quickly eliminate turtles; when gap reaches 1, the algorithm is equivalent to Bubble Sort and runs until no swaps occur.

**Implementation** — `CombSort/CombSorter.cs`

| Case    | Time       | Notes                                  |
|---------|------------|----------------------------------------|
| Best    | O(n log n) | Gap sequence eliminates most inversions|
| Average | O(n²/2ᵖ)  | p = number of passes with gap > 1      |
| Worst   | O(n²)      | Many elements remain out of order      |

**Space:** O(1) — in-place. **Stable:** No. **Adaptive:** Yes.

---

### 12. Cycle Sort

**How it works**
Decomposes the permutation into cycles and rotates each cycle in place, writing every element to its correct sorted position exactly once. This minimises the total number of writes to at most **n−1**.

**Implementation** — `CycleSort/CycleSorter.cs`

| Case    | Time  | Notes                                         |
|---------|-------|-----------------------------------------------|
| Best    | O(n²) | No early exit; always scans remaining elements|
| Average | O(n²) | Random order                                  |
| Worst   | O(n²) | Reverse order                                 |

**Space:** O(1) — in-place. **Stable:** No. **Adaptive:** No.

> Theoretically optimal for minimising memory writes — ideal for write-expensive media like flash storage.

---

### 13. Tree Sort

**How it works**
Inserts all elements into an unbalanced binary search tree (BST), then reads them back via an in-order traversal, which visits nodes in ascending order.

**Implementation** — `TreeSort/TreeSorter.cs`

| Case    | Time       | Notes                                              |
|---------|------------|----------------------------------------------------|
| Best    | O(n log n) | Balanced tree (random input)                       |
| Average | O(n log n) | Random order                                       |
| Worst   | O(n²)      | Already-sorted input produces a degenerate BST     |

**Space:** O(n) — BST nodes allocated on the heap. **Stable:** Yes (left-leaning insert). **Adaptive:** No.

> A self-balancing BST (AVL, Red-Black) would guarantee O(n log n) worst case.

---

### — Non-comparison Sorts —

> These algorithms do not compare element pairs. Instead they exploit the structure of the data (integer values or floating-point distribution) to sort in sub-O(n log n) time. They are specialised to specific input types and cannot use the generic `IComparable<T>` interface.

---

### 14. Counting Sort  *(integers only)*

**How it works**
Counts the occurrences of each distinct integer value, then reconstructs the sorted array from those counts. The count array is offset by `min` to support negative integers.

**Implementation** — `CountingSort/CountingSorter.cs`

| Case    | Time     | Notes                                         |
|---------|----------|-----------------------------------------------|
| Best    | O(n + k) | k = value range (max − min + 1)               |
| Average | O(n + k) | Independent of element ordering               |
| Worst   | O(n + k) | Large k dominates if range is much bigger than n |

**Space:** O(k) — count array proportional to value range.

> Optimal when the value range k is small relative to n (e.g., sorting exam scores 0–100).

---

### 15. Radix Sort  *(integers only)*

**How it works**
LSD (Least Significant Digit) Radix Sort processes digits from units up to the most significant, using a stable Counting Sort at each digit position. Negative integers are handled by sorting their absolute values separately, reversing them, then prepending them before the positives.

**Implementation** — `RadixSort/RadixSorter.cs`

| Case    | Time    | Notes                                        |
|---------|---------|----------------------------------------------|
| Best    | O(n · d)| d = number of decimal digits in the maximum value |
| Average | O(n · d)| Independent of element ordering              |
| Worst   | O(n · d)| Large values increase d                      |

**Space:** O(n + 10) — output buffer plus 10-slot digit count array.

> Outperforms comparison sorts when d is small (e.g., sorting millions of 32-bit integers).

---

### 16. Bucket Sort  *(doubles only)*

**How it works**
Distributes elements into n equally-sized buckets based on their normalised position within [min, max], sorts each bucket individually with the built-in sort, then concatenates the sorted buckets.

**Implementation** — `BucketSort/BucketSorter.cs`

| Case    | Time     | Notes                                             |
|---------|----------|---------------------------------------------------|
| Best    | O(n + k) | Uniform distribution; one element per bucket      |
| Average | O(n + k) | k buckets sorted in O(1) average                  |
| Worst   | O(n²)    | All elements land in the same bucket              |

**Space:** O(n + k) — bucket lists.

> Achieves O(n) in practice for uniformly distributed real-valued data.

---

## Comparison Summary

| #  | Algorithm            | Best        | Average     | Worst       | Space    | Stable | Adaptive | Input type |
|----|----------------------|-------------|-------------|-------------|----------|--------|----------|------------|
| 1  | Bubble Sort          | O(n)        | O(n²)       | O(n²)       | O(1)     | Yes    | Yes      | Generic    |
| 2  | Selection Sort       | O(n²)       | O(n²)       | O(n²)       | O(1)     | No†    | No       | Generic    |
| 3  | Insertion Sort       | O(n)        | O(n²)       | O(n²)       | O(1)     | Yes    | Yes      | Generic    |
| 4  | Merge Sort           | O(n log n)  | O(n log n)  | O(n log n)  | O(n)     | Yes    | No       | Generic    |
| 5  | Quick Sort           | O(n log n)  | O(n log n)  | O(n²)‡      | O(log n) | No     | No       | Generic    |
| 6  | Tim Sort             | O(n)        | O(n log n)  | O(n log n)  | O(n)     | Yes    | Yes      | Generic    |
| 7  | Introsort            | O(n log n)  | O(n log n)  | O(n log n)  | O(log n) | No     | No       | Generic    |
| 8  | Heap Sort            | O(n log n)  | O(n log n)  | O(n log n)  | O(1)     | No     | No       | Generic    |
| 9  | Shell Sort           | O(n log n)  | O(n log² n) | O(n^(3/2))  | O(1)     | No     | Yes      | Generic    |
| 10 | Cocktail Shaker Sort | O(n)        | O(n²)       | O(n²)       | O(1)     | Yes    | Yes      | Generic    |
| 11 | Comb Sort            | O(n log n)  | O(n²/2ᵖ)   | O(n²)       | O(1)     | No     | Yes      | Generic    |
| 12 | Cycle Sort           | O(n²)       | O(n²)       | O(n²)       | O(1)     | No     | No       | Generic    |
| 13 | Tree Sort            | O(n log n)  | O(n log n)  | O(n²)       | O(n)     | Yes    | No       | Generic    |
| 14 | Counting Sort        | O(n + k)    | O(n + k)    | O(n + k)    | O(k)     | Yes    | No       | `int[]`    |
| 15 | Radix Sort           | O(n · d)    | O(n · d)    | O(n · d)    | O(n)     | Yes    | No       | `int[]`    |
| 16 | Bucket Sort          | O(n + k)    | O(n + k)    | O(n²)       | O(n)     | Yes*   | No       | `double[]` |

† Selection Sort is not stable in this swap-based implementation.
‡ Quick Sort worst case is O(n²) in theory; median-of-three makes it very unlikely in practice.
\* Bucket Sort stability depends on the inner sort used per bucket (built-in `List<T>.Sort` is not stable).

---

## Glossary

**Stable** — equal elements preserve their original relative order after sorting.
**Adaptive** — performance improves when the input is already partially sorted.
**k** — value range (Counting Sort) or number of buckets (Bucket Sort).
**d** — number of decimal digits in the maximum absolute value (Radix Sort).
