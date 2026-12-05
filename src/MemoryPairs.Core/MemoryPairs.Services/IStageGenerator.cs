using MemoryPairs.Models;

namespace MemoryPairs.Services;

public interface IStageGenerator
{
	Round Create(int stage, CardTheme theme);
}
