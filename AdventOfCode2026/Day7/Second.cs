using System.Numerics;

public class Second
{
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
					places[words[0]].related.Add(([places[words[4]]], line));
				}
				if (!places[words[4]].relatedWithFrom.Any(x => x.Item1 == places[words[0]]))
				{
					places[words[4]].relatedWithFrom.Add((places[words[0]],line));
					places[words[4]].related.Add(([places[words[0]]], line));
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

				if (!places[words[0]].relatedWithBetween.Any(x => x.Item1.Contains(places[words[3]]) && x.Item1.Contains(places[words[5]])))
				{
					places[words[0]].relatedWithBetween.Add(([places[words[3]], places[words[5]]], line));
					places[words[0]].related.Add(([places[words[3]], places[words[5]]], line));
				}

				if (!places[words[3]].relatedWithBetween.Any(x => x.Item1.Contains(places[words[0]]) && x.Item1.Contains(places[words[5]])))
				{
					places[words[3]].relatedWithBetween.Add(([places[words[0]], places[words[5]]], line));
					places[words[3]].related.Add(([places[words[0]], places[words[5]]], line));
				}

				if (!places[words[5]].relatedWithBetween.Any(x => x.Item1.Contains(places[words[3]]) && x.Item1.Contains(places[words[0]])))
				{
					places[words[5]].relatedWithBetween.Add(([places[words[3]], places[words[0]]], line));
					places[words[5]].related.Add(([places[words[3]], places[words[0]]], line));
				}

			}
		}

		while (places["X"].Position == null) {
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
						if (places[words[0]].Position != null && places[words[3]].Position == null && places[words[5]].Position == null
							&& places[words[3]].relatedWithFrom.Any(x => x.Item1 == places[words[5]])
							)
						{
							var t = 0;
						}

						if (places[words[0]].Position == null && places[words[3]].Position != null && places[words[5]].Position == null
							&& places[words[0]].relatedWithFrom.Any(x => x.Item1 == places[words[5]]))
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

						if (places[words[0]].Position == null && places[words[3]].Position == null && places[words[5]].Position != null
							&& places[words[0]].relatedWithFrom.Any(x => x.Item1 == places[words[3]]))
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

						if (places[words[0]].Position != null && places[words[3]].Position == null && places[words[5]].Position == null
							&& places[words[3]].relatedWithBetween.Any(x => x.Item1.Contains(places[words[5]]) && !x.Item1.Contains(places[words[0]])))
						{
							var otherLine = places[words[3]].relatedWithBetween.First(x => x.Item1.Contains(places[words[5]]) && !x.Item1.Contains(places[words[0]])).Item2;
							var splits = otherLine.Split(" ");
							if (places[splits[0]].Position == null && ((words[3] == splits[3] && words[5] == splits[5]) || (words[3] == splits[5] && words[5] == splits[3])))
							{
								places[splits[0]].Position = places[words[0]].Position;
							}
						}
							



			/*
			List<Place> temp = new List<Place>() { places[words[0]] };
			foreach (var m in places[words[0]].related)
			{
				temp.AddRange(m.Item1);
			}
			var solved = temp.Distinct().Where(x => x.Position != null).Count();
			var unik = temp.Distinct().Count();
			var unsolved = temp.Distinct().Where(x => x.Position == null).Count();
			if (solved + 1 >= unik && unsolved <= places[words[0]].related.Count() && unsolved > 0)
			{
				var wtf = 0;
			}

			List<Place> temp2 = new List<Place>() { places[words[3]] };
			foreach (var m in places[words[3]].related)
			{
				temp2.AddRange(m.Item1);
			}
			var solved2 = temp2.Distinct().Where(x => x.Position != null).Count();
			var unik2 = temp2.Distinct().Count();
			var unsolved2 = temp2.Distinct().Where(x => x.Position == null).Count();
			if (solved2 + 1 >= unik2 && unsolved2 <= places[words[3]].related.Count() && unsolved2 > 0)
			{
				var wtf = 0;
			}

			List<Place> temp3 = new List<Place>() { places[words[5]] };
			foreach (var m in places[words[5]].related)
			{
				temp3.AddRange(m.Item1);
			}
			var solved3 = temp3.Distinct().Where(x => x.Position != null).Count();
			var unik3 = temp3.Distinct().Count();
			var unsolved3 = temp3.Distinct().Where(x => x.Position == null).Count();
			if (solved3 + 1 >= unik3 && unsolved3 <= places[words[5]].related.Count() && unsolved3 > 0)
			{
				var wtf = 0;
			}
			*/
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
	public List<(List<Place>, string)> relatedWithBetween = new List<(List<Place>, string)>();
	public List<(List<Place>, string)> related = new List<(List<Place>, string)>();
}