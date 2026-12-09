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
				if (!places[words[0]].relatedWithFrom.Any(x => x.Item1 == places[words[4]]))
				{
					places[words[0]].relatedWithFrom.Add((places[words[4]],line));
				}
				if (!places[words[4]].relatedWithFrom.Any(x => x.Item1 == places[words[0]]))
				{
					places[words[4]].relatedWithFrom.Add((places[words[0]],line));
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
			}
		}

		while (places["B"].Position == null) {
			bool found = false;
			foreach (var line in lines)
			{
				var words = line.Split(' ');
				if (IsAt(line) && places[words[0]].Position == null)
				{
					var xandy = words[3].Split(",");
					places[words[0]].SetPosition(new Vector2(int.Parse(xandy[0]), int.Parse(xandy[1])));
					found = true;
				}

				else if (IsFrom(line))
				{
					var xandy = words[2].Split(",");
					if (places[words[0]].Position == null && places[words[4]].Position != null)
					{
						places[words[0]].SetPosition(places[words[4]].Position.Value + new Vector2(int.Parse(xandy[0]), int.Parse(xandy[1])));
						found = true;
					}
					if (places[words[4]].Position == null && places[words[0]].Position != null)
					{
						places[words[4]].SetPosition(places[words[0]].Position.Value - new Vector2(int.Parse(xandy[0]), int.Parse(xandy[1])));
						found = true;
					}

				}
				else if (IsBetween(line))
				{
					if (places[words[0]].Position == null && places[words[3]].Position != null && places[words[5]].Position != null)
					{
						places[words[0]].SetPosition((places[words[3]].Position.Value + places[words[5]].Position.Value) / 2);
						found = true;
					}
					if (places[words[3]].Position == null && places[words[0]].Position != null && places[words[5]].Position != null)
					{
						places[words[3]].SetPosition((2 * places[words[0]].Position.Value) - places[words[5]].Position.Value);
						found = true;
					}
					if (places[words[5]].Position == null && places[words[0]].Position != null && places[words[3]].Position != null)
					{
						places[words[5]].SetPosition((2 * places[words[0]].Position.Value) - places[words[3]].Position.Value);
						found = true;
					}


					if (!found) {
						if (places[words[0]].Position != null && places[words[3]].Position == null && places[words[5]].Position == null)
						{
							//var result = loopRelated(places[words[3]], places[words[5]]);
							if (places[words[3]].relatedWithFrom.Any(x => x.Item1 == places[words[5]]))
							{
								var text = places[words[3]].relatedWithFrom.First(x => x.Item1 == places[words[5]]).Item2;
								var w = text.Split(" ");

								var xandy = w[2].Split(",");
								Vector2 word3Minusword5 = new Vector2(int.Parse(xandy[0]), int.Parse(xandy[1]));
								if (w[0] == words[5])
								{
									word3Minusword5 = -word3Minusword5;
								}
								places[words[5]].SetPosition((2 * places[words[0]].Position.Value - word3Minusword5) / 2);
								// kan lösa ut den andra.. men skit samma tas i nästa loop

							}
						}

						if (places[words[0]].Position == null && places[words[3]].Position != null && places[words[5]].Position == null)
						{
							//var result = loopRelated(places[words[0]], places[words[5]]);
							if (places[words[0]].relatedWithFrom.Any(x => x.Item1 == places[words[5]]))
							{
								var text = places[words[3]].relatedWithFrom.First(x => x.Item1 == places[words[5]]).Item2;
								var w = text.Split(" ");

								var xandy = w[2].Split(",");
								Vector2 word3Minusword5 = new Vector2(int.Parse(xandy[0]), int.Parse(xandy[1]));
								if (w[0] == words[5])
								{
									word3Minusword5 = -word3Minusword5;
								}
								places[words[5]].SetPosition((2 * places[words[0]].Position.Value - word3Minusword5) / 2);
							}
						}

						if (places[words[0]].Position == null && places[words[3]].Position == null && places[words[5]].Position != null)
						{
							//var result = loopRelated(places[words[0]], places[words[3]]);
							if (places[words[0]].relatedWithFrom.Any(x => x.Item1 == places[words[3]]))
							{
								var text = places[words[3]].relatedWithFrom.First(x => x.Item1 == places[words[5]]).Item2;
								var w = text.Split(" ");

								var xandy = w[2].Split(",");
								Vector2 word3Minusword5 = new Vector2(int.Parse(xandy[0]), int.Parse(xandy[1]));
								if (w[0] == words[5])
								{
									word3Minusword5 = -word3Minusword5;
								}
								places[words[5]].SetPosition((2 * places[words[0]].Position.Value - word3Minusword5) / 2);
							}
						}
					}


				}
			}

			var test = places.Where(x => x.Value.Position != null).Count();
		}

		Console.WriteLine(places["B"].Position);
	}



	private bool loopRelated(Place place, Place endPlace)
	{
		Queue<Place> queue = new Queue<Place>();
		List<Place> visited = new List<Place>();
		queue.Enqueue(place);
		while (queue.Count > 0)
		{
			var currentPlace = queue.Dequeue();

			foreach (var t in currentPlace.relatedWithFrom)
			{
				var pl = t.Item1;
				if (!visited.Contains(pl) && !queue.Contains(pl))
				{
					queue.Enqueue(pl);
				}
			}
			visited.Add(currentPlace);
			if (currentPlace == endPlace)
			{
				Console.WriteLine("MAYBE A GOOD START ----> " + currentPlace.Name);
				return true;
			}
		}
		return false;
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
	}

	public bool IsAt = false;

	public List<(Place,string)> relatedWithFrom = new List<(Place, string)>();

}