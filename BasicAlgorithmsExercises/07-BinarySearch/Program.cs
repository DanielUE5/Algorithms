using System;
using System.Linq;

int[] numbers = Console.ReadLine()!
    .Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries)
    .Select(int.Parse)
    .ToArray();
int key = int.Parse(Console.ReadLine()!);
Console.WriteLine(BinarySearch.IndexOf(numbers, key));

public static class BinarySearch
{
    public static int IndexOf(int[] array, int key)
    {
        int left = 0;
        int right = array.Length - 1;
        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            if (array[mid] == key) return mid;
            if (key < array[mid]) right = mid - 1;
            else left = mid + 1;
        }
        return -1;
    }
}
