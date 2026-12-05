using System.Threading.Tasks;

namespace MemoryPairs.Services;

/// <summary>Saving and loading an encrypted backup file. The phone builds talk to the file picker;
/// the web build talks to the browser's download and file-input.</summary>
public interface IBackupService
{
	Task<byte[]?> PickAsync();

	Task<bool> SaveAsync(byte[] data);
}
