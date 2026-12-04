public class Day1
{
    public static void Main(string[] args)
    {
        First();
        Second();
    }


    private static void First()
    {
        Dictionary<string,int> dict = new Dictionary<string,int>();

        var lines = File.ReadAllLines("dayInput1.txt");

        foreach (var line in lines)
        {
            if (dict.ContainsKey(line))
            {
                dict[line]++;
            }
            else
            {
                dict.Add(line, 1);
            }
        }
        var results = dict.OrderByDescending(x => x.Value).Take(3).Select(x => x.Key);
        long sum = 1;
        foreach (var result in results)
        {
            sum *= long.Parse(result);
           
        }
        Console.WriteLine(sum);
    }
    private static void Second()
    {
        Dictionary<string, int> dict = new Dictionary<string, int>();

        var lines = File.ReadAllLines("dayInput1.txt");

        foreach (var line in lines)
        {
            if (dict.ContainsKey(line))
            {
                dict[line]++;
            }
            else
            {
                dict.Add(line, 1);
            }
        }
        var results = dict.OrderBy(x => x.Value).Take(3).Select(x => x.Key);
        long sum = 1;
        foreach (var result in results)
        {
            sum *= long.Parse(result);

        }
        Console.WriteLine(sum);
    }
}