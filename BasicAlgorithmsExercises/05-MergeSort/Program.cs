using System;
using System.Linq;

int[] numbers = Console.ReadLine()!
    .Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries)
    .Select(int.Parse)
    .ToArray();

MergeSorter<int>.Sort(numbers);
Console.WriteLine(string.Join(" ", numbers));

public static class MergeSorter<T> where T : IComparable<T>
{
    public static void Sort(T[] array)
    {
        T[] auxiliary = new T[array.Length];
        SortRange(array, auxiliary, 0, array.Length - 1);
    }

    private static void SortRange(T[] array, T[] auxiliary, int left, int right)
    {
        if (left >= right) return;
        int mid = left + (right - left) / 2;
        SortRange(array, auxiliary, left, mid);
        SortRange(array, auxiliary, mid + 1, right);
        Merge(array, auxiliary, left, mid, right);
    }

    private static void Merge(T[] array, T[] auxiliary, int left, int mid, int right)
    {
        if (array[mid].CompareTo(array[mid + 1]) <= 0) return;
        Array.Copy(array, left, auxiliary, left, right - left + 1);
        int i = left;
        int j = mid + 1;
        for (int k = left; k <= right; k++)
        {
            if (i > mid) array[k] = auxiliary[j++];
            else if (j > right) array[k] = auxiliary[i++];
            else if (auxiliary[i].CompareTo(auxiliary[j]) <= 0) array[k] = auxiliary[i++];
            else array[k] = auxiliary[j++];
        }
    }
}
