using AdventOfCode.Utility;

namespace AdventOfCode._2026;

public class Year2026Day3 : IDay
{
	public Task<string> RunSolution1Async(IList<string> input)
	{
		input = input.Take(input.Count - 1).ToList();

		var squares = new HashSet<string>();
		HashSet<(int x, int y)> trees = GetTreeMap(input);
		foreach (var treeA in trees)
		{
			var possibleSquares = trees
				.Where(t => t != treeA)
				.Where(t => t.y == treeA.y)
				.Where(t => t.x > treeA.x)
				.ToList();

			foreach (var pSquare in possibleSquares)
			{
				var distance = pSquare.x - treeA.x;
				if (trees.Contains((treeA.x, treeA.y + distance))
						&& trees.Contains((treeA.x + distance, treeA.y + distance)))
				{
					squares.Add($"{treeA.x},{treeA.y},{treeA.x + distance},{treeA.y + distance}");
				}
			}
		}

		return Task.FromResult(squares.Count.ToString());
	}

	private static HashSet<(int x, int y)> GetTreeMap(IList<string> input)
	{
		HashSet<(int x, int y)> trees = new();
		foreach ((int y, string item) in input.Index())
		{
			foreach ((int x, char letter) in item.Index())
			{
				if (letter == '#') trees.Add((x, y));
			}
		}

		return trees;
	}

	public Task<string> RunSolution2Async(IList<string> input)
	{
		return Task.FromResult("");
	}
}