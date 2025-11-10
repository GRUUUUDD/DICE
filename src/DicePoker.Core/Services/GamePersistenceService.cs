using DicePoker.Core.Data.Abstractions;
using DicePoker.Core.Game;
using System.Text.Json;

namespace DicePoker.Core.Services;

public sealed class GamePersistenceService
{
	private readonly IGameRepository _repository;
	private const string DefaultSaveKey = "save";

	public GamePersistenceService(IGameRepository repository)
	{
		_repository = repository;
	}

	public async Task SaveGameAsync(GameState state, string? saveKey = null)
	{
		var snapshot = GameSnapshot.FromState(state);
		var json = JsonSerializer.Serialize(snapshot);
		await _repository.SaveAsync(json, saveKey ?? DefaultSaveKey);
	}

	public async Task<GameState?> LoadGameAsync(string? saveKey = null)
	{
		var obj = await _repository.LoadAsync(saveKey ?? DefaultSaveKey);
		if (obj == null) return null;

		var json = obj.ToString();
		var snapshot = JsonSerializer.Deserialize<GameSnapshot>(json ?? "");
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
