namespace Day2
{
class Program
{
    public static char[] order = "roygbv".ToCharArray();
    
    static void Main(string[] args)
    {
        Console.WriteLine("Goodbye, World!");
        
        string input = File.ReadAllText("../../../input.txt");

        int distance = 0;
        for (int i = 0; i < input.Length-1; i++)
        {
            distance += GetDistanceToNext(input[i], input[i+1]);
        }

        Console.WriteLine(distance);
    }
    
    public static int GetDistanceToNext(char current, char next)
    {
        if (current == next)
            return 6;

        bool bFoundCurrent = false;
        int steps = 0;
        for (int i = 0; i < order.Length; i++)
        {
            if (order[i] == current)
                bFoundCurrent = true;
            if (bFoundCurrent)
                steps++;
            if (order[i] == next)
                break;
        }
        return steps;
    }
}
}