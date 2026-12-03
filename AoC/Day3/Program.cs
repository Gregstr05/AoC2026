namespace Day3;

class Program
{
    static List<string> input = new List<string>();
    
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        
        StreamReader sr = new StreamReader("../../../input.txt");

        while (!sr.EndOfStream)
        {
            input.Add(sr.ReadLine());
        }


        int squareCount = 0;
        
        for (int y = 0; y < input.Count; y++)
        {
            List<int> indeces = new List<int>();
            for (int x = 0; x < input[y].Length; x++)
            {
                if (input[y][x] == '#')
                    indeces.Add(x);
            }

            for (int index = 0; index < indeces.Count-1; index++)
            {
                int x1 = indeces[index];
                for (int offset = 1; offset < indeces.Count - index; offset++)
                {
                    int x2 = indeces[index + offset];
                    int length = Math.Abs(x2 - x1);

                    int y2 = y + length;
                    if (y2 >= input.Count)
                        break;
                    
                    if (input[y+length][x1] == '#' && input[y+length][x2] == '#')
                        squareCount++;
                }
            }
        }

        Console.WriteLine(squareCount);
    }
}