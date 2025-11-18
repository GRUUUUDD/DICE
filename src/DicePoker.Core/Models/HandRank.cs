namespace DicePoker.Core.Models;

public enum HandCategory
{
	HighCard = 1,
	Pair = 2,
	TwoPair = 3,
	ThreeOfAKind = 4,
	Straight = 5,
	FullHouse = 6,
	FourOfAKind = 7,
	FiveOfAKind = 8
}

public sealed record HandRank(HandCategory Category, int Primary, int Secondary, int[] Kickers)
{
	public int ScoreValue =>
		((int)Category * 1_000_000) + (Primary * 10_000) + (Secondary * 100) + Kickers.Sum();

	public override string ToString()
	{
		return Category switch
		{
			HandCategory.FiveOfAKind => $"Five of a Kind ({Primary}s)",
			HandCategory.FourOfAKind => $"Four of a Kind ({Primary}s)",
			HandCategory.FullHouse => $"Full House ({Primary}s over {Secondary}s)",
			HandCategory.Straight => $"Straight (high {Primary})",
			HandCategory.ThreeOfAKind => $"Three of a Kind ({Primary}s)",
			HandCategory.TwoPair => $"Two Pair ({Primary}s and {Secondary}s)",
			HandCategory.Pair => $"Pair of {Primary}s",
			_ => $"High Card ({Primary})"
		};
	}
}
