using System;
using System.Linq;

int[] numbers = Console.ReadLine()!
    .Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries)
    .Select(int.Parse)
    .ToArray();

QuickSorter.Sort(numbers);
Console.WriteLine(string.Join(" ", numbers));

public static class QuickSorter
{
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        SortRange(array, 0, array.Length - 1);
    }

    private static void SortRange<T>(T[] array, int left, int right) where T : IComparable<T>
    {
        if (left >= right) return;
        int pivotIndex = Partition(array, left, right);
        SortRange(array, left, pivotIndex - 1);
        SortRange(array, pivotIndex + 1, right);
    }

    // The first element of the partition is the pivot, as in the exercise.
    private static int Partition<T>(T[] array, int left, int right) where T : IComparable<T>
    {
        T pivot = array[left];
        int i = left + 1;
        int j = right;
        while (true)
        {
            while (i <= right && array[i].CompareTo(pivot) < 0) i++;
            while (j > left && array[j].CompareTo(pivot) > 0) j--;
            if (i >= j) break;
            (array[i], array[j]) = (array[j], array[i]);
            i++;
            j--;
        }
        (array[left], array[j]) = (array[j], array[left]);
        return j;
    }
}
