namespace Day1;

class Program
{
    static void Main(string[] args)
    {
        using StreamReader input = new StreamReader("../../../input.txt");

        Dictionary<int, int> map = new Dictionary<int, int>();
        
        string line;
        while ((line = input.ReadLine()) != null)
        {
            int id = int.Parse(line);
            if (!map.ContainsKey(id))
                map.Add(id, 1);
            map[id]++;
        }

        var top3 = map
            .OrderByDescending(kvp => kvp.Value)
            .Take(3)
            .Select(kvp => kvp.Key)
            .ToList();

        int result = 1;
        foreach (var id in top3)
            result *= id;


        Console.WriteLine("Most:");
        Console.WriteLine(result);

        var bottom3 = map
            .OrderBy(kvp => kvp.Value)
            .Take(3)
            .Select(kvp => kvp.Key)
            .ToList();

        int result2 = 1;
        foreach (var id in bottom3)
        {
            result2 *= id;
        }
        
        Console.WriteLine("Least:");
        Console.WriteLine(result2);
    }
}