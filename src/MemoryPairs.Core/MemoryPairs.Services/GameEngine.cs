using System;
using System.Collections.Generic;
using System.Linq;
using MemoryPairs.Models;

namespace MemoryPairs.Services;

public sealed class GameEngine(IScoreService scoring) : IGameEngine
{
	public Turn Flip(Player player, int index, DateTimeOffset now)
	{
		Round game = player.Game;
		if (game == null || game.Paused || game.Finish != null || game.Peek || game.Second >= 0 || (uint)index >= game.Deck.Length || game.Matched[index] || index == game.First)
		{
			return Turn.Ignored;
		}
		game.Hint = null;
		game.RevealMs = 0;
		if (game.First < 0)
		{
			game.First = index;
			return Turn.First;
		}
		game.Moves++;
		if (game.Deck[game.First] != game.Deck[index])
		{
			game.Combo = 0;
			game.Second = index;
			game.RevealMs = 1000;
			return Turn.Miss;
		}
		game.Matched[index] = (game.Matched[game.First] = true);
		game.First = -1;
		game.Points += scoring.MatchPoints(++game.Combo, StageGenerator.Bonus(game.Stage));
		if (game.Matched.Contains(value: false))
		{
			return Turn.Match;
		}
		game.Finish = scoring.Finish(game, now);
		player.History.Add(game.Finish);
		if (player.History.Count > 250)
		{
			player.History.RemoveAt(0);
		}
		player.Stars[game.Stage] = Math.Max(player.Stars.GetValueOrDefault(game.Stage), game.Finish.Stars);
		if (game.Stage == player.Unlocked && player.Unlocked < int.MaxValue)
		{
			player.Unlocked++;
			player.Hints = Math.Min(99, player.Hints + 1);
			if (game.Stage % 2 == 0)
			{
				player.Shuffles = Math.Min(99, player.Shuffles + 1);
			}
			if (game.Stage % 3 == 0 || StageGenerator.Bonus(game.Stage))
			{
				player.Peeks = Math.Min(99, player.Peeks + 1);
			}
		}
		return Turn.Complete;
	}

	public void Advance(Round g, int milliseconds)
	{
		if (g.Paused || g.Finish != null || milliseconds <= 0)
		{
			return;
		}
		g.ElapsedMs += milliseconds;
		if (g.RevealMs == 0)
		{
			return;
		}
		g.RevealMs = Math.Max(0, g.RevealMs - milliseconds);
		if (g.RevealMs == 0)
		{
			g.Peek = false;
			g.Hint = null;
			if (g.Second >= 0)
			{
				int first = (g.Second = -1);
				g.First = first;
			}
		}
	}

	public bool Use(Player p, Booster power)
	{
		Round g = p.Game;
		if (g == null || g.Paused || g.Finish != null || g.First >= 0 || g.RevealMs > 0)
		{
			return false;
		}
		int[] array = (from i in Enumerable.Range(0, g.Deck.Length)
			where !g.Matched[i]
			select i).ToArray();
		switch (power)
		{
		case Booster.Hint:
			if (p.Hints <= 0)
			{
				break;
			}
			p.Hints--;
			g.Hint = g.Deck[array[0]];
			g.RevealMs = 1700;
			return true;
		case Booster.Peek:
			if (p.Peeks <= 0)
			{
				break;
			}
			p.Peeks--;
			g.Peek = true;
			g.RevealMs = 1800;
			return true;
		case Booster.Shuffle:
		{
			if (p.Shuffles <= 0)
			{
				break;
			}
			string[] array2 = array.Select((int i) => g.Deck[i]).ToArray();
			StageGenerator.Shuffle(array2);
			for (int num = 0; num < array2.Length; num++)
			{
				g.Deck[array[num]] = array2[num];
			}
			p.Shuffles--;
			return true;
		}
		}
		return false;
	}
}
