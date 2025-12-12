using System.Text.Json;
using DicePoker.Core.Data.Abstractions;

namespace DicePoker.Core.Data.Repositories
{
    /// <summary>
    /// Реализация репозитория рекордов на основе JSON файлов.
    /// Сохраняет и загружает список рекордов в JSON формате на файловую систему.
    /// Обеспечивает обработку поврежденных файлов, создание директорий и форматированный вывод JSON.
    /// </summary>
    public sealed class JsonFileRecordsRepository : IRecordsRepository
    {
    	/// <summary>Полный путь к файлу JSON с рекордами</summary>
    	private readonly string _filePath;
	
    	/// <summary>Параметры сериализации JSON (форматированный вывод)</summary>
    	private readonly JsonSerializerOptions _jsonOptions;

    	/// <summary>
    	/// Конструктор, инициализирует репозиторий с указанным путем к файлу.
    	/// Настраивает параметры JSON сериализации для читаемого формата.
    	/// </summary>
    	public JsonFileRecordsRepository(string filePath)
    	{
    		_filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
    		_jsonOptions = new JsonSerializerOptions
    		{
    			WriteIndented = true  // Форматируем JSON для удобного чтения
    		};
    	}

    	/// <summary>
    	/// Функция, получает все рекорды из JSON файла.
    	/// Если файл не существует, возвращает пустой список.
    	/// Если файл поврежден, также возвращает пустой список без выбросов исключения.
    	/// </summary>
    	public async Task<IReadOnlyList<RecordEntry>> GetAllAsync()
    	{
    		// Если файл не существует, возвращаем пустой список
    		if (!File.Exists(_filePath))
            {
                return new List<RecordEntry>();
            }

            try
    		{
                // Читаем JSON файл и десериализуем в список рекордов
                string json = await File.ReadAllTextAsync(_filePath);
                List<RecordEntry>? records = JsonSerializer.Deserialize<List<RecordEntry>>(json, _jsonOptions);
    			return records ?? [];
    		}
    		catch (JsonException)
    		{
    			// Если файл поврежден (невалидный JSON), возвращаем пустой список
    			// Это позволяет приложению продолжить работу при ошибках в файле
    			return new List<RecordEntry>();
    		}
    	}

    	/// <summary>
    	/// Функция, добавляет новый рекорд к существующему списку и сохраняет.
    	/// </summary>
    	public async Task AddAsync(RecordEntry entry)
    	{
    		// Валидируем входной параметр
    		if (entry == null)
            {
                throw new ArgumentNullException(nameof(entry));
            }

            // Получаем текущий список рекордов
            List<RecordEntry> records = [.. (await GetAllAsync())];
		
    		// Добавляем новый рекорд
    		records.Add(entry);
		
    		// Сохраняем обновленный список
    		await SaveAllAsync(records);
    	}

    	/// <summary>
    	/// Функция, сохраняет полный список рекордов в JSON файл (полная перезапись).
    	/// Автоматически создает необходимые директории.
    	/// </summary>
    	public async Task SaveAllAsync(IEnumerable<RecordEntry> records)
    	{
    		// Валидируем входной параметр
    		if (records == null)
            {
                throw new ArgumentNullException(nameof(records));
            }

            // Убеждаемся, что директория существует
            EnsureDirectoryExists();

            // Преобразуем в список и сериализуем в JSON
            List<RecordEntry> recordsList = [.. records];
            string json = JsonSerializer.Serialize(recordsList, _jsonOptions);
		
    		// Сохраняем JSON в файл (перезаписываем старые данные)
    		await File.WriteAllTextAsync(_filePath, json);
    	}

    	/// <summary>
    	/// Удаляет файл рекордов, очищая всю таблицу.
    	/// Если файл не существует, операция завершается без ошибок.
    	/// </summary>
    	public Task ClearAsync()
    	{
    		// Если файл существует, удаляем его
    		if (File.Exists(_filePath))
            {
                File.Delete(_filePath);
            }

            return Task.CompletedTask;
    	}

    	/// <summary>
    	/// Гарантирует, что директория для файла существует.
    	/// Создает директорию если её еще нет.
    	/// </summary>
    	private void EnsureDirectoryExists()
    	{
            // Извлекаем директорию из полного пути
            string? directory = Path.GetDirectoryName(_filePath);
		
    		// Если директория не существует, создаем её (включая родительские директории)
    		if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
    		{
    			Directory.CreateDirectory(directory);
    		}
    	}
    }
}
