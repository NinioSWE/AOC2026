
public class First
{
	public int currentNumber = 0;

	public Dictionary<int,Node> allNodes = new Dictionary<int, Node>();


	public void Run()
	{
		var lines = File.ReadAllLines("dayInput6.txt");


		foreach (var line in lines)
		{
			var connected = line.Split('-');
			int left = int.Parse(connected[0]);
			var neighbors = connected[1].Split(',');
			Node n;
			if (allNodes.TryGetValue(left,out Node node))
			{
				n = node;
			}
			else
			{
				var newNode = new Node() { Id = left };
				allNodes.Add(left, newNode);
				n = newNode;
			}
			foreach (var neighbor in neighbors)
			{
				Node n2;
				if (allNodes.TryGetValue(int.Parse(neighbor), out Node node2))
				{
					n2 = node2;
				}
				else
				{
					var newNode = new Node() { Id = int.Parse(neighbor) };
					allNodes.Add(int.Parse(neighbor), newNode);
					n2 = newNode;
				}
				n.AddNeighbor(n2);
			}

		}

		while (allNodes.Count > 1)
		{
			var borderNodes = allNodes.Where(x => x.Value.neighbors.Count < 4).ToList();
			
			foreach (var neighbor in borderNodes)
			{
				neighbor.Value.RemoveNode();
				allNodes.Remove(neighbor.Key);
			}
		}

		Console.WriteLine(allNodes.First().Key);
		
	}

}

public class Node()
{
	public int Id;
	public List<Node> neighbors = new List<Node>();

	public void AddNeighbor(Node neighbor)
	{
		neighbors.Add(neighbor);
		neighbor.neighbors.Add(this);
	}

	public void RemoveNode()
	{
		foreach (var neighbor in neighbors)
		{
			neighbor.neighbors.Remove(this);
		}
	}
}