public class Day5
{

	public static int currentNumber = 0;

	public static Dictionary<string, int> cache = new Dictionary<string, int>();

	public static void Main(string[] args)
	{
		First();
		//Second();
	}


	private static void First()
	{
		var lines = File.ReadAllLines("dayInput5.txt");
		currentNumber = 0;
		var allInstructions = lines[0].Split(" ");

		for(int x = 0; x < allInstructions.Length; x++)
		{
			currentNumber = 0;
			RunInstructions([allInstructions[x]]);
			if (currentNumber == 0)
			{
				continue;
			}
			for (int y = 0; y < allInstructions.Length; y++)
			{
				currentNumber = 0;
				RunInstructions([allInstructions[x], allInstructions[y]]);
				if (currentNumber == 0)
				{
					continue;
				}
				for (int z = 0; z < allInstructions.Length; z++)
				{
					currentNumber = 0;
					RunInstructions([allInstructions[x], allInstructions[y], allInstructions[z]]);
					if (currentNumber == 0)
					{
						continue;
					}
				}
			}
		}

		Console.WriteLine(cache.Values.Distinct().Aggregate((x,y) => x+y));
	}

	private static void Second()
	{
		var lines = File.ReadAllLines("dayInput5.txt");
	}


	public static void RunInstructions(List<string> instructions)
	{
		int index = 0;

		while (index < instructions.Count)
		{
			string instruction = instructions[index];

			if (cache.TryGetValue(currentNumber + instruction, out int newValue))
			{
				currentNumber = newValue;
			}
			else
			{
				int oldNumber = currentNumber;
				if (instruction == "[oct]")
				{
					Oct();
				}
				else if (instruction == "[bksp]")
				{
					Bksp();
				}
				else if (instruction.Contains("->"))
				{
					var temp = instruction.TrimEnd(']').TrimStart('[');
					var ab = temp.Split("->");
					AToB(ab[0], ab[1]);
				}
				else if (instruction.Contains("/"))
				{
					var temp = instruction.TrimEnd(']').TrimStart('[').TrimStart('/');
					var a = temp;
					DivideByA(a);
				}
				else if (instruction.Contains("*"))
				{
					var temp = instruction.TrimEnd(']').TrimStart('[').TrimStart('*');
					var a = temp;
					MultiplyByA(a);
				}
				else
				{
					var a = instruction.TrimEnd(']').TrimStart('[');
					AddNumber(a);
				}
				cache.Add(oldNumber + instruction, currentNumber);
			}
			index++;
		}
		//Console.WriteLine(instructions.Aggregate((x,y) => x+y) + " -> " + currentNumber);

	}

	private static void Oct()
	{
		string temp = "";
		while (currentNumber > 0)
		{
			temp = currentNumber % 8 + temp;
			currentNumber /= 8;
		}
		currentNumber = int.Parse(temp == "" ? "0" : temp);
	}

	private static void Bksp()
	{
		if (currentNumber.ToString().Length == 1)
		{
			currentNumber = 0;
		}
		else
		{
			var temp = currentNumber.ToString();
			temp = temp.Remove(temp.Length - 1);
			currentNumber = int.Parse(temp);
		}
	}

	private static void AToB(string a, string b)
	{
		var temp = currentNumber.ToString();
		temp = temp.Replace(a, b);
		currentNumber = int.Parse(temp);
	}

	private static void DivideByA(string a)
	{
		var temp = int.Parse(a);
		currentNumber /= temp;
	}
	private static void MultiplyByA(string a)
	{
		var temp = int.Parse(a);
		currentNumber *= temp;
	}

	private static void AddNumber(string a)
	{
		if (currentNumber == 0)
		{
			currentNumber = int.Parse(a);
		}
		else
		{
			var temp = currentNumber.ToString();
			temp += a;
			currentNumber = int.Parse(temp);
		}
	}

}