namespace Day4;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Goodbye, World!");
        
        using StreamReader input = File.OpenText("../../../input.txt");

        int sum = 0;
        
        while (!input.EndOfStream)
        {
            string line = input.ReadLine();

            int length = line.Length;
            int unknowns = line.Select(x => x == '?').Count(x => x);

            if (unknowns == length)
            {
                sum++;
                continue;
            }

            if (length - unknowns == 1)
            {
                sum++;
                continue;
            }
            
        }

        Console.WriteLine(sum);
    }
}