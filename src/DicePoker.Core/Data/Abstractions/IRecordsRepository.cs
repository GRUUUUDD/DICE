namespace DicePoker.Core.Data.Abstractions;

public interface IRecordsRepository
{
	Task<IReadOnlyList<RecordEntry>> GetAllAsync();
	Task AddAsync(RecordEntry entry);
	Task SaveAllAsync(IEnumerable<RecordEntry> records);
	Task ClearAsync();
}

public sealed record RecordEntry(string PlayerName, int Score)
{
	public override string ToString() => $"{PlayerName}: {Score}";
}
