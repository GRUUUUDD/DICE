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

	public static GameSnapshot FromState(GameState state)
	{
		return new GameSnapshot
		{
			Player1Name = state.Player1.Name,
			Player1Score = state.Player1.Score,
			Player2Name = state.Player2.Name,
			Player2Score = state.Player2.Score,
			CurrentPlayerIndex = state.CurrentPlayerIndex,
			Dice = state.Hand.Values(),
			RerollsLeft = state.RerollsLeft,
			TurnNumber = state.TurnNumber
		};
	}

	public GameState ToState()
	{
		var state = new GameState(Player1Name, Player2Name);
		state.Player1.AddScore(Player1Score);
		state.Player2.AddScore(Player2Score);
		return state;
	}
}
