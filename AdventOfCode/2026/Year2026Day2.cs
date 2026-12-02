using AdventOfCode.Utility;

namespace AdventOfCode._2026;

public class Year2026Day2 : IDay
{
	public Task<string> RunSolution1Async(IList<string> input)
	{
		var colors = input.First().ToList();
		
		var currentColor = 'r';
		var distance = 0;
		foreach (var color in colors)
		{
			distance += GetDistance(currentColor, color);
			currentColor = color;
		}

		return Task.FromResult(distance.ToString());
	}

	public Task<string> RunSolution2Async(IList<string> input)
	{
		var colorsGrouped = input.First().ToList().GroupBy(c => c)
			.ToDictionary(g => g.Key, g => g.Count());
		var colors = new List<char>();
		foreach (var color in "rvbgyo")
		{
			if (!colorsGrouped.TryGetValue(color, out var value)) continue;
			colors.AddRange(Enumerable.Repeat(color, value));
		}

		// Part 1 again
		var currentColor = 'r';
		var distance = 0;
		foreach (var color in colors)
		{
			distance += GetDistance(currentColor, color);
			currentColor = color;
		}

		return Task.FromResult(distance.ToString());
	}
	
	public int GetDistance(char color1, char color2)
	{
		var colorString = "roygbvroygbv";
		var index1 = colorString.IndexOf(color1);
		var index2 = colorString.IndexOf(color2);
		if (index2 <= index1)
		{
			index2 += 6;
		}

		return index2 - index1;
	}
}