using System;
using System.Threading.Tasks;
using MemoryPairs.Models;

namespace MemoryPairs.Services;

public interface ISettingsService
{
	Task<bool> ConfigureAsync(Action<GameSettings> edit);
}
