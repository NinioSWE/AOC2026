public class Day2
{
    public static void Main(string[] args)
    {
        First();
        Second();
    }


    private static void First()
    {
        var lines = File.ReadAllLines("dayInput2.txt");

        var text = lines[0];
        Queue<char> travelProgram = new Queue<char>();
        foreach (var character in text)
        {
            travelProgram.Enqueue(character);
        }

        int counter = 0;
        bool hasStarted = false;
        string looptext = "roygbv";
        int i = 0;
        while(true)
        {
            if (!hasStarted)
            {
                if (looptext[i] == 'r')
                {
                    hasStarted = true;
                    counter++;
                }
            }
            else {
                if (looptext[i] == travelProgram.Peek())
                {
                    travelProgram.Dequeue();
                }
                if (travelProgram.Count == 0)
                {
                    break;
                }
                counter++;
             }
            i++;
            i = i % looptext.Length;
        }
        Console.WriteLine(counter);
    }
    private static void Second()
    {
        Dictionary<char, int> sortMap = new Dictionary<char, int>();
        sortMap.Add('r', 1);
        sortMap.Add('v', 2);
        sortMap.Add('b', 3);
        sortMap.Add('g', 4);
        sortMap.Add('y', 5);
        sortMap.Add('o', 6);

        var lines = File.ReadAllLines("dayInput2.txt");

        var text = lines[0];
        text = new string(text.OrderBy(x => sortMap[x]).ToArray());


        Queue<char> travelProgram = new Queue<char>();
        foreach (var character in text)
        {
            travelProgram.Enqueue(character);
        }

        int counter = 0;
        bool hasStarted = false;
        string looptext = "roygbv";
        int i = 0;
        while (true)
        {
            if (!hasStarted)
            {
                if (looptext[i] == 'r')
                {
                    hasStarted = true;
                    counter++;
                }
            }
            else
            {
                if (looptext[i] == travelProgram.Peek())
                {
                    travelProgram.Dequeue();
                }
                if (travelProgram.Count == 0)
                {
                    break;
                }
                counter++;
            }
            i++;
            i = i % looptext.Length;
        }
        Console.WriteLine(counter);
    }
}