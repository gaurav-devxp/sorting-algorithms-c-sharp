using BubbleSort;
using InsertionSort;
using SelectionSort;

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
            Console.WriteLine("Select an algorithm:");
            Console.WriteLine("  1  Bubble Sort");
            Console.WriteLine("  2  Selection Sort");
            Console.WriteLine("  3  Insertion Sort");
            Console.WriteLine("  0  Exit");
            Console.Write("\nChoice: ");

            string? choice = Console.ReadLine()?.Trim();

            if (choice == "0")
                break;

            if (choice is not ("1" or "2" or "3"))
            {
                Console.WriteLine("Invalid choice. Enter 1, 2, 3, or 0.");
                continue;
            }

            Console.Write("Enter integers separated by spaces: ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("No input provided.");
                continue;
            }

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
                "1" => "Bubble Sort",
                "2" => "Selection Sort",
                _ => "Insertion Sort"
            };

            switch (choice)
            {
                case "1": BubbleSorter.Sort(sorted);    break;
                case "2": SelectionSorter.Sort(sorted); break;
                case "3": InsertionSorter.Sort(sorted); break;
            }

            Console.WriteLine();
            Console.WriteLine($"Algorithm : {algorithmName}");
            Console.WriteLine($"Input     : [{string.Join(", ", numbers)}]");
            Console.WriteLine($"Sorted    : [{string.Join(", ", sorted)}]");
        }

        Console.WriteLine("\nGoodbye!");
    }
}
