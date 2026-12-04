using System.Text;

public class Day4
{

    public static void Main(string[] args)
    {
        First();
        Second();
    }


    private static void First()
    {
        var lines = File.ReadAllLines("dayInput4.txt");
        List<string> result = new List<string>();

        int sum = 0;
        foreach (var line in lines)
        {
            //fråga inte varför jag testar alla kombinationer i värden...De var de första jag tänkte på
            sum += TestAllCombinations(line).Length;
        }

        Console.WriteLine(sum);
    }
    private static void Second()
    {
        var lines = File.ReadAllLines("dayInput4.txt");
        var line = lines.Aggregate((x, y) => x + y);

        int sum = 0;
        for (int i = 0; i < line.Length; i++)
        {
            string correctStringPart = line.Substring(0, i);
            //Mycket rimligare lösning ^^
            if (TestString2(correctStringPart,line))
            {
                Console.WriteLine(correctStringPart.Length);
                return;
            }
        }
    }



    public static string TestAllCombinations(string barcode)
    {
        string[] arrayOfOptions = new string[] { "", "r", "o", "y", "g", "b", "v"};
        int i = 0;
        while (true)
        {
            var (temp,num) = Counter(i);
            i = num;
            List<string> list = new List<string>();
            for (int u = 0; u < temp.Length; u++)
            {
                list.Add(arrayOfOptions[int.Parse(temp[u].ToString())]);
            }
            string te = "";
            foreach (var l in list)
            {
                te += l.ToString();
            }
            if (TestString(te, barcode))
            {
                return te;
            }
        }
    }
    
    public static (string,int) Counter(int number)
    {
        number++;
        int test = number;

        string temp = "";
        while (number > 0)
        {
            temp = number % 7 + temp;
            number /= 7;
        }
        return (temp,test);
    }


    public static bool TestString(string input, string barcode)
    {
        string newbarcode = input;
        while (newbarcode.Length + input.Length <= barcode.Length)
        {
            newbarcode += input;
        }
        int delta = barcode.Length - newbarcode.Length;
        newbarcode += input.Substring(0, delta);
        bool isCorrect = true;
        for (int i = 0; i < newbarcode.Length; i++)
        {
            if (newbarcode[i] != barcode[i] && barcode[i] != '?')
            {
                isCorrect = false; 
                break;
            }
        }
        return isCorrect;
    }

    public static bool TestString2(string input, string barcode)
    {
        if (input.Length == 0)
        {
            return false;
        }
        string newbarcode = input;
        StringBuilder stringbuilder = new StringBuilder(input);
        int charsToAdd = barcode.Length % input.Length;
        for (int i =0; i < charsToAdd; i++)
        {
            barcode += "?";
        }
        int offset = input.Length;
        string substring = "";
        while (offset + input.Length <= barcode.Length)
        {
            substring = barcode.Substring(offset, input.Length);
            for (int i = 0; i < input.Length; i++)
            {
                if (stringbuilder[i] == substring[i] || stringbuilder[i] == '?' || substring[i] == '?')
                {
                    if (stringbuilder[i] != substring[i] && stringbuilder[i] == '?')
                    {
                        stringbuilder[i] = substring[i];
                    }
                }
                else
                {
                    return false;
                }

            }
            offset += input.Length;
        }
        return true;
    }

}