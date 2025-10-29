using DicePoker.Core.Models;

namespace DicePoker.Core.Logic;

public static class HandEvaluator
{
	public static HandCategory Evaluate(int[] dice)
	{
		Array.Sort(dice);
		var counts = dice.GroupBy(v => v).OrderByDescending(g => g.Count()).ThenByDescending(g => g.Key).ToArray();
		var maxCount = counts[0].Count();

		if (maxCount == 5) return HandCategory.FiveOfAKind;
		if (maxCount == 4) return HandCategory.FourOfAKind;
		if (maxCount == 3 && counts.Length > 1 && counts[1].Count() == 2) return HandCategory.FullHouse;

		// Проверка стрита
		if (IsStraight(dice)) return HandCategory.Straight;

		if (maxCount == 3) return HandCategory.ThreeOfAKind;
		if (maxCount == 2 && counts.Length > 1 && counts[1].Count() == 2) return HandCategory.TwoPair;
		if (maxCount == 2) return HandCategory.Pair;

		return HandCategory.HighCard;
	}

	private static bool IsStraight(int[] dice)
	{
		var distinct = dice.Distinct().ToArray();
		if (distinct.Length != 5) return false;

		return (distinct[0] == 1 && distinct[4] == 5) || (distinct[0] == 2 && distinct[4] == 6);
	}
}
