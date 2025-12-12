using System.Text.Json;
using DicePoker.Core.Models;

namespace DicePoker.Core.Game
{
    /// <summary>
    /// Класс, представляющий снимок состояния игры в определенный момент времени.
    /// Используется для сохранения и восстановления состояния игры из JSON файлов.
    /// Все свойства — инициализируемые записи (init-only properties) для неизменяемости.
    /// </summary>
    public sealed class GameSnapshot
    {
    	/// <summary>Имя первого игрока в момент снимка</summary>
    	public string Player1Name { get; init; } = "";
	
    	/// <summary>Текущий счет первого игрока</summary>
    	public int Player1Score { get; init; }
	
    	/// <summary>Имя второго игрока в момент снимка</summary>
    	public string Player2Name { get; init; } = "";
	
    	/// <summary>Текущий счет второго игрока</summary>
    	public int Player2Score { get; init; }
	
    	/// <summary>Индекс текущего игрока (0 или 1)</summary>
    	public int CurrentPlayerIndex { get; init; }
	
    	/// <summary>Значения всех пяти костей в текущей руке</summary>
    	public int[] Dice { get; init; } = Array.Empty<int>();
	
    	/// <summary>Количество оставшихся перебросок в текущем ходу</summary>
    	public int RerollsLeft { get; init; }
	
    	/// <summary>Номер текущего хода в игре</summary>
    	public int TurnNumber { get; init; }
	
    	/// <summary>Ограничение времени на ход в секундах (0 = без ограничения)</summary>
    	public int SecondsPerMove { get; init; }
	
    	/// <summary>История всех действий в игре до момента этого снимка</summary>
    	public List<string> History { get; init; } = [];

    	/// <summary>
    	/// Функция, создает снимок из текущего состояния игры.
    	/// Копирует все необходимые данные для восстановления позже.
    	/// </summary>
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
    			TurnNumber = state.TurnNumber,
    			SecondsPerMove = state.SecondsPerMove,
    			History = [.. state.History]
            };
    	}

    	/// <summary>
    	/// Функция, восстанавливает объект GameState из данных этого снимка.
    	/// Пересоздает всех игроков, руку костей и другие объекты на основе сохраненных данных.
    	/// </summary>
    	public GameState ToState()
    	{
            // Создаем двух игроков с сохраненными именами
            Player p1 = new Player(Player1Name);
            Player p2 = new Player(Player2Name);
		
    		// Восстанавливаем их счета (пропускаем, если счет = 0, т.к. новые игроки начинают с 0)
    		if (Player1Score != 0)
            {
                p1.AddScore(Player1Score);
            }

            if (Player2Score != 0)
            {
                p2.AddScore(Player2Score);
            }

            // Восстанавливаем руку костей
            DiceHand hand = Dice.Length > 0
    			? new Models.DiceHand(Dice)
    			: new Models.DiceHand();

    		// Восстанавливаем полное состояние игры
    		return new GameState(p1, p2, CurrentPlayerIndex, hand, RerollsLeft, TurnNumber, SecondsPerMove, History);
    	}
    }
}
