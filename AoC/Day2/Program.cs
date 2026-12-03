using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;

namespace Day2
{
class Program
{
    private static char[] order = "roygbv".ToArray();
    
    static void Main(string[] args)
    {
        Console.WriteLine("Goodbye, World!");
        
        string input = File.ReadAllText("../../../input.txt").Trim();
		
		var counts = input.GroupBy(c=> c)
			.ToDictionary(g => g.Key, g => g.Count());
		
		var distinct = order.Where(counts.ContainsKey).ToList();

        /*long total = 0;
        int pos = 0; // 'r'

        foreach (char c in input)
        {
            int steps = 0;
            do
            {
                pos = (pos + 1) % 6;
                steps++;
            } while (order[pos] != c);
            total += steps;
        }

        Console.WriteLine(total);
        Console.WriteLine(total % 6);
*/		
		
		long best = 0;
		foreach (var perm in Permutations(distinct))
		{
			long total = GetDistanceToNext('r', perm[0]);
			for (int i = 0; i < perm.Count - 1; i++)
				total += GetDistanceToNext(perm[i], perm[i+1]);
			
			foreach (char c in perm)
				total += 6L * (counts[c] -1);
			
			if (total <= best)
				continue;
			best = total;
		}
		
		Console.WriteLine(best);
		
    }
				 
	public static IEnumerable<List<char>> Permutations(List<char> items)
	{
		if (items.Count <= 1)
		{
			yield return new List<char>(items);
			yield break;
		}
		for (int i = 0; i < items.Count; i++)
		{
			var rest = items.Where((_, j) => j != i).ToList();
			foreach (var tail in Permutations(rest))
			{
				tail.Insert(0, items[i]);
				yield return tail;
			}
		}
	}
    
    
    public static int GetDistanceToNext(char current, char next)
    {
        int cur = Array.IndexOf(order, current);
        int nxt = Array.IndexOf(order, next);
        int dist = (nxt - cur + order.Length) % order.Length;
        return dist == 0 ? order.Length : dist;
    }
	/*
    public static int GetDistanceToNext(char current, char next)
    {
        if (current == next)
            return 6;

        bool bFoundCurrent = false;
        int steps = 0;
        for (int i = 0; i < order.Length*2; i++)
        {
            if (bFoundCurrent)
                steps++;
            if (order[i%order.Length] == current)
                bFoundCurrent = true;
            if (bFoundCurrent && order[i%order.Length] == next)
                break;
        }
        return steps;
    }
    */
}
}
