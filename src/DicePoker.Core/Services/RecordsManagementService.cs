using DicePoker.Core.Data.Abstractions;

namespace DicePoker.Core.Services;

/// <summary>
/// Сервис для управления таблицей рекордов (бизнес-логика уровня сервисов).
/// Использует репозиторий IRecordsRepository для абстракции работы с хранилищем.
/// Реализует бизнес-логику: сортировка рекордов, фильтрация Top-N, расчет статистики.
/// </summary>
public sealed class RecordsManagementService
{
	/// <summary>Репозиторий для работы с хранилищем рекордов</summary>
	private readonly IRecordsRepository _repository;
	
	/// <summary>Количество записей в топ-N рекордов (по умолчанию 10)</summary>
	private readonly int _topCount;

	/// <summary>
	/// Конструктор, инициализирует сервис с указанным репозиторием и количеством рекордов в топе.
	/// </summary>
	public RecordsManagementService(IRecordsRepository repository, int topCount = 10)
	{
		_repository = repository ?? throw new ArgumentNullException(nameof(repository));
		_topCount = topCount > 0 ? topCount : throw new ArgumentOutOfRangeException(nameof(topCount));
	}

	/// <summary>
	/// Функция, получает топ-N рекордов с применением бизнес-логики сортировки и фильтрации.
	/// Рекорды сортируются по очкам (убывание), затем по имени игрока (возрастание).
	/// </summary>
	public async Task<IReadOnlyList<RecordEntry>> GetTopRecordsAsync()
	{
		// Получаем все рекорды из репозитория
		var allRecords = await _repository.GetAllAsync();

		// Бизнес-логика: сортировка по очкам (убывание), затем по имени (возрастание)
		return allRecords
			.OrderByDescending(r => r.Score)
			.ThenBy(r => r.PlayerName)
			.Take(_topCount)
			.ToList();
	}

	/// <summary>
	/// Функция, добавляет новый рекорд и обновляет список, сохраняя только топ-N.
	/// Применяет бизнес-логику: валидация имени, сортировка, фильтрация топ-N.
	/// </summary>
	public async Task AddRecordAsync(string playerName, int score)
	{
		// Валидируем имя игрока
		if (string.IsNullOrWhiteSpace(playerName))
			throw new ArgumentException("Player name cannot be empty", nameof(playerName));

		// Создаем новый рекорд с очищенным именем
		var entry = new RecordEntry(playerName.Trim(), score);

		// Получаем текущие рекорды
		var currentRecords = await _repository.GetAllAsync();
		var updatedRecords = currentRecords.ToList();
		updatedRecords.Add(entry);

		// Бизнес-логика: оставляем только топ-N, отсортированные по очкам и имени
		var topRecords = updatedRecords
			.OrderByDescending(r => r.Score)
			.ThenBy(r => r.PlayerName)
			.Take(_topCount)
			.ToList();

		// Сохраняем обновленный список рекордов в репозиторий
		await _repository.SaveAllAsync(topRecords);
	}

	/// <summary>
	/// Очищает всю таблицу рекордов.
	/// </summary>
	public Task ClearRecordsAsync()
	{
		return _repository.ClearAsync();
	}

	/// <summary>
	/// Функция, получает статистику по таблице рекордов.
	/// Включает общее количество записей, наивысший счет, средний счет и имя лидера.
	/// </summary>
	public async Task<RecordsStatistics> GetStatisticsAsync()
	{
		// Получаем все рекорды
		var records = await _repository.GetAllAsync();

		// Если рекордов нет, возвращаем пустую статистику
		if (records.Count == 0)
		{
			return new RecordsStatistics(0, 0, 0, null);
		}

		// Вычисляем статистику: количество, максимум, среднее, лидер
		return new RecordsStatistics(
			TotalRecords: records.Count,
			HighestScore: records.Max(r => r.Score),
			AverageScore: (int)records.Average(r => r.Score),
			TopPlayer: records.OrderByDescending(r => r.Score).First().PlayerName
		);
	}
}

/// <summary>
/// Статистика таблицы рекордов.
/// Содержит информацию об общем количестве записей, максимальном счете, среднем счете и лидере.
/// </summary>
public sealed record RecordsStatistics(
	/// <summary>Свойство, общее количество рекордов в таблице</summary>
	int TotalRecords,
	/// <summary>Свойство, наивысший счет среди всех рекордов</summary>
	int HighestScore,
	/// <summary>Свойство, средний счет всех рекордов (целое число)</summary>
	int AverageScore,
	/// <summary>Свойство, имя игрока, набравшего наивысший счет (лидер), или null если рекордов нет</summary>
	string? TopPlayer
);
