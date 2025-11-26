using DicePoker.Core.Game;

namespace DicePoker.Core.Data.Abstractions;

public interface IGameRepository
{
	Task SaveAsync(GameSnapshot snapshot, string key);
	Task<GameSnapshot?> LoadAsync(string key);
	Task<bool> ExistsAsync(string key);
	Task DeleteAsync(string key);
}
