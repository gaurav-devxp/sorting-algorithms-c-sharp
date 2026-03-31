using BubbleSort;
using BucketSort;
using CocktailShakerSort;
using CombSort;
using CountingSort;
using CycleSort;
using HeapSort;
using InsertionSort;
using Introsort;
using MergeSort;
using QuickSort;
using RadixSort;
using SelectionSort;
using ShellSort;
using TimSort;
using TreeSort;

namespace SortingAlgorithms;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("================================");
        Console.WriteLine("   Sorting Algorithms Demo     ");
        Console.WriteLine("================================");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("── Comparison O(n²) ─────────────────");
            Console.WriteLine("   1  Bubble Sort");
            Console.WriteLine("   2  Selection Sort");
            Console.WriteLine("   3  Insertion Sort");
            Console.WriteLine("── Divide-and-Conquer / Hybrid ───────");
            Console.WriteLine("   4  Merge Sort");
            Console.WriteLine("   5  Quick Sort");
            Console.WriteLine("   6  Tim Sort");
            Console.WriteLine("   7  Introsort");
            Console.WriteLine("── Other Comparison-based ────────────");
            Console.WriteLine("   8  Heap Sort");
            Console.WriteLine("   9  Shell Sort");
            Console.WriteLine("  10  Cocktail Shaker Sort");
            Console.WriteLine("  11  Comb Sort");
            Console.WriteLine("  12  Cycle Sort");
            Console.WriteLine("  13  Tree Sort");
            Console.WriteLine("── Non-comparison ────────────────────");
            Console.WriteLine("  14  Counting Sort  (integers)");
            Console.WriteLine("  15  Radix Sort     (integers)");
            Console.WriteLine("  16  Bucket Sort    (decimals)");
            Console.WriteLine("──────────────────────────────────────");
            Console.WriteLine("   0  Exit");
            Console.Write("\nChoice: ");

            string? choiceStr = Console.ReadLine()?.Trim();

            if (!int.TryParse(choiceStr, out int choice) || choice < 0 || choice > 16)
            {
                Console.WriteLine("Invalid choice. Enter a number from 0 to 16.");
                continue;
            }

            if (choice == 0) break;

            // Bucket Sort uses doubles; all others use integers.
            if (choice == 16)
            {
                Console.Write("Enter decimal numbers separated by spaces: ");
                string? raw = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(raw)) { Console.WriteLine("No input provided."); continue; }

                double[] doubles;
                try
                {
                    doubles = raw
                        .Split([' ', ','], StringSplitOptions.RemoveEmptyEntries)
                        .Select(double.Parse)
                        .ToArray();
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input — please enter decimal numbers only.");
                    continue;
                }

                double[] sortedDoubles = (double[])doubles.Clone();
                BucketSorter.Sort(sortedDoubles);
                Console.WriteLine();
                Console.WriteLine("Algorithm : Bucket Sort");
                Console.WriteLine($"Input     : [{string.Join(", ", doubles)}]");
                Console.WriteLine($"Sorted    : [{string.Join(", ", sortedDoubles)}]");
                continue;
            }

            Console.Write("Enter integers separated by spaces: ");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) { Console.WriteLine("No input provided."); continue; }

            int[] numbers;
            try
            {
                numbers = input
                    .Split([' ', ','], StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse)
                    .ToArray();
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input — please enter whole numbers only.");
                continue;
            }

            int[] sorted = (int[])numbers.Clone();

            string algorithmName = choice switch
            {
                1  => "Bubble Sort",
                2  => "Selection Sort",
                3  => "Insertion Sort",
                4  => "Merge Sort",
                5  => "Quick Sort",
                6  => "Tim Sort",
                7  => "Introsort",
                8  => "Heap Sort",
                9  => "Shell Sort",
                10 => "Cocktail Shaker Sort",
                11 => "Comb Sort",
                12 => "Cycle Sort",
                13 => "Tree Sort",
                14 => "Counting Sort",
                _  => "Radix Sort"
            };

            switch (choice)
            {
                case 1:  BubbleSorter.Sort(sorted);          break;
                case 2:  SelectionSorter.Sort(sorted);       break;
                case 3:  InsertionSorter.Sort(sorted);       break;
                case 4:  MergeSorter.Sort(sorted);           break;
                case 5:  QuickSorter.Sort(sorted);           break;
                case 6:  TimSorter.Sort(sorted);             break;
                case 7:  IntroSorter.Sort(sorted);           break;
                case 8:  HeapSorter.Sort(sorted);            break;
                case 9:  ShellSorter.Sort(sorted);           break;
                case 10: CocktailShakerSorter.Sort(sorted);  break;
                case 11: CombSorter.Sort(sorted);            break;
                case 12: CycleSorter.Sort(sorted);           break;
                case 13: TreeSorter.Sort(sorted);            break;
                case 14: CountingSorter.Sort(sorted);        break;
                case 15: RadixSorter.Sort(sorted);           break;
            }

            Console.WriteLine();
            Console.WriteLine($"Algorithm : {algorithmName}");
            Console.WriteLine($"Input     : [{string.Join(", ", numbers)}]");
            Console.WriteLine($"Sorted    : [{string.Join(", ", sorted)}]");
        }

        Console.WriteLine("\nGoodbye!");
    }
}
