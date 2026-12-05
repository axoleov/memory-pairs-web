using System.Threading.Tasks;
using MemoryPairs.Models;

namespace MemoryPairs.Services;

public interface IThemeService
{
	ValueTask ApplyAsync(GameSettings settings, Accent accent);
}
