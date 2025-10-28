using System.Text.Json;
using DicePoker.Core.Data.Abstractions;

namespace DicePoker.Core.Data.Repositories;

public sealed class JsonFileGameRepository : IGameRepository
{
	private readonly string _basePath;

	public JsonFileGameRepository(string basePath = "data")
	{
		_basePath = Path.GetFullPath(basePath);
	}

	public async Task SaveAsync(object gameState, string key)
	{
		Directory.CreateDirectory(_basePath);
		var filePath = Path.Combine(_basePath, $"{key}.json");
		var json = JsonSerializer.Serialize(gameState, new JsonSerializerOptions { WriteIndented = true });
		await File.WriteAllTextAsync(filePath, json);
	}

	public async Task<object?> LoadAsync(string key)
	{
		var filePath = Path.Combine(_basePath, $"{key}.json");
		if (!File.Exists(filePath)) return null;

		var json = await File.ReadAllTextAsync(filePath);
		return JsonSerializer.Deserialize<object>(json);
	}

	public Task<bool> ExistsAsync(string key)
	{
		var filePath = Path.Combine(_basePath, $"{key}.json");
		return Task.FromResult(File.Exists(filePath));
	}

	public Task DeleteAsync(string key)
	{
		var filePath = Path.Combine(_basePath, $"{key}.json");
		if (File.Exists(filePath)) File.Delete(filePath);
		return Task.CompletedTask;
	}
}
