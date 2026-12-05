using System.Threading.Tasks;

namespace MemoryPairs.Services;

public interface IAudioService
{
	ValueTask PlayAsync(string cue, int combo = 1);
}
