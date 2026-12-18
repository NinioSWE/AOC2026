using System.Text;

public class First
{
	public void Run()
	{
		var lines = File.ReadAllLines("dayInput8.txt");

		var seed = lines[0].Split(' ')[1];
		int start = int.Parse(lines[1].Split(' ')[2]);
		int length = int.Parse(lines[2].Split(' ')[2]);

		StringBuilder sb = new StringBuilder();

		sb.Append(seed);
		int i = 0;
		while (sb.Length < start+length)
		{
			var text = sb.ToString().Substring(i, i + 1);
			sb.Append(Reverse(text));
			i++;
		}
		Console.WriteLine(sb.ToString().Substring(start-1, length));

	}

	private string Reverse(string text)
	{
		StringBuilder sb = new StringBuilder();
		for (int i = text.Length -1; i >= 0; i--)
		{
			sb.Append(text[i]);
		}
		return sb.ToString();
	}
}