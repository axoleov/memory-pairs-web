using System;
using MemoryPairs.Models;

namespace MemoryPairs.Services;

public interface IScoreService
{
	int MatchPoints(int combo, bool bonus);

	Result Finish(Round game, DateTimeOffset now);
}
