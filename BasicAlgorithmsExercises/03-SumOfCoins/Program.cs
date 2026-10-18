using System;
using System.Collections.Generic;
using System.Linq;

int[] coins = Console.ReadLine()!
    .Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries)
    .Select(int.Parse)
    .ToArray();
int targetSum = int.Parse(Console.ReadLine()!);

try
{
    Dictionary<int, int> selectedCoins = ChooseCoins(coins, targetSum);
    Console.WriteLine($"Number of coins to take: {selectedCoins.Values.Sum()}");
    foreach (var (value, count) in selectedCoins)
        Console.WriteLine($"{count} coin(s) with value {value}");
}
catch (InvalidOperationException)
{
    Console.WriteLine("Error");
}

static Dictionary<int, int> ChooseCoins(IEnumerable<int> coins, int targetSum)
{
    var chosen = new Dictionary<int, int>();
    if (targetSum < 0)
        throw new InvalidOperationException();

    foreach (int coin in coins.Distinct().OrderByDescending(x => x))
    {
        if (coin <= 0) continue;
        int count = targetSum / coin;
        if (count == 0) continue;

        chosen[coin] = count;
        targetSum -= count * coin;
        if (targetSum == 0) break;
    }

    if (targetSum != 0)
        throw new InvalidOperationException();

    return chosen;
}
