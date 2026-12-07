using System.Numerics;

public class First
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
		var test = ParseLine(nameToLine["SHOVEL"]).GetPosition();
		Console.WriteLine(test.Value.X +"," + test.Value.Y);

		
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
		foreach (var line in lines)
		{
			var words = line.Split(" ");
			Instruction instruction;
			if (instructions.TryGetValue(words[0], out Instruction ins))
			{
				return ins;
			}
			else
			{
				instruction = new Instruction(words[0]);
				instructions.Add(words[0], instruction);


				if (IsBetween(line))
				{
					instruction.Between1 = ParseLine(nameToLine[words[3]]);
					instruction.Between2 = ParseLine(nameToLine[words[5]]);
				}
				else if (IsFrom(line))
				{
					instruction.From = ParseLine(nameToLine[words[4]]);
					var xandy = words[2].Split(",");
					instruction.Offset = new Vector2(int.Parse(xandy[0]), int.Parse(xandy[1]));
				}
				else if (IsAt(line))
				{
					var xandy = words[3].Split(",");
					instruction.Position = new Vector2(int.Parse(xandy[0]), int.Parse(xandy[1]));
				}
				return instruction;
			}
		}
		return null;
	}
}

public class Instruction
{
	public Instruction(string name) { Name = name; }
	public string Name = null;

	public Vector2? Position = null;

	public Vector2? Offset = null;
	public Instruction From;

	public Instruction Between1;
	public Instruction Between2;

	public Vector2? GetPosition()
	{
		if (Position.HasValue)
		{
			return Position.Value;
		}
		if (Offset.HasValue && From != null && From.GetPosition() != null)
		{
			return From.GetPosition() + Offset.Value;
		}
		if (Between1 != null && Between2 != null && Between1.GetPosition() != null && Between2.GetPosition() != null)
		{
			return (Between1.GetPosition() + Between2.GetPosition()) / 2;
		}
		return null;
	}
}