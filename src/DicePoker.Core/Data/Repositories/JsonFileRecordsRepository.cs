using System.Text.Json;
using DicePoker.Core.Data.Abstractions;

namespace DicePoker.Core.Data.Repositories;

public sealed class JsonFileRecordsRepository : IRecordsRepository
{
	private readonly string _filePath;

	public JsonFileRecordsRepository(string filePath)
	{
		_filePath = filePath;
		Directory.CreateDirectory(Path.GetDirectoryName(filePath) ?? ".");
	}

	public async Task<IReadOnlyList<RecordEntry>> GetAllAsync()
	{
		if (!File.Exists(_filePath)) return new List<RecordEntry>();

		var json = await File.ReadAllTextAsync(_filePath);
		return JsonSerializer.Deserialize<List<RecordEntry>>(json) ?? new List<RecordEntry>();
	}

	public async Task AddAsync(RecordEntry entry)
	{
		var all = (await GetAllAsync()).ToList();
		all.Add(entry);

		var json = JsonSerializer.Serialize(all, new JsonSerializerOptions { WriteIndented = true });
		await File.WriteAllTextAsync(_filePath, json);
	}

	public async Task SaveAllAsync(IEnumerable<RecordEntry> records)
	{
		var json = JsonSerializer.Serialize(records.ToList(), new JsonSerializerOptions { WriteIndented = true });
		await File.WriteAllTextAsync(_filePath, json);
	}

	public Task ClearAsync()
	{
		if (File.Exists(_filePath))
		{
			File.Delete(_filePath);
		}
		return Task.CompletedTask;
	}
}
