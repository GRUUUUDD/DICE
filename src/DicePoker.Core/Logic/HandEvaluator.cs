using DicePoker.Core.Models;

namespace DicePoker.Core.Logic
{
    /// <summary>
    /// Статический класс для оценки и определения покерных комбинаций по набору костей.
    /// Анализирует пять костей и возвращает их категорию (пара, тройка, стрит и т.д.) с соответствующим счетом.
    /// </summary>
    public static class HandEvaluator
    {
    	/// <summary>
    	/// Функция, оценивает покерную комбинацию по массиву пяти значений костей.
    	/// Определяет категорию комбинации, основные значения и кикеры для подсчета очков.
    	/// </summary>
    	public static HandRank Evaluate(int[] dice)
    	{
    		// Сортируем кости в возрастающем порядке для удобства анализа
    		Array.Sort(dice);

            // Группируем кости по значению и сортируем группы по частоте (убывание) и значению (убывание)
            List<IGrouping<int, int>> counts = [.. dice.GroupBy(v => v)
    			.OrderByDescending(g => g.Count())
    			.ThenByDescending(g => g.Key)];
		
    		// Извлекаем информацию о самой частой комбинации и второй по частоте
    		(int maxCount, int maxVal) = (counts[0].Count(), counts[0].Key);
            IGrouping<int, int>? second = counts.Count > 1 ? counts[1] : null;

    		// Проверяем все возможные комбинации, начиная с самых сильных
		
    		// Пять костей одного значения (самая сильная комбинация)
    		if (maxCount == 5)
            {
                return new HandRank(HandCategory.FiveOfAKind, maxVal, 0, Array.Empty<int>());
            }

            // Четыре кости одного значения (каре)
            if (maxCount == 4)
            {
                return new HandRank(
    				HandCategory.FourOfAKind,
    				maxVal,
    				0,
                    // Кикер — оставшаяся кость
                    [.. dice.Where(v => v != maxVal).OrderByDescending(v => v)]
                );
            }

            // Три кости одного значения и два кости другого значения (фулл-хаус)
            if (maxCount == 3 && second is not null && second.Count() == 2)
            {
                return new HandRank(HandCategory.FullHouse, maxVal, second.Key, Array.Empty<int>());
            }

            // Пять костей подряд (1-2-3-4-5 или 2-3-4-5-6)
            if (IsStraight(dice))
    		{
    			// Возвращаем старшую карту стрита (последняя при сортировке)
    			return new HandRank(HandCategory.Straight, dice[^1], 0, Array.Empty<int>());
    		}

    		// Три кости одного значения (тройка)
    		if (maxCount == 3)
            {
                return new HandRank(
    				HandCategory.ThreeOfAKind,
    				maxVal,
    				0,
                    // Кикеры — оставшиеся две кости в порядке убывания
                    [.. dice.Where(v => v != maxVal).OrderByDescending(v => v)]
                );
            }

            // Две пары или одна пара
            if (maxCount == 2)
    		{
    			// Две пары
    			if (second is not null && second.Count() == 2)
    			{
                    // Упорядочиваем пары по старшинству (старшая пара в Primary)
                    int pairHigh = Math.Max(maxVal, second.Key);
                    int pairLow = Math.Min(maxVal, second.Key);
                    // Кикер — оставшаяся кость
                    int kicker = dice.First(v => v != pairHigh && v != pairLow);
    				return new HandRank(HandCategory.TwoPair, pairHigh, pairLow, new[] { kicker });
    			}
			
    			// Одна пара
    			return new HandRank(
    				HandCategory.Pair,
    				maxVal,
    				0,
                    // Кикеры — оставшиеся три кости в порядке убывания
                    [.. dice.Where(v => v != maxVal).OrderByDescending(v => v)]
                );
    		}

    		// Старшая карта (все пять костей разных значений) — самая слабая комбинация
    		return new HandRank(
    			HandCategory.HighCard,
    			dice[^1],  // Основное значение — старшая кость
    			0,
    			// Кикеры — остальные четыре кости в порядке убывания
    			dice[..^1].Reverse().ToArray()
    		);
    	}

    	/// <summary>
    	/// Функция, проверяет, является ли набор костей последовательностью (стритом).
    	/// Для покера костей допустимые стриты: 1-2-3-4-5 или 2-3-4-5-6.
    	/// </summary>
    	private static bool IsStraight(int[] dice)
    	{
            // Выбираем только уникальные значения костей
            int[] distinct = [.. dice.Distinct()];
		
    		// Стрит возможен только если все пять костей имеют разные значения
    		if (distinct.Length != 5)
            {
                return false;
            }

            // Проверяем, является ли набор одним из двух допустимых стритов
            return (distinct[0] == 1 && distinct[4] == 5) || (distinct[0] == 2 && distinct[4] == 6);
    	}
    }


}
