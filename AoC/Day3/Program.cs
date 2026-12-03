namespace Day3;

class Program
{
    static void Main(string[] args)
    {
        var input = new List<string>();
        using var sr = new StreamReader("../../../input.txt");
        while (sr.ReadLine() is { } line)
        {
            input.Add(line);
        }
        
        var trees = new List<(int x, int y)>();
        for (int y = 0; y < input.Count; y++)
        {
            for (int x = 0; x < input[y].Length; x++)
            {
                if (input[y][x] == '#')
                    trees.Add((x, y));
            }
        }

        var treeSet = trees.ToHashSet();

        int diagonalCount = 0;

        // Every unordered pair of trees is a candidate diagonal
        for (int i = 0; i < trees.Count; i++)
        {
            var (x1, y1) = trees[i];
            for (int j = i + 1; j < trees.Count; j++)
            {
                var (x2, y2) = trees[j];

                int dx = x2 - x1;
                int dy = y2 - y1;
                int cx = x1 + x2;
                int cy = y1 + y2;

                // half integers => makes no sense
                if (((cx - dy) | (cy + dx) | (cx + dy) | (cy - dx)) % 2 != 0)
                    continue;

                var q1 = ((cx - dy) / 2, (cy + dx) / 2);
                var q2 = ((cx + dy) / 2, (cy - dx) / 2);

                if (treeSet.Contains(q1) && treeSet.Contains(q2))
                    diagonalCount++;
            }
        }

        int squareCount = diagonalCount / 2;

        Console.WriteLine(squareCount);
    }
}