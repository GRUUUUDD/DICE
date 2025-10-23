namespace DicePoker.Core.Models;

public sealed class DiceHand
{
	public Die[] Dice { get; private set; }

	public DiceHand(int diceCount = 5)
	{
		Dice = new Die[diceCount];
		for (int i = 0; i < diceCount; i++)
		{
			Dice[i] = new Die();
		}
	}

	public void RollAll()
	{
		foreach (var die in Dice)
		{
			die.Roll();
		}
	}
}
