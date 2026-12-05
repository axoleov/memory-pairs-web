using System;
using MemoryPairs.Models;

namespace MemoryPairs.Services;

public interface IGameEngine
{
	Turn Flip(Player player, int index, DateTimeOffset now);

	void Advance(Round game, int milliseconds);

	bool Use(Player player, Booster power);
}
