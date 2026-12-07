
using System.Linq;
using System.Numerics;

public class Second
{
	public int currentNumber = 0;

	public Dictionary<int, NodeTheSecond> allNodes = new Dictionary<int, NodeTheSecond>();


	public void Run()
	{
		bool isFlipped = false;
		int i = 0;
		while (true) {
			var lines = File.ReadAllLines("dayInput6.txt");


			foreach (var line in lines)
			{
				var connected = line.Split('-');
				int left = int.Parse(connected[0]);
				var neighbors = connected[1].Split(',');
				NodeTheSecond n;
				if (allNodes.TryGetValue(left, out NodeTheSecond node))
				{
					n = node;
				}
				else
				{
					var newNode = new NodeTheSecond() { Id = left };
					allNodes.Add(left, newNode);
					n = newNode;
				}
				foreach (var neighbor in neighbors)
				{
					NodeTheSecond n2;
					if (allNodes.TryGetValue(int.Parse(neighbor), out NodeTheSecond node2))
					{
						n2 = node2;
					}
					else
					{
						var newNode = new NodeTheSecond() { Id = int.Parse(neighbor) };
						allNodes.Add(int.Parse(neighbor), newNode);
						n2 = newNode;
					}
					n.AddNeighbor(n2);
				}

			}


			int start = 0;
			bool firstTime = true;
			while (allNodes.Where(x => x.Value.neighbors.Count() > 0).Count() > 1)
			{
				var border = allNodes.Where(x => x.Value.neighbors.Count < 4 && x.Value.neighbors.Count > 0).Select(x => x.Value).ToList();
				HashSet<int> visited = new HashSet<int>();
				int width = start;
				int height = start;
				NodeTheSecond currentNode;
				if (firstTime)
				{
					currentNode = allNodes.Where(x => x.Value.neighbors.Count == 2).ElementAt(i).Value;
				}
				else
				{
					currentNode = allNodes.First(x => x.Value.neighbors.Count == 2 && x.Value.connections.Intersect(allNodes.First(x => x.Value.X == width-1 && x.Value.Y == height-1).Value.connections).Count() == 2).Value;
				}
				currentNode.X = width;
				currentNode.Y = height;
				visited.Add(currentNode.Id);
				var cornerIds = allNodes.Where(x => x.Value.neighbors.Count == 2).Select(x => x.Key).ToList();
				bool once = true;
				while (true)
				{
					if (visited.Intersect(cornerIds).Count() == 1)
					{
						width++;
					}
					if (visited.Intersect(cornerIds).Count() == 2)
					{
						height++;
					}
					if (visited.Intersect(cornerIds).Count() == 3)
					{
						width--;
					}
					if (visited.Intersect(cornerIds).Count() == 4)
					{
						height--;
					}

					if (once && !firstTime) {
						if (isFlipped)
						{
							currentNode = currentNode.neighbors.FirstOrDefault(x => !visited.Contains(x.Id) && border.Contains(x) && x.connections.Contains(allNodes.First(x => x.Value.X == width && x.Value.Y == height - 1).Value));
						}
						else
						{
							currentNode = currentNode.neighbors.LastOrDefault(x => !visited.Contains(x.Id) && border.Contains(x) && x.connections.Contains(allNodes.First(x => x.Value.X == width && x.Value.Y == height - 1).Value));
						}
						once = false;
					}
					else
					{
						if (isFlipped)
						{
							currentNode = currentNode.neighbors.FirstOrDefault(x => !visited.Contains(x.Id) && border.Contains(x));
						}
						else
						{
							currentNode = currentNode.neighbors.LastOrDefault(x => !visited.Contains(x.Id) && border.Contains(x));
						}
					}
					if (currentNode == null)
					{
						break;
					}
					currentNode.X = width;
					currentNode.Y = height;
					visited.Add(currentNode.Id);

				}

				var borderNodes = allNodes.Where(x => x.Value.neighbors.Count < 4 && x.Value.neighbors.Count > 0).ToList();

				foreach (var neighbor in borderNodes)
				{
					neighbor.Value.RemoveNode();
				}
				start++;
				firstTime = false;
			}
			var id1 = allNodes.First(x => x.Key == 1).Value;
			var id2 = allNodes.First(x => x.Key == 2).Value;
			var id3 = allNodes.First(x => x.Key == 3).Value;

			Vector2 dif12 = new Vector2(id1.X, id1.Y) - new Vector2(id2.X, id2.Y);
			Vector2 dif23 = new Vector2(id2.X, id2.Y) - new Vector2(id3.X, id3.Y);

			Vector2 difRes12 = new Vector2(47, 30) - new Vector2(29, 59);
			Vector2 difRes23 = new Vector2(29, 59) - new Vector2(56, 35);

			int offsetx = 47 - id1.X;
			int offsety = 30 - id1.Y;

			if (dif12 == difRes12 && dif23 == difRes23)
			{
				var test = allNodes.First(x => x.Key == 2026);
				Console.WriteLine((test.Value.X+ offsetx) +","+ (test.Value.Y + offsety));
				return;
			}

			i++;
			if (i == 4)
			{
				i = 0;
				isFlipped = !isFlipped;
			}
		}
	}


	public class NodeTheSecond()
	{
		public int Id;

		public int X = -1;
		public int Y = -1;
		public List<NodeTheSecond> neighbors = new List<NodeTheSecond>();
		public List<NodeTheSecond> connections = new List<NodeTheSecond>();

		public void AddNeighbor(NodeTheSecond neighbor)
		{
			neighbors.Add(neighbor);
			neighbor.neighbors.Add(this);
			connections.Add(neighbor);
			neighbor.connections.Add(this);
		}

		public void RemoveNode()
		{
			foreach (var neighbor in neighbors)
			{
				neighbor.neighbors.Remove(this);
			}
			neighbors.Clear();
		}
	}
}
