using DicePoker.Core.Models;

namespace DicePoker.Core.Logic
{
    /// <summary>
    /// Статический класс для генерации подсказок игроку о том, какие кости держать при переброске.
    /// Использует простую эвристику: если близко к стриту — держим кости для стрита,
    /// иначе держим кости самого частого значения.
    /// </summary>
    public static class HintGenerator
    {
    	/// <summary>
    	/// Функция, генерирует маску-рекомендацию для удержания костей при переброске.
    	/// Маска — это строка из "0" и "1", где "1" означает держать кость, "0" — перебросить.
    	/// </summary>
    	public static string SuggestKeepMask(int[] dice)
    	{
            // Оцениваем текущую комбинацию (используется для информации, но не для решения)
            HandRank rank = HandEvaluator.Evaluate(dice);

            // Группируем кости по значению и выбираем самое частое
            List<IGrouping<int, int>> counts = [.. dice
    			.GroupBy(v => v)
    			.OrderByDescending(g => g.Count())
    			.ThenByDescending(g => g.Key)];
            int bestVal = counts[0].Key;
            int bestCount = counts[0].Count();

    		// Проверяем, близко ли мы к образованию стрита
    		if (IsNearStraight(dice, out HashSet<int>? straightSet))
    		{
    			// Если близко к стриту (4 из 5 костей есть) — рекомендуем держать кости для стрита
    			return string.Concat(dice.Select(v => straightSet.Contains(v) ? "1" : "0"));
    		}

    		// Иначе рекомендуем держать все кости самого частого значения (для пары, тройки и т.д.)
    		return string.Concat(dice.Select(v => v == bestVal ? "1" : "0"));
    	}

    	/// <summary>
    	/// Функция, проверяет, является ли текущий набор костей близким к образованию стрита.
    	/// "Близко" означает, что уже есть 4 из 5 необходимых костей для одного из двух возможных стритов.
    	/// </summary>
    	private static bool IsNearStraight(int[] dice, out HashSet<int> target)
    	{
    		target = [];

            // Выбираем уникальные значения костей
            HashSet<int> set = [.. dice.Distinct()];

            // Два возможных стрита в покере костей
            HashSet<int> s1 = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> s2 = new HashSet<int> { 2, 3, 4, 5, 6 };
		
    		// Подсчитываем, сколько костей каждого стрита у нас уже есть
    		int m1 = s1.Intersect(set).Count();
    		int m2 = s2.Intersect(set).Count();
		
    		// Если у нас уже есть 4 или 5 костей для первого стрита — рекомендуем его
    		if (m1 >= 4)
    		{
    			target = s1;
    			return true;
    		}
		
    		// Если у нас уже есть 4 или 5 костей для второго стрита — рекомендуем его
    		if (m2 >= 4)
    		{
    			target = s2;
    			return true;
    		}
		
    		// Не близко к стриту — рекомендация не применима
    		return false;
    	}
    }


}
