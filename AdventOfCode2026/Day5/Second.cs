
public class Second
{
	public Dictionary<string, int> cache = new Dictionary<string, int>();
	public HashSet<int> loopedNumber = new HashSet<int>();
	public string[] allInstructions;

	public void Run()
	{
		var lines = File.ReadAllLines("dayInput5.txt");
		allInstructions = lines[0].Split(" ");
		RunInstructionsRecursive();
		Console.WriteLine(loopedNumber.Aggregate((x, y) => x+y));
	}

	public void RunInstructionsRecursive(int number = 0)
	{
		if (loopedNumber.Contains(number))
		{
			return;
		}
		List<int> newNumbers = new List<int>();
		foreach (var instruction in allInstructions)
		{
			var result = RunInstruction(number, instruction);
			if (result.ToString().Length < 5) {
				newNumbers.Add(RunInstruction(number, instruction));
			}
		}
		loopedNumber.Add(number);
		foreach (var num in newNumbers)
		{
			RunInstructionsRecursive(num);
		}
	}

	public int RunInstruction(int number, string instruction)
	{
		int result = 0;
		if (cache.TryGetValue(number + instruction, out int newValue))
		{
			result = newValue;
		}
		else
		{
			int oldNumber = number;
			if (instruction == "[oct]")
			{
				result = Oct(number);
			}
			else if (instruction == "[bksp]")
			{
				result = Bksp(number);
			}
			else if (instruction.Contains("->"))
			{
				var temp = instruction.TrimEnd(']').TrimStart('[');
				var ab = temp.Split("->");
				result = AToB(number, ab[0], ab[1]);
			}
			else if (instruction.Contains("/"))
			{
				var temp = instruction.TrimEnd(']').TrimStart('[').TrimStart('/');
				var a = temp;
				result = DivideByA(number, a);
			}
			else if (instruction.Contains("*"))
			{
				var temp = instruction.TrimEnd(']').TrimStart('[').TrimStart('*');
				var a = temp;
				result = MultiplyByA(number,a);
			}
			else
			{
				var a = instruction.TrimEnd(']').TrimStart('[');
				result = AddNumber(number,a);
			}
			cache.Add(oldNumber + instruction, result);
		}
		return result;
	}

	private int Oct(int number)
	{
		string temp = "";
		while (number > 0)
		{
			temp = number % 8 + temp;
			number /= 8;
		}
		return int.Parse(temp == "" ? "0" : temp);
	}

	private int Bksp(int number)
	{
		if (number.ToString().Length == 1)
		{
			return 0;
		}
		else
		{
			var temp = number.ToString();
			temp = temp.Remove(temp.Length - 1);
			return int.Parse(temp);
		}
	}

	private int AToB(int number, string a, string b)
	{
		var temp = number.ToString();
		temp = temp.Replace(a, b);
		return int.Parse(temp);
	}

	private int DivideByA(int number, string a)
	{
		var temp = int.Parse(a);
		number /= temp;
		return number;
	}
	private int MultiplyByA(int number, string a)
	{
		var temp = int.Parse(a);
		number *= temp;
		return number;
	}

	private int AddNumber(int number, string a)
	{
		if (number == 0)
		{
			number = int.Parse(a);
		}
		else
		{
			var temp = number.ToString();
			temp += a;
			number = int.Parse(temp);
		}
		return number;
	}

}
