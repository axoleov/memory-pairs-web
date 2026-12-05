using System;
using MemoryPairs.Models;

namespace MemoryPairs.Services;

public sealed class ScoreService : IScoreService
{
	public int MatchPoints(int combo, bool bonus)
	{
		return 100 * Math.Clamp(combo, 1, 4) * ((!bonus) ? 1 : 2);
	}

	public Result Finish(Round game, DateTimeOffset now)
	{
		int num = game.Deck.Length / 2;
		int num2 = Math.Max(0, game.Moves - num);
		int num3 = Math.Max(0, 40 - Math.Min(40, num2) * 4);
		int num4 = (int)Math.Max(0L, 20 - game.ElapsedMs / (1000 * num));
		return new Result(now, game.Stage, game.Points + num3 + num4, (num2 <= num / 2) ? 3 : ((num2 > num * 2) ? 1 : 2), game.Moves, game.ElapsedMs);
	}
}
