namespace DicePoker.Core.Models
{
    /// <summary>
    /// Класс, представляющий игральную кость (кубик) со значениями от 1 до 6.
    /// Позволяет бросать кость и получить случайное значение.
    /// </summary>
    /// <remarks>
    /// Конструктор, инициализирует кость с заданным или начальным значением.
    /// </remarks>
    public sealed class Die(int initial = 1)
    {
        /// <summary>
        /// Свойство, хранящее текущее значение кости (от 1 до 6).
        /// </summary>
        public int Value { get; private set; } = Math.Clamp(initial, 1, 6);

        /// <summary>
        /// Статическое поле, генератор случайных чисел для бросаний костей.
        /// </summary>
        private static readonly Random Random = new();

        /// <summary>
        /// Функция, выполняет бросание кости и возвращает новое случайное значение (1-6).
        /// </summary>
        public int Roll()
    	{
    		// Генерируем случайное целое число в диапазоне [1, 7), т.е. от 1 до 6 включительно
    		Value = Random.Next(1, 7);
    		return Value;
    	}
    }


}

