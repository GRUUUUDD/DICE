namespace DicePoker.Core.Models
{
    /// <summary>
    /// Класс, представляющий игрока в игре.
    /// Хранит имя игрока и его текущий накопленный счет.
    /// </summary>
    /// <remarks>
    /// Конструктор, создает нового игрока с заданным именем.
    /// </remarks>
    public sealed class Player(string name)
    {
        /// <summary>
        /// Свойство, хранящее неизменяемое имя игрока.
        /// </summary>
        public string Name { get; } = string.IsNullOrWhiteSpace(name) ? "Player" : name.Trim();

        /// <summary>
        /// Свойство, хранящее текущий накопленный счет игрока в игре.
        /// </summary>
        public int Score { get; private set; }

        /// <summary>
        /// Функция, добавляет очки к текущему счету игрока.
        /// </summary>
        public void AddScore(int score)
    	{
    		// Увеличиваем счет игрока на указанное количество очков
    		Score += score;
    	}
    }


}

