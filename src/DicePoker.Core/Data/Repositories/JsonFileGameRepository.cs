using System.Text.Json;
using DicePoker.Core.Data.Abstractions;
using DicePoker.Core.Game;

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

		string json;
		if (gameState is GameSnapshot snapshot)
		{
			json = JsonSerializer.Serialize(snapshot, new JsonSerializerOptions { WriteIndented = true });
		}
		else if (gameState is string str)
		{
			json = str;
		}
		else
		{
			json = JsonSerializer.Serialize(gameState, new JsonSerializerOptions { WriteIndented = true });
		}

		await File.WriteAllTextAsync(filePath, json);
	}

	public async Task<object?> LoadAsync(string key)
	{
		var filePath = Path.Combine(_basePath, $"{key}.json");
		if (!File.Exists(filePath)) return null;

		var json = await File.ReadAllTextAsync(filePath);
		try
		{
			return JsonSerializer.Deserialize<GameSnapshot>(json);
		}
		catch
		{
			return json;
		}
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
