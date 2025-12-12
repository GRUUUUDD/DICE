namespace DicePoker.Core.Models
{
    /// <summary>
    /// Класс, представляющий набор костей ("руку") игрока в покере костей.
    /// Управляет коллекцией костей, позволяет бросать все кости или перебрасывать избранные.
    /// </summary>
    public sealed class DiceHand
    {
    	/// <summary>Свойство, предоставляет неизменяемое представление списка костей для внешнего доступа</summary>
    	public IReadOnlyList<Die> Dice => _dice;
	
    	/// <summary>Поле, хранит внутреннее хранилище костей (изменяемый список)</summary>
    	private readonly List<Die> _dice;

    	/// <summary>
    	/// Конструктор, создает новую руку с указанным количеством костей (обычно 5).
    	/// Все кости инициализируются со значением 1.
    	/// </summary>
    	public DiceHand(int diceCount = 5)
    	{
    		// Проверяем корректность входных параметров
    		if (diceCount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(diceCount));
            }

            // Создаем список костей с начальными значениями
            _dice = [.. Enumerable.Range(0, diceCount).Select(_ => new Die())];
    	}

    	/// <summary>
    	/// Конструктор, создает руку с конкретными значениями костей.
    	/// Используется при восстановлении состояния игры из сохранения или снимка.
    	/// </summary>
    	public DiceHand(int[] values)
    	{
    		// Проверяем, что массив значений не пуст
    		if (values == null || values.Length == 0)
            {
                throw new ArgumentException("Values cannot be null or empty", nameof(values));
            }

            // Создаем кости с указанными значениями
            _dice = [.. values.Select(v => new Die(v))];
    	}

    	/// <summary>
    	/// Функция, получает текущие значения всех костей в виде массива целых чисел.
    	/// </summary>
    	public int[] Values() => [.. _dice.Select(d => d.Value)];

    	/// <summary>
    	/// Функция, выполняет бросание всех костей в руке, генерируя новые случайные значения для каждой.
    	/// </summary>
    	public void RollAll()
    	{
    		// Бросаем каждую кость в руке
    		foreach (Die die in _dice)
            {
                die.Roll();
            }
        }

    	/// <summary>
    	/// Функция, перебрасывает только те кости, индексы которых указаны в параметре.
    	/// Другие кости остаются без изменений.
    	/// </summary>
    	public void RerollIndices(IEnumerable<int> indices)
    	{
            // Преобразуем индексы в множество для эффективного поиска
            HashSet<int> indexSet = [.. indices];
		
    		// Перебрасываем только те кости, индексы которых есть в указанном наборе
    		for (int i = 0; i < _dice.Count; i++)
    		{
    			if (indexSet.Contains(i))
                {
                    _dice[i].Roll();
                }
            }
    	}
    }


}
