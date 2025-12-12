namespace DicePoker.Core.Models;

/// <summary>
/// Класс, представляющий игрока в игре.
/// Хранит имя игрока и его текущий накопленный счет.
/// </summary>
public sealed class Player
{
	/// <summary>
	/// Свойство, хранящее неизменяемое имя игрока.
	/// </summary>
	public string Name { get; }
	
	/// <summary>
	/// Свойство, хранящее текущий накопленный счет игрока в игре.
	/// </summary>
	public int Score { get; private set; }

	/// <summary>
	/// Конструктор, создает нового игрока с заданным именем.
	/// </summary>
	public Player(string name)
	{
		// Если имя пусто или содержит только пробелы, используем значение по умолчанию
		Name = string.IsNullOrWhiteSpace(name) ? "Player" : name.Trim();
	}

	/// <summary>
	/// Функция, добавляет очки к текущему счету игрока.
	/// </summary>
	public void AddScore(int score)
	{
		// Увеличиваем счет игрока на указанное количество очков
		Score += score;
	}
}


