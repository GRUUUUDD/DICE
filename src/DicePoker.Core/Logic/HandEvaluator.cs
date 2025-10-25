using DicePoker.Core.Models;

namespace DicePoker.Core.Logic;

public static class HandEvaluator
{
	public static HandCategory Evaluate(int[] dice)
	{
		Array.Sort(dice);
		var counts = dice.GroupBy(v => v).OrderByDescending(g => g.Count()).ToArray();
		var maxCount = counts[0].Count();

		if (maxCount == 5) return HandCategory.FiveOfAKind;
		if (maxCount == 4) return HandCategory.FourOfAKind;
		if (maxCount == 3 && counts[1].Count() == 2) return HandCategory.FullHouse;
		if (maxCount == 3) return HandCategory.ThreeOfAKind;
		if (maxCount == 2 && counts[1].Count() == 2) return HandCategory.TwoPair;
		if (maxCount == 2) return HandCategory.Pair;

		return HandCategory.HighCard;
	}
}
