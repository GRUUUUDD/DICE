using System.Text.Json;
using DicePoker.Core.Data.Abstractions;

namespace DicePoker.Core.Data.Repositories;

public sealed class JsonFileGameRepository : IGameRepository
{
	private readonly string _basePath;

	public JsonFileGameRepository(string basePath = "data")
	{
		_basePath = basePath;
		Directory.CreateDirectory(_basePath);
	}

	public async Task SaveAsync(object gameState, string key)
	{
		var filePath = Path.Combine(_basePath, $"{key}.json");
		var json = JsonSerializer.Serialize(gameState);
		await File.WriteAllTextAsync(filePath, json);
	}

	public async Task<object?> LoadAsync(string key)
	{
		var filePath = Path.Combine(_basePath, $"{key}.json");
		if (!File.Exists(filePath)) return null;

		var json = await File.ReadAllTextAsync(filePath);
		return JsonSerializer.Deserialize<object>(json);
	}
}
