namespace DicePoker.Core.Game;

public sealed class GameSnapshot
{
	public string Player1Name { get; init; } = "";
	public int Player1Score { get; init; }
	public string Player2Name { get; init; } = "";
	public int Player2Score { get; init; }
	public int CurrentPlayerIndex { get; init; }
	public int[] Dice { get; init; } = Array.Empty<int>();
	public int RerollsLeft { get; init; }
	public int TurnNumber { get; init; }
}
