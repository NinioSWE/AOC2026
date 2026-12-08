using System.Numerics;

public class Second
{
	Dictionary<string, List<string>> nameToLine = new Dictionary<string, List<string>>();
	Dictionary<string, Place> places = new Dictionary<string, Place>();
	public void Run()
	{
		var lines = File.ReadAllLines("dayInput7.txt");
		foreach (var line in lines)
		{
			var words = line.Split(' ');

			if (IsAt(line))
			{
				if (!places.ContainsKey(words[0]))
				{
					var p = new Place(words[0]);
					p.IsAt = true;
					places.Add(words[0], p);
				}
				else
				{
					places[words[0]].IsAt = true;
				}
			}
			if (IsFrom(line))
			{
				if (!places.ContainsKey(words[0]))
				{
					places.Add(words[0], new Place(words[0]));
				}
				if (!places.ContainsKey(words[4]))
				{
					places.Add(words[4], new Place(words[4]));
				}
				if (!places[words[0]].relatedPlaces.Contains(places[words[4]]))
				{
					places[words[0]].relatedPlaces.Add(places[words[4]]);
				}
				if (!places[words[4]].relatedPlaces.Contains(places[words[0]]))
				{
					places[words[4]].relatedPlaces.Add(places[words[0]]);
				}
			}
			if (IsBetween(line))
			{
				if (!places.ContainsKey(words[0]))
				{
					places.Add(words[0], new Place(words[0]));
				}
				if (!places.ContainsKey(words[3]))
				{
					places.Add(words[3], new Place(words[3]));
				}
				if (!places.ContainsKey(words[5]))
				{
					places.Add(words[5], new Place(words[5]));
				}
				if (!places[words[0]].relatedPlaces.Contains(places[words[3]]))
				{
					places[words[0]].relatedPlaces.Add(places[words[3]]);
				}
				if (!places[words[0]].relatedPlaces.Contains(places[words[5]]))
				{
					places[words[0]].relatedPlaces.Add(places[words[5]]);
				}

				if (!places[words[3]].relatedPlaces.Contains(places[words[0]]))
				{
					places[words[3]].relatedPlaces.Add(places[words[0]]);
				}
				if (!places[words[3]].relatedPlaces.Contains(places[words[5]]))
				{
					places[words[3]].relatedPlaces.Add(places[words[5]]);
				}

				if (!places[words[5]].relatedPlaces.Contains(places[words[0]]))
				{
					places[words[5]].relatedPlaces.Add(places[words[0]]);
				}
				if (!places[words[5]].relatedPlaces.Contains(places[words[3]]))
				{
					places[words[5]].relatedPlaces.Add(places[words[3]]);
				}
			}
		}

		Queue<Place> queue = new Queue<Place>();
		List<Place> visited = new List<Place>();
		queue.Enqueue(places["X"]);
		while (queue.Count > 0)
		{
			var currentPlace = queue.Dequeue();

			foreach (var pl in currentPlace.relatedPlaces)
			{
				if (!visited.Contains(pl) && !queue.Contains(pl))
				{
					queue.Enqueue(pl);
				}
			}
			visited.Add(currentPlace);
			if (currentPlace.IsAt)
			{
				Console.WriteLine("MAYBE A GOOD START ----> " + currentPlace.Name);
			}
			else
			{
				Console.WriteLine(currentPlace.Name);
			}
		}

		while (places["X"].Position == null) {
			foreach (var line in lines)
			{
				var words = line.Split(' ');
				if (IsAt(line) && places[words[0]].Position == null)
				{
					var xandy = words[3].Split(",");
					places[words[0]].SetPosition(new Vector2(int.Parse(xandy[0]), int.Parse(xandy[1])));
				}

				else if (IsFrom(line))
				{
					var xandy = words[2].Split(",");
					if (places[words[0]].Position == null && places[words[4]].Position != null)
					{
						places[words[0]].SetPosition(places[words[4]].Position.Value + new Vector2(int.Parse(xandy[0]), int.Parse(xandy[1])));
					}
					if (places[words[4]].Position == null && places[words[0]].Position != null)
					{
						places[words[4]].SetPosition(places[words[0]].Position.Value - new Vector2(int.Parse(xandy[0]), int.Parse(xandy[1])));
					}
				}
				else if (IsBetween(line))
				{
					if (places[words[0]].Position == null && places[words[3]].Position != null && places[words[5]].Position != null)
					{
						places[words[0]].SetPosition((places[words[3]].Position.Value + places[words[5]].Position.Value) / 2);
					}
					if (places[words[3]].Position == null && places[words[0]].Position != null && places[words[5]].Position != null)
					{
						places[words[3]].SetPosition((2 * places[words[0]].Position.Value) - places[words[5]].Position.Value);
					}
					if (places[words[5]].Position == null && places[words[0]].Position != null && places[words[3]].Position != null)
					{
						places[words[5]].SetPosition((2 * places[words[0]].Position.Value) - places[words[3]].Position.Value);
					}
				}
			}
			var test = visited.Where(x => x.Position.HasValue).ToList();
		}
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

	
}
public class Place
{
	public Place(string name) { Name = name; }
	public string Name = null;

	public Vector2? Position = null;

	public void SetPosition(Vector2 pos)
	{
		Position = pos;
		Console.WriteLine("Related to " + Name);
		foreach (var related in relatedPlaces) {
			Console.WriteLine(related.Name);
		}
		Console.WriteLine("-----------------------");
	}

	public bool IsAt = false;

	public List<Place> relatedPlaces = new List<Place>();

}