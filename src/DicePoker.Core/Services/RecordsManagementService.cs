using DicePoker.Core.Data.Abstractions;

namespace DicePoker.Core.Services;

public sealed class RecordsManagementService
{
	private readonly IRecordsRepository _repository;
	private readonly int _topCount;

	public RecordsManagementService(IRecordsRepository repository, int topCount = 10)
	{
		_repository = repository ?? throw new ArgumentNullException(nameof(repository));
		_topCount = topCount > 0 ? topCount : throw new ArgumentOutOfRangeException(nameof(topCount));
	}

	public async Task<IReadOnlyList<RecordEntry>> GetTopRecordsAsync()
	{
		var allRecords = await _repository.GetAllAsync();
		return allRecords
			.OrderByDescending(r => r.Score)
			.ThenBy(r => r.PlayerName)
			.Take(_topCount)
			.ToList();
	}

	public async Task AddRecordAsync(string playerName, int score)
	{
		if (string.IsNullOrWhiteSpace(playerName))
			throw new ArgumentException("Player name cannot be empty", nameof(playerName));

		var entry = new RecordEntry(playerName.Trim(), score);
		var currentRecords = await _repository.GetAllAsync();
		var updatedRecords = currentRecords.ToList();
		updatedRecords.Add(entry);

		var topRecords = updatedRecords
			.OrderByDescending(r => r.Score)
			.ThenBy(r => r.PlayerName)
			.Take(_topCount)
			.ToList();

		await _repository.SaveAllAsync(topRecords);
	}

	public Task ClearRecordsAsync()
	{
		return _repository.ClearAsync();
	}
}
