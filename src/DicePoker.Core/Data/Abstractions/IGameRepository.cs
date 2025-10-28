namespace DicePoker.Core.Data.Abstractions;

public interface IGameRepository
{
	Task SaveAsync(object gameState, string key);
	Task<object?> LoadAsync(string key);
	Task<bool> ExistsAsync(string key);
	Task DeleteAsync(string key);
}
