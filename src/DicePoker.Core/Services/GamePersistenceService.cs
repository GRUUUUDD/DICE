using DicePoker.Core.Data.Abstractions;
using DicePoker.Core.Game;

namespace DicePoker.Core.Services;

public sealed class GamePersistenceService
{
	private readonly IGameRepository _repository;
	private const string DefaultSaveKey = "save";

	public GamePersistenceService(IGameRepository repository)
	{
		_repository = repository ?? throw new ArgumentNullException(nameof(repository));
	}

	public async Task SaveGameAsync(GameState state, string? saveKey = null)
	{
		if (state == null) throw new ArgumentNullException(nameof(state));

		var snapshot = GameSnapshot.FromState(state);
		await _repository.SaveAsync(snapshot, saveKey ?? DefaultSaveKey);
	}

	public async Task<GameState?> LoadGameAsync(string? saveKey = null)
	{
		var snapshot = await _repository.LoadAsync(saveKey ?? DefaultSaveKey);
		return snapshot?.ToState();
	}

	public Task<bool> HasSavedGameAsync(string? saveKey = null)
	{
		return _repository.ExistsAsync(saveKey ?? DefaultSaveKey);
	}

	public Task DeleteSaveAsync(string? saveKey = null)
	{
		return _repository.DeleteAsync(saveKey ?? DefaultSaveKey);
	}
}
