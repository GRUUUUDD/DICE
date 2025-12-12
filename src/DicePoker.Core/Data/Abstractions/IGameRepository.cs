using DicePoker.Core.Game;

namespace DicePoker.Core.Data.Abstractions
{
    /// <summary>
    /// Интерфейс абстракции для хранилища состояний игры.
    /// Определяет контракт для работы с сохранениями игры независимо от способа хранения (JSON, БД и т.д.).
    /// Используется бизнес-логикой для сохранения/загрузки игр.
    /// </summary>
    public interface IGameRepository
    {
    	/// <summary>
    	/// Функция, сохраняет снимок состояния игры в хранилище с указанным ключом.
    	/// </summary>
    	Task SaveAsync(GameSnapshot snapshot, string key);

    	/// <summary>
    	/// Функция, загружает снимок состояния игры из хранилища по указанному ключу.
    	/// </summary>
    	Task<GameSnapshot?> LoadAsync(string key);

    	/// <summary>
    	/// Функция, проверяет, существует ли сохранение с указанным ключом в хранилище.
    	/// </summary>
    	Task<bool> ExistsAsync(string key);

    	/// <summary>
    	/// Функция, удаляет сохранение с указанным ключом из хранилища.
    	/// Если сохранение не существует, операция должна завершиться без ошибок.
    	/// </summary>
    	Task DeleteAsync(string key);
    }
}

