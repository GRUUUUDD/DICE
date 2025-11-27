using System.Text.Json;
using DicePoker.Core.Data.Abstractions;
using DicePoker.Core.Game;

namespace DicePoker.Core.Data.Repositories;

public sealed class JsonFileGameRepository : IGameRepository
{
	private readonly string _basePath;
	private readonly JsonSerializerOptions _jsonOptions;

	public JsonFileGameRepository(string basePath = "data")
	{
		_basePath = Path.GetFullPath(basePath);
		_jsonOptions = new JsonSerializerOptions { WriteIndented = true };
	}

	public async Task SaveAsync(GameSnapshot snapshot, string key)
	{
		Directory.CreateDirectory(_basePath);
		var filePath = GetFilePath(key);
		var json = JsonSerializer.Serialize(snapshot, _jsonOptions);
		await File.WriteAllTextAsync(filePath, json);
	}

	public async Task<GameSnapshot?> LoadAsync(string key)
	{
		var filePath = GetFilePath(key);
		if (!File.Exists(filePath)) return null;

		var json = await File.ReadAllTextAsync(filePath);
		return JsonSerializer.Deserialize<GameSnapshot>(json, _jsonOptions);
	}

	public Task<bool> ExistsAsync(string key)
	{
		var filePath = GetFilePath(key);
		return Task.FromResult(File.Exists(filePath));
	}

	public Task DeleteAsync(string key)
	{
		var filePath = GetFilePath(key);
		if (File.Exists(filePath)) File.Delete(filePath);
		return Task.CompletedTask;
	}

	private string GetFilePath(string key)
	{
		return Path.Combine(_basePath, $"{key}.json");
	}
}
