public class Day3
{

    public static HashSet<Position> TreePositions = new HashSet<Position>();
    public static void Main(string[] args)
    {
        First();
        Second();
    }


    private static void First()
    {
        var lines = File.ReadAllLines("dayInput3.txt");
        int sum = 0;
        for (int y = 0; y < lines.Length; y++)
        {
            for (int x = 0; x < lines[0].Length; x++)
            {
                if (lines[y][x] == '#') {
                    int offset = 1;
                    while (true)
                    {
                        if (y + offset >= lines.Length || x + offset >= lines[0].Length)
                        {
                            break;
                        }

                        if (lines[y][x + offset] == '#' &&
                            lines[y + offset][x + offset] == '#' &&
                            lines[y + offset][x] == '#')
                        {
                            sum++;
                        }
                        offset++;
                    }
                }

            }
        }

        Console.WriteLine(sum);
    }
    private static void Second()
    {
        var lines = File.ReadAllLines("dayInput3.txt");
        int sum = 0;

        for (int y = 0; y < lines.Length; y++)
        {
            for (int x = 0; x < lines[0].Length; x++)
            {
                if (lines[y][x] == '#')
                {
                    TreePositions.Add(new Position(x, y));
                }
            }
        }


        foreach (var tree in TreePositions)
        {
            sum += CalculateSquares(tree);
        }

        Console.WriteLine(sum);
    }

    public struct Position
    {
        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }

        public int X { get; }
        public int Y { get; }

    }


    private static int CalculateSquares(Position position)
    {
        var list = TreePositions.Where(x => x.X > position.X && x.Y >= position.Y).ToList();
        var sum = 0;
        foreach (var tree in list)
        {
            int deltaX = tree.X - position.X;
            int deltaY = tree.Y - position.Y;

            var position1 = new Position(tree.X - deltaY, tree.Y + deltaX);
            var position2 = new Position(position1.X - deltaX, position1.Y - deltaY);

            if (TreePositions.Contains(position1) &&
                TreePositions.Contains(position2)
               )
            {
                sum++;
            }
        }
        return sum;
    }
}