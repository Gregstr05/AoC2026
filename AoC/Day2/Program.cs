namespace Day2
{
class Program
{
    private static string order = "roygbv";
    
    static void Main(string[] args)
    {
        Console.WriteLine("Goodbye, World!");
        
        string input = File.ReadAllText("../../../input.txt").Trim();

        long total = 0;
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
    }
    
    /*
    public static int GetDistanceToNext(char current, char next)
    {
        int cur = Array.IndexOf(order, current);
        int nxt = Array.IndexOf(order, next);
        int dist = (nxt - cur + order.Length) % order.Length;
        return dist == 0 ? order.Length : dist;
    }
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