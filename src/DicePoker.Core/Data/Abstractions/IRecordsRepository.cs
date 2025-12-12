namespace DicePoker.Core.Data.Abstractions
{
    /// <summary>
    /// Интерфейс абстракции для хранилища рекордов игроков.
    /// Определяет контракт для работы с таблицей рекордов независимо от способа хранения (JSON, БД и т.д.).
    /// Используется бизнес-логикой для доступа к рекордам.
    /// </summary>
    public interface IRecordsRepository
    {
    	/// <summary>
    	/// Функция, получает все рекорды из хранилища.
    	/// </summary>
    	Task<IReadOnlyList<RecordEntry>> GetAllAsync();

    	/// <summary>
    	/// Функция, добавляет новый рекорд в хранилище (допускаются дубликаты).
    	/// </summary>
    	Task AddAsync(RecordEntry entry);

    	/// <summary>
    	/// Функция, сохраняет полный список рекордов в хранилище (полная перезапись).
    	/// Все предыдущие рекорды заменяются на переданный список.
    	/// </summary>
    	Task SaveAllAsync(IEnumerable<RecordEntry> records);

    	/// <summary>
    	/// Функция, очищает все рекорды из хранилища (удаляет всю таблицу).
    	/// </summary>
    	Task ClearAsync();
    }

    /// <summary>
    /// Запись о рекорде игрока в таблице рекордов.
    /// Неизменяемый объект, содержащий имя игрока и его достигнутое количество очков.
    /// </summary>
    public sealed record RecordEntry(
    	/// <summary>Свойство, имя игрока, набравшего этот рекорд</summary>
    	string PlayerName,
    	/// <summary>Свойство, количество очков, набранное игроком в этой партии</summary>
    	int Score
    );
}

