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

	public Task<string> RunSolution2Async(IList<string> input)
	{
		input = input.Take(input.Count - 1).ToList();

		var squares = new HashSet<string>();
		HashSet<(int x, int y)> trees = GetTreeMap(input);
		foreach (var treeA in trees)
		{
			var possibleSquares = trees
				.Where(t => t != treeA)
				.ToList();

			foreach (var pSquare in possibleSquares)
			{
				(int x, int y) offset = (pSquare.x - treeA.x, pSquare.y - treeA.y);
				(int x, int y) pointC = (pSquare.x + offset.y, pSquare.y - offset.x);
				
				(int x, int y) offset2 = (pointC.x - pSquare.x, pointC.y - pSquare.y);
				(int x, int y) pointD = (pointC.x + offset2.y, pointC.y - offset2.x);
				if (trees.Contains(pointC) && trees.Contains(pointD))
				{
					var hashSet = new List<(int x, int y)> { treeA, pSquare, pointC, pointD };
					var treeNodes = hashSet.OrderBy(t => t.x).ThenBy(t => t.y);
					var tree = string.Join(";", treeNodes.Select(t => $"{t.x},{t.y}"));
					squares.Add(tree);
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
}