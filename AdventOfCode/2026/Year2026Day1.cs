using AdventOfCode.Utility;

namespace AdventOfCode._2026;

public class Year2026Day1 : IDay
{
	public Task<string> RunSolution1Async(IList<string> input)
	{
		input = input.Take(input.Count - 1).ToList();
		var numbersGrouped = input
			.Select(int.Parse)
			.GroupBy(n => n)
			.ToDictionary(g => g.Key, g => g.Count())
			.OrderByDescending(kv => kv.Value);
		var result = numbersGrouped
			.Take(3)
			.Select(kv => kv.Key)
			.Aggregate(1, (x, y) => x * y);

		return Task.FromResult(result.ToString());
	}

	public Task<string> RunSolution2Async(IList<string> input)
	{
		input = input.Take(input.Count - 1).ToList();
		var numbersGrouped = input
			.Select(int.Parse)
			.GroupBy(n => n)
			.ToDictionary(g => g.Key, g => g.Count())
			.OrderBy(kv => kv.Value);
		var result = numbersGrouped
			.Take(3)
			.Select(kv => kv.Key)
			.Aggregate(1, (x, y) => x * y);

		return Task.FromResult(result.ToString());
	}
}