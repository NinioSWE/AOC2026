using System.Numerics;

public class Second
{
	Dictionary<string, List<string>> nameToLine = new Dictionary<string, List<string>>();
	Dictionary<string, Instruction> instructions = new Dictionary<string, Instruction>();
	public void Run()
	{
		var lines = File.ReadAllLines("dayInput7.txt");
		foreach (var line in lines)
		{
			var words = line.Split(' ');
			var name = words[0];


			if (nameToLine.ContainsKey(name))
			{
				nameToLine[name].Add(line);
			}
			else
			{
				nameToLine.Add(name, new List<string>() { line });
			}

		}
		var test = ParseLine(nameToLine["X"]).GetPosition();
		Console.WriteLine(test.Value.X + "," + test.Value.Y);


	}


	private bool IsAt(string text)
	{
		var words = text.Split(" ");
		return words[2] == "at";
	}
	private bool IsFrom(string text)
	{
		var words = text.Split(" ");
		return words[3] == "from";
	}
	private bool IsBetween(string text)
	{
		var words = text.Split(" ");
		return words[2] == "between";
	}

	private Instruction ParseLine(List<string> lines)
	{
		Instruction instruction = null;
		foreach (var line in lines)
		{
			var words = line.Split(" ");
			if (instructions.TryGetValue(words[0], out Instruction ins))
			{
				instruction = ins;

				if(SetProperties(line, words, instruction))
				{
					break;
				}
			}
			else
			{
				instruction = new Instruction(words[0]);
				instructions.Add(words[0], instruction);
				if (SetProperties(line, words, instruction))
				{
					break;
				}
			}
		}
		return instruction;
	}

	private bool SetProperties(string line, string[] words, Instruction instruction)
	{
		if (IsBetween(line) && nameToLine.ContainsKey(words[3]) && nameToLine.ContainsKey(words[5]))
		{
			instruction.Between1 = ParseLine(nameToLine[words[3]]);
			instruction.Between2 = ParseLine(nameToLine[words[5]]);
			if (instruction.Between1.GetPosition() != null && instruction.Between2.GetPosition() != null)
			{
				return true;
			}
		}
		else if (IsFrom(line) && nameToLine.ContainsKey(words[4]))
		{
			instruction.From = ParseLine(nameToLine[words[4]]);
			var xandy = words[2].Split(",");
			instruction.Offset = new Vector2(int.Parse(xandy[0]), int.Parse(xandy[1]));
			if (instruction.From.GetPosition() != null)
			{
				return true;
			}
		}
		else if (IsAt(line))
		{
			var xandy = words[3].Split(",");
			instruction.Position = new Vector2(int.Parse(xandy[0]), int.Parse(xandy[1]));
			return true;
		}
		return false;
	}
}

