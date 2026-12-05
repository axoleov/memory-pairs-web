using System;
using System.Threading.Tasks;
using MemoryPairs.Models;

namespace MemoryPairs.Services;

public interface IProfileService
{
	Task<bool> SelectAsync(Guid id);

	Task<bool> SaveProfileAsync(bool create, string name, string avatar, Accent accent, CardBack back, CardTheme theme);
}
