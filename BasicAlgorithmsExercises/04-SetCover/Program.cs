using System;
using System.Collections.Generic;
using System.Linq;

int[] universe = ReadNumbers();
int numberOfSets = int.Parse(Console.ReadLine()!);
var sets = new List<int[]>();
for (int i = 0; i < numberOfSets; i++)
    sets.Add(ReadNumbers());

List<int[]> selected = ChooseSets(sets, universe);
Console.WriteLine($"Sets to take ({selected.Count}):");
foreach (int[] set in selected)
    Console.WriteLine($"{{ {string.Join(", ", set)} }}");

static int[] ReadNumbers() => Console.ReadLine()!
    .Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries)
    .Select(int.Parse)
    .ToArray();

static List<int[]> ChooseSets(List<int[]> sets, int[] universe)
{
    var uncovered = new HashSet<int>(universe);
    var selected = new List<int[]>();

    while (uncovered.Count > 0)
    {
        // OrderByDescending is stable: on ties, keep the original input order.
        int[]? best = sets
            .OrderByDescending(set => set.Distinct().Count(uncovered.Contains))
            .FirstOrDefault();

        if (best is null || !best.Any(uncovered.Contains))
            throw new InvalidOperationException("The given sets cannot cover the universe.");

        selected.Add(best);
        sets.Remove(best);
        foreach (int element in best)
            uncovered.Remove(element);
    }

    return selected;
}
