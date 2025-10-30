using DicePoker.Core.Data.Abstractions;

namespace DicePoker.Core.Services;

public sealed class RecordsManagementService
{
	private readonly IRecordsRepository _repository;

	public RecordsManagementService(IRecordsRepository repository)
	{
		_repository = repository;
	}

	public async Task<List<RecordEntry>> GetTopRecordsAsync(int count = 10)
	{
		var all = await _repository.GetAllAsync();
		return all.OrderByDescending(r => r.Score).Take(count).ToList();
	}

	public async Task AddRecordAsync(string playerName, int score)
	{
		var entry = new RecordEntry(playerName, score);
		await _repository.AddAsync(entry);
	}
}
