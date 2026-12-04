namespace Day4;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Goodbye, World!");
        
        string input = File.ReadAllText("../../../input.txt").Replace("\n", "");
        Console.WriteLine(input);
/*
        int sum = 0;
        
        while (!input.EndOfStream)
        {
            string line = input.ReadLine();

            if (line.Length == 0)
            {
                continue;
            }

            sum += MinInstructions(line);
            
        }*/

        Console.WriteLine(MinInstructions(input));
    }

    static int MinInstructions(string barcode)
    {
        int n = barcode.Length;
        
        var known = new List<(int index, char letter)>();
        for (int i = 0; i < n; i++)
        {
            if (barcode[i] != '?')
            {
                known.Add((i, barcode[i]));
            }
        }
        
        // Try periods
        for (int p = 1; p <= n; p++)
        {
            if (IsPeriodConsistent(known, p))
            {
                return p;
            }
        }
        
        return 1;
    }

    static bool IsPeriodConsistent(List<(int index, char letter)> known, int p)
    {
        var assigned = new Dictionary<int, char>();

        foreach ((int index, char letter) in known)
        {
            int r = index % p;

            if (assigned.TryGetValue(r, out char existing) && existing != letter)
                return false;
            
            assigned[r] = letter;
        }
        
        return true;
    }
}