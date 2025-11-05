using DicePoker.Core.Models;

namespace DicePoker.Core.Game;

public sealed class GameState
{
	public Player Player1 { get; }
	public Player Player2 { get; }
	public int CurrentPlayerIndex { get; private set; }
	public DiceHand Hand { get; }
	public int RerollsLeft { get; private set; }
	public int TurnNumber { get; private set; }

	public GameState(string p1, string p2)
	{
		Player1 = new Player(p1);
		Player2 = new Player(p2);
		CurrentPlayerIndex = 0;
		Hand = new DiceHand();
		RerollsLeft = 2;
		TurnNumber = 1;
	}

	public Player CurrentPlayer => CurrentPlayerIndex == 0 ? Player1 : Player2;

	public void StartTurn()
	{
		RerollsLeft = 2;
		Hand.RollAll();
	}

	public void NextPlayer()
	{
		CurrentPlayerIndex = 1 - CurrentPlayerIndex;
		TurnNumber++;
	}
}
