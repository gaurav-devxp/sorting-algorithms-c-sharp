# Sorting Algorithms

A .NET 10 command-line demo of three fundamental comparison-based sorting algorithms, each implemented as a separate class library with generic support and full unit test coverage.

## Solution Structure

```
SortingAlgorithms/
├── BubbleSort/               # Class library — BubbleSorter<T>
├── SelectionSort/            # Class library — SelectionSorter<T>
├── InsertionSort/            # Class library — InsertionSorter<T>
├── SortingAlgorithms/        # Console host (references all three libraries)
└── SortingAlgorithms.Tests/  # xUnit test project
```

## Running the CLI

```bash
cd SortingAlgorithms
dotnet run
```

Follow the interactive prompts to choose an algorithm and supply a list of integers.

## Running the Tests

```bash
dotnet test
```

---

## Algorithms

### 1. Bubble Sort

**How it works**
Repeatedly steps through the array comparing each pair of adjacent elements, swapping them if they are in the wrong order. After each full pass the largest unsorted element has "bubbled" to its correct position at the end. An early-exit flag stops the algorithm as soon as a pass completes with no swaps, meaning the array is already sorted.

**Implementation** — `BubbleSort/BubbleSorter.cs`

| Case    | Time Complexity | Notes                                       |
|---------|-----------------|---------------------------------------------|
| Best    | O(n)            | Array already sorted; early-exit triggers   |
| Average | O(n²)           | Random order                                |
| Worst   | O(n²)           | Array sorted in reverse order               |

**Space Complexity:** O(1) — in-place, only a few scalar variables used.

---

### 2. Selection Sort

**How it works**
Divides the array into a growing sorted region on the left and a shrinking unsorted region on the right. On each pass it scans the unsorted region to find the minimum element and swaps it into the next sorted position. Unlike Bubble Sort there is no early-exit: the full n−1 passes always run regardless of the input order.

**Implementation** — `SelectionSort/SelectionSorter.cs`

| Case    | Time Complexity | Notes                                              |
|---------|-----------------|-----------------------------------------------------|
| Best    | O(n²)           | No early exit — always scans the full unsorted half |
| Average | O(n²)           | Random order                                        |
| Worst   | O(n²)           | Reverse order                                       |

**Space Complexity:** O(1) — in-place.

> Selection Sort makes at most **n−1 swaps**, making it useful when write operations are expensive.

---

### 3. Insertion Sort

**How it works**
Builds the final sorted array one element at a time. Starting from the second element it takes each new element (the "key") and shifts all previously sorted elements that are greater than the key one position to the right, then inserts the key into the gap. It is efficient on small or nearly-sorted arrays and is the algorithm of choice for the final pass in hybrid sorts like Timsort.

**Implementation** — `InsertionSort/InsertionSorter.cs`

| Case    | Time Complexity | Notes                                    |
|---------|-----------------|------------------------------------------|
| Best    | O(n)            | Array already sorted; inner loop never runs |
| Average | O(n²)           | Random order                             |
| Worst   | O(n²)           | Array sorted in reverse order            |

**Space Complexity:** O(1) — in-place.

---

## Comparison Summary

| Algorithm      | Best   | Average | Worst  | Space | Stable | Adaptive |
|----------------|--------|---------|--------|-------|--------|----------|
| Bubble Sort    | O(n)   | O(n²)   | O(n²)  | O(1)  | Yes    | Yes      |
| Selection Sort | O(n²)  | O(n²)   | O(n²)  | O(1)  | No*    | No       |
| Insertion Sort | O(n)   | O(n²)   | O(n²)  | O(1)  | Yes    | Yes      |

\* Selection Sort is not stable in this swap-based implementation — equal elements may change relative order.

**Stable** — equal elements preserve their original relative order.
**Adaptive** — performance improves when the input is partially sorted.
