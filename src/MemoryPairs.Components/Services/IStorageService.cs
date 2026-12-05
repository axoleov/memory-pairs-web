using System.Threading.Tasks;
using MemoryPairs.Models;

namespace MemoryPairs.Services;

public interface IStorageService
{
	Task<Meadow?> LoadAsync();

	Task SaveAsync(Meadow data);

	Task EraseAsync();
}
