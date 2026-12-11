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


				var xandy = words[2].Split(",");
				places[words[0]].offsets.Add((places[words[4]], new Vector2(int.Parse(xandy[0]), int.Parse(xandy[1]))));
				places[words[4]].offsets.Add((places[words[0]], -new Vector2(int.Parse(xandy[0]), int.Parse(xandy[1]))));

				if (!places[words[0]].relatedWithFrom.Any(x => x.Item1 == places[words[4]]))
				{
					places[words[0]].relatedWithFrom.Add((places[words[4]], line));
					places[words[0]].related.Add(([places[words[4]]], line));
				}
				if (!places[words[4]].relatedWithFrom.Any(x => x.Item1 == places[words[0]]))
				{
					places[words[4]].relatedWithFrom.Add((places[words[0]], line));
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

		while (places["X"].Position == null)
		{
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


					if (!found)
					{
						if (places[words[0]].Position != null && places[words[3]].Position == null && places[words[5]].Position == null
							&& places[words[3]].relatedWithFrom.Any(x => x.Item1 == places[words[5]])
							)
						{
							throw new NotImplementedException();
						}

						if (places[words[0]].Position == null && places[words[3]].Position != null && places[words[5]].Position == null
							&& places[words[0]].relatedWithFrom.Any(x => x.Item1 == places[words[5]]))
						{
							throw new NotImplementedException();
						}

						if (places[words[0]].Position == null && places[words[3]].Position == null && places[words[5]].Position != null
							&& places[words[0]].relatedWithFrom.Any(x => x.Item1 == places[words[3]]))
						{
							throw new NotImplementedException();
						}

						if (places[words[0]].Position != null && places[words[3]].Position == null && places[words[5]].Position == null
							&& places[words[3]].relatedWithBetween.Any(x => x.Item1.Contains(places[words[5]]) && !x.Item1.Contains(places[words[0]])))
						{
							var te = places[words[3]].relatedWithBetween.First(x => x.Item1.Contains(places[words[5]]) && !x.Item1.Contains(places[words[0]])).Item1.First(x => x != places[words[5]]);
							if (te.Position != null && te.Position != places[words[0]].Position)
							{
								throw new NotImplementedException();
							}
							var otherLine = places[words[3]].relatedWithBetween.First(x => x.Item1.Contains(places[words[5]]) && !x.Item1.Contains(places[words[0]])).Item2;
							var splits = otherLine.Split(" ");
							if (places[splits[0]].Position == null && ((words[3] == splits[3] && words[5] == splits[5]) || (words[3] == splits[5] && words[5] == splits[3])))
							{
								places[splits[0]].Position = places[words[0]].Position;
							}
							if (places[splits[3]].Position == null && words[0] == splits[0] && words[3] != splits[3] && words[5] == splits[5])
							{
								places[splits[3]].Position = places[words[3]].Position;
							}
							if (places[splits[3]].Position == null && words[0] == splits[0] && words[3] == splits[5] && words[5] != splits[3])
							{
								places[splits[3]].Position = places[words[5]].Position;
							}
							if (places[splits[5]].Position == null && words[0] == splits[0] && words[5] == splits[3] && words[3] != splits[5])
							{
								places[splits[5]].Position = places[words[3]].Position;
							}
							if (places[splits[5]].Position == null && words[0] == splits[0] && words[3] == splits[3] && words[5] != splits[5])
							{
								places[splits[5]].Position = places[words[5]].Position;
							}
						}
						if (places[words[0]].Position == null && places[words[3]].Position != null && places[words[5]].Position == null
						   && places[words[0]].relatedWithBetween.Any(x => x.Item1.Contains(places[words[5]]) && !x.Item1.Contains(places[words[3]])))
						{
							var te = places[words[0]].relatedWithBetween.First(x => x.Item1.Contains(places[words[5]]) && !x.Item1.Contains(places[words[3]])).Item1.First(x => x != places[words[5]]);
							if (te.Position != null && te.Position != places[words[3]].Position)
							{
								throw new NotImplementedException();
							}
							var otherLine = places[words[0]].relatedWithBetween.First(x => x.Item1.Contains(places[words[5]]) && !x.Item1.Contains(places[words[3]])).Item2;
							var splits = otherLine.Split(" ");
							if (places[splits[0]].Position == null && ((words[3] == splits[3] && words[5] == splits[5]) || (words[3] == splits[5] && words[5] == splits[3])))
							{
								places[splits[0]].Position = places[words[0]].Position;
							}
							if (places[splits[3]].Position == null && words[0] == splits[0] && words[3] != splits[3] && words[5] == splits[5])
							{
								places[splits[3]].Position = places[words[3]].Position;
							}
							if (places[splits[3]].Position == null && words[0] == splits[0] && words[3] == splits[5] && words[5] != splits[3])
							{
								places[splits[3]].Position = places[words[5]].Position;
							}
							if (places[splits[5]].Position == null && words[0] == splits[0] && words[5] == splits[3] && words[3] != splits[5])
							{
								places[splits[5]].Position = places[words[3]].Position;
							}
							if (places[splits[5]].Position == null && words[0] == splits[0] && words[3] == splits[3] && words[5] != splits[5])
							{
								places[splits[5]].Position = places[words[5]].Position;
							}
						}
						if (places[words[0]].Position == null && places[words[3]].Position == null && places[words[5]].Position != null
							&& places[words[0]].relatedWithBetween.Any(x => x.Item1.Contains(places[words[3]]) && !x.Item1.Contains(places[words[5]])))
						{
							var te = places[words[0]].relatedWithBetween.First(x => x.Item1.Contains(places[words[3]]) && !x.Item1.Contains(places[words[5]])).Item1.First(x => x != places[words[3]]);
							if (te.Position != null && te.Position != places[words[5]].Position)
							{
								throw new NotImplementedException();
							}
							var otherLine = places[words[0]].relatedWithBetween.First(x => x.Item1.Contains(places[words[3]]) && !x.Item1.Contains(places[words[5]])).Item2;
							var splits = otherLine.Split(" ");
							if (places[splits[0]].Position == null && ((words[3] == splits[3] && words[5] == splits[5]) || (words[3] == splits[5] && words[5] == splits[3])))
							{
								places[splits[0]].Position = places[words[0]].Position;
							}
							if (places[splits[3]].Position == null && words[0] == splits[0] && words[3] != splits[3] && words[5] == splits[5])
							{
								places[splits[3]].Position = places[words[3]].Position;
							}
							if (places[splits[3]].Position == null && words[0] == splits[0] && words[3] == splits[5] && words[5] != splits[3])
							{
								places[splits[3]].Position = places[words[5]].Position;
							}
							if (places[splits[5]].Position == null && words[0] == splits[0] && words[5] == splits[3] && words[3] != splits[5])
							{
								places[splits[5]].Position = places[words[3]].Position;
							}
							if (places[splits[5]].Position == null && words[0] == splits[0] && words[3] == splits[3] && words[5] != splits[5])
							{
								places[splits[5]].Position = places[words[5]].Position;
							}
						}

						if (places[words[0]].Position != null && places[words[3]].Position == null && places[words[5]].Position == null)
						{
							var relatedWithFrom = places[words[3]].relatedWithFrom;
							var relatedWithFrom2 = places[words[5]].relatedWithFrom;
							foreach (var rel in relatedWithFrom)
							{
								foreach (var rel2 in relatedWithFrom2)
								{
									if (rel.Item1.relatedWithBetween.Any(x => x.Item1.Contains(rel2.Item1)))
									{
										var connected = rel.Item1.relatedWithBetween.First(x => x.Item1.Contains(rel2.Item1));
										var placeThatWeCanCalculate = connected.Item1.First(x => x != rel.Item1 && x != rel2.Item1);
										var sp = connected.Item2.Split(" ");
										Place[] between = new[] { places[sp[3]], places[sp[5]] };
										if (between.Contains(rel.Item1) && between.Contains(rel2.Item1))
										{
											var t = 0;
											var m1 = places[words[3]].offsets.First(x => x.Item1 == rel.Item1 || x.Item1 == rel2.Item1).Item2;
											var m2 = places[words[5]].offsets.First(x => x.Item1 == rel.Item1 || x.Item1 == rel2.Item1).Item2;
											placeThatWeCanCalculate.Position = places[words[0]].Position - ((m1 + m2) / 2);
										}
									}
								}
							}
						}

					}


				}
			}

			var test = places.Where(x => x.Value.Position != null).Count();
		}

		Console.WriteLine(places["X"].Position.Value.X + "," + places["X"].Position.Value.Y);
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

	public List<(Place, Vector2)> offsets = new List<(Place, Vector2)>();
	public List<(Place, string)> relatedWithFrom = new List<(Place, string)>();
	public List<(List<Place>, string)> relatedWithBetween = new List<(List<Place>, string)>();
	public List<(List<Place>, string)> related = new List<(List<Place>, string)>();
}