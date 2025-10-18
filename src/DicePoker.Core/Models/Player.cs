namespace DicePoker.Core.Models;

public sealed class Player
{
	public string Name { get; }
	public int Score { get; set; }

	public Player(string name)
	{
		Name = name;
		Score = 0;
	}
}
