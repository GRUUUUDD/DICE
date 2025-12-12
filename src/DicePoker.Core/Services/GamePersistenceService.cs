using DicePoker.Core.Data.Abstractions;
using DicePoker.Core.Game;

namespace DicePoker.Core.Services
{
    /// <summary>
    /// Сервис для управления сохранением и загрузкой игр (бизнес-логика уровня сервисов).
    /// Использует репозиторий IGameRepository для абстракции работы с хранилищем данных.
    /// Предоставляет простой интерфейс для UI слоя для операций сохранения/загрузки.
    /// </summary>
    /// <remarks>
    /// Конструктор, инициализирует сервис с указанным репозиторием.
    /// </remarks>
    public sealed class GamePersistenceService(IGameRepository repository)
    {
    	/// <summary>Репозиторий для работы с хранилищем сохранений игр</summary>
    	private readonly IGameRepository _repository = repository ?? throw new ArgumentNullException(nameof(repository));
	
    	/// <summary>Ключ по умолчанию для основного сохранения игры</summary>
    	private const string DefaultSaveKey = "save";

        /// <summary>
        /// Функция, сохраняет текущее состояние игры в хранилище.
        /// </summary>
        public async Task SaveGameAsync(GameState state, string? saveKey = null)
    	{
    		if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            // Создаем снимок состояния для сохранения
            GameSnapshot snapshot = GameSnapshot.FromState(state);
		
    		// Сохраняем снимок в репозиторий
    		await _repository.SaveAsync(snapshot, saveKey ?? DefaultSaveKey);
    	}

    	/// <summary>
    	/// Функция, загружает сохраненную игру из хранилища.
    	/// </summary>
    	public async Task<GameState?> LoadGameAsync(string? saveKey = null)
    	{
            // Загружаем снимок из репозитория
            GameSnapshot? snapshot = await _repository.LoadAsync(saveKey ?? DefaultSaveKey);
		
    		// Если снимок не найден, возвращаем null; иначе восстанавливаем состояние из снимка
    		return snapshot?.ToState();
    	}

    	/// <summary>
    	/// Функция, проверяет, существует ли сохранение в хранилище.
    	/// </summary>
    	public Task<bool> HasSavedGameAsync(string? saveKey = null)
    	{
    		return _repository.ExistsAsync(saveKey ?? DefaultSaveKey);
    	}

    	/// <summary>
    	/// Функция, удаляет сохранение из хранилища.
    	/// </summary>
    	public Task DeleteSaveAsync(string? saveKey = null)
    	{
    		return _repository.DeleteAsync(saveKey ?? DefaultSaveKey);
    	}
    }
}
