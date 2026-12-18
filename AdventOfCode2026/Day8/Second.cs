using System.Text;

public class Second
{
	public Dictionary<long, Node> needToHave = new Dictionary<long, Node>();
	public Queue<long> queue = new Queue<long>();

	public void Run()
	{
		var lines = File.ReadAllLines("dayInput8.txt");

		var seed = lines[0].Split(' ')[1];
		long start = long.Parse(lines[1].Split(' ')[2]);
		long length = long.Parse(lines[2].Split(' ')[2]);


		long end = start + length;




		long lastStep = HowManyReversed(end-1, seed.Length);
		long firstStep = HowManyReversed(start, seed.Length);


		for (long i = firstStep; i <= lastStep; i++)
		{
			if (!needToHave.ContainsKey(i))
			{
				var node = new Node();
				node.start = i;
				node.reverseStart = HowMany(i-1, seed.Length);
				needToHave.Add(i, node);
				queue.Enqueue(i);
			}
		}

		while (queue.Count > 0)
		{
			long step = queue.Dequeue();
			long startPos = needToHave[step].start.Value;
			long endPos = needToHave[step].start.Value + needToHave[step].start.Value;

			lastStep = HowManyReversed(endPos-1, seed.Length);
			firstStep = HowManyReversed(startPos, seed.Length);

			for (long i = firstStep; i <= lastStep; i++)
			{
				needToHave[step].childSteps.Add(i);
				if (!needToHave.ContainsKey(i) && i >= 1) {
					var node = new Node();
					node.start = i;
					node.reverseStart = HowMany(i-1, seed.Length);
					needToHave.Add(i, node);
					queue.Enqueue(i);
				}
			}

		}

		var ordered = needToHave.OrderBy(x => x.Key);
		foreach (var o in ordered)
		{
			var childSteps = o.Value.childSteps.ToList();
			StringBuilder sb = new StringBuilder();
			foreach (var child in childSteps)
			{
				if (child == 0)
				{

					if (o.Value.start.Value - 1 + o.Value.start.Value <= seed.Length)
					{
						sb.Append(seed.Substring((int)o.Value.start.Value - 1, (int)o.Value.start.Value));
					}
					else
					{
						sb.Append(seed.Substring((int)o.Value.start.Value - 1));
					}
				}
				else
				{
					long from = (o.Value.start.Value-1) + sb.Length;
					long length4 = o.Value.start.Value - sb.Length;
					long from2 = needToHave[child].reverseStart.Value;
					long length5 = needToHave[child].start.Value;

					if (length4 != 0) {
						if (from <= from2 && length4 >= length5)
						{
							sb.Append(needToHave[child].reverseText);
						}
						else if (from <= from2 && length4 < length5)
						{
							sb.Append(needToHave[child].reverseText.ToString().Substring(0, (int)length4));
						}
						else if (from2 < from && length5 <= length4) {
							if (length5 - (from - from2) > 0) {
								sb.Append(needToHave[child].reverseText.ToString().Substring((int)(from - from2), (int)(length5 - (from - from2))));
							}
						}
						else if (from2 < from && length5 > length4)
						{
							if ((length4 - (from - from2)) > 0) {
								sb.Append(needToHave[child].reverseText.ToString().Substring((int)(from - from2), (int)(length4 - (from - from2))));
							}
						}
					}
				}
			}
			o.Value.normalText = sb;
			o.Value.reverseText = new StringBuilder(Reverse(sb.ToString()));
		}



		long lastStep2 = HowManyReversed(end - 1,seed.Length);
		long firstStep2 = HowManyReversed(start, seed.Length);

		StringBuilder result = new StringBuilder();
		for (long i = firstStep2; i <= lastStep2; i++)
		{
			if (needToHave.ContainsKey(i))
			{
				var node = needToHave[i];
				long st = start - node.reverseStart.Value -1;
				long begin = Max(0,st);

				long st2 = length - result.Length;
				long len = Min(st2, node.start.Value - begin);
				result.Append(node.reverseText.ToString().Substring((int)begin, (int)len));
			}
		}

		Console.WriteLine(result);
	}

	private long Max(long a, long b)
	{
		if (a > b)
		{
			return a;
		}
		else
		{ 
			return b; 
		}
	}

	private long Min(long a, long b)
	{
		if (a < b)
		{
			return a;
		}
		else
		{
			return b;
		}
	}


	private long HowMany(long step, int seedLength)
	{
		int sum = seedLength;
			var total = (step / 2.0) * (step + 1.0) + sum;

		return (long)total;
	}

	private long HowManyReversed(long total, int seedLength)
	{
		int sum = seedLength;
		var temp = -0.5 + Math.Sqrt(0.25 - (2 * sum) + (2 * total));
		return (long)Math.Ceiling(temp);
	}

	private string Reverse(string text)
	{
		StringBuilder sb = new StringBuilder();
		for (int i = text.Length - 1; i >= 0; i--)
		{
			sb.Append(text[i]);
		}
		return sb.ToString();
	}
}
public class Node
{
	public long? start;
	public long? reverseStart;
	public StringBuilder reverseText = new StringBuilder();
	public StringBuilder normalText = new StringBuilder();
	public List<long> childSteps = new List<long>();
}