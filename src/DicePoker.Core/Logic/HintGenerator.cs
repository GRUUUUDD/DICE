using DicePoker.Core.Models;

namespace DicePoker.Core.Logic;

public static class HintGenerator
{
	public static string SuggestKeepMask(int[] dice)
	{
		var counts = dice.GroupBy(v => v).OrderByDescending(g => g.Count()).ThenByDescending(g => g.Key).ToArray();
		var bestVal = counts[0].Key;

		// Оставляем самую частую кость
		return string.Concat(dice.Select(v => v == bestVal ? "1" : "0"));
	}
}
