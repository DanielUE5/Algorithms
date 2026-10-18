using System;
using System.Linq;

int[] numbers = Console.ReadLine()!
    .Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries)
    .Select(int.Parse)
    .ToArray();

Console.WriteLine(Sum(numbers, 0));

static long Sum(int[] numbers, int index)
{
    if (index == numbers.Length)
        return 0;

    return numbers[index] + Sum(numbers, index + 1);
}
