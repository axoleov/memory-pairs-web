using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text.Json;
using MemoryPairs.Models;

namespace MemoryPairs.Services;

public static class DataRules
{
	public static bool ValidName(string? name)
	{
		return name != null && name == name.Trim() && new StringLengthAttribute(16)
		{
			MinimumLength = 2
		}.IsValid(name) && new RegularExpressionAttribute("[\\p{L}][\\p{L} \\-]*").IsValid(name);
	}

	public static void Check([DoesNotReturnIf(false)] bool valid)
	{
		if (!valid)
		{
			throw new InvalidDataException("Invalid meadow data.");
		}
	}

	public static void ValidateSettings(GameSettings s)
	{
		int num;
		if (Enum.IsDefined(s.Theme))
		{
			int effects = s.Effects;
			if (effects >= 0 && effects <= 100)
			{
				effects = s.Music;
				num = ((effects >= 0 && effects <= 100) ? 1 : 0);
				goto IL_0036;
			}
		}
		num = 0;
		goto IL_0036;
		IL_0036:
		bool flag = (byte)num != 0;
		bool flag2 = flag;
		if (flag2)
		{
			int effects = s.TextSize;
			bool flag3 = ((effects == 100 || effects == 115 || effects == 130) ? true : false);
			flag2 = flag3;
		}
		bool flag4 = flag2;
		if (flag4)
		{
			string language = s.Language;
			bool flag3 = ((language == "en" || language == "es") ? true : false);
			flag4 = flag3;
		}
		Check(flag4);
	}

	public static void Validate(Meadow d)
	{
		int valid;
		if (d.Version == 1)
		{
			List<Player> players = d.Players;
			if (players != null)
			{
				int count = players.Count;
				if (count >= 1 && count <= 8)
				{
					valid = ((d.Settings != null) ? 1 : 0);
					goto IL_004b;
				}
			}
		}
		valid = 0;
		goto IL_004b;
		IL_004b:
		Check((byte)valid != 0);
		ValidateSettings(d.Settings);
		Check(d.Players.Select((Player player) => player?.Id).Distinct().Count() == d.Players.Count && d.Players.Any((Player player) => player?.Id == d.Active));
		foreach (Player p in d.Players)
		{
			Check(p != null && p.Id != Guid.Empty && ValidName(p.Nickname) && Catalog.Avatars.Contains(p.Avatar));
			Check(Enum.IsDefined(p.Accent) && Enum.IsDefined(p.Back) && Enum.IsDefined(p.Theme));
			int count = p.Hints;
			int valid2;
			if (count >= 0 && count <= 99)
			{
				count = p.Shuffles;
				if (count >= 0 && count <= 99)
				{
					count = p.Peeks;
					valid2 = ((count >= 0 && count <= 99) ? 1 : 0);
					goto IL_01e4;
				}
			}
			valid2 = 0;
			goto IL_01e4;
			IL_01e4:
			Check((byte)valid2 != 0);
			Check(p.Unlocked >= 1 && p.Stars != null && p.Stars.Count == p.Unlocked - 1 && p.Stars.All((KeyValuePair<int, int> k) =>
			{
				int result;
				if (k.Key >= 1 && k.Key < p.Unlocked)
				{
					int value = k.Value;
					result = ((value >= 1 && value <= 3) ? 1 : 0);
				}
				else
				{
					result = 0;
				}
				return (byte)result != 0;
			}));
			List<Result> history = p.History;
			Check(history != null && history.Count <= 250);
			foreach (Result item in p.History)
			{
				Check(ValidResult(item, p.Unlocked));
			}
			Round g = p.Game;
			if (g == null)
			{
				continue;
			}
			Check(g.Stage >= 1 && g.Stage <= p.Unlocked && Enum.IsDefined(g.Theme));
			int length = StageGenerator.Pairs(g.Stage) * 2;
			string[] deck = g.Deck;
			int valid3;
			if (deck != null && deck.Length == length)
			{
				bool[] matched = g.Matched;
				valid3 = ((matched != null && matched.Length == length) ? 1 : 0);
			}
			else
			{
				valid3 = 0;
			}
			Check((byte)valid3 != 0);
			string[] deck2 = new StageGenerator().Create(g.Stage, g.Theme).Deck;
			Check(g.Deck.Order(StringComparer.Ordinal).SequenceEqual(deck2.Order(StringComparer.Ordinal)));
			IEnumerable<IGrouping<string, int>> source = from i in Enumerable.Range(0, length)
				group i by g.Deck[i];
			Check(source.All((IGrouping<string, int> group) => group.Select((int i) => g.Matched[i]).Distinct().Count() == 1));
			int valid4;
			if (ValidIndex(g.First) && ValidIndex(g.Second))
			{
				count = g.RevealMs;
				valid4 = ((count >= 0 && count <= 3000) ? 1 : 0);
			}
			else
			{
				valid4 = 0;
			}
			Check((byte)valid4 != 0);
			Check(g.Second == -1 || (g.First >= 0 && g.First != g.Second && g.Deck[g.First] != g.Deck[g.Second] && g.RevealMs > 0));
			Check(g.Hint == null || (g.Deck.Contains(g.Hint) && g.RevealMs > 0 && g.First == -1));
			Check(!g.Peek || (g.RevealMs > 0 && g.First == -1 && g.Hint == null));
			int num = g.Matched.Count((bool x) => x) / 2;
			int valid5;
			if (g.Combo >= 0 && g.Combo <= num && g.Points >= 0 && g.Points <= 800 * num && g.Moves >= num && g.Moves < 2147483646)
			{
				long elapsedMs = g.ElapsedMs;
				valid5 = ((elapsedMs >= 0 && elapsedMs < 3155760000000L) ? 1 : 0);
			}
			else
			{
				valid5 = 0;
			}
			Check((byte)valid5 != 0);
			Check(g.Finish != null == (num * 2 == length));
			Result finish = g.Finish;
			if ((object)finish != null)
			{
				Check(ValidResult(finish, p.Unlocked) && finish.Stage == g.Stage && finish == new ScoreService().Finish(g, finish.Date) && p.Stars.ContainsKey(g.Stage));
			}
			bool ValidIndex(int i)
			{
				return i == -1 || ((uint)i < length && !g.Matched[i]);
			}
		}
	}

	private static bool ValidResult(Result? r, int unlocked)
	{
		int result;
		if (r != null && r.Stage >= 1 && r.Stage < unlocked)
		{
			int points = r.Points;
			if (points >= 100 && points <= 14460)
			{
				points = r.Stars;
				if (points >= 1 && points <= 3 && r.Moves >= StageGenerator.Pairs(r.Stage))
				{
					long milliseconds = r.Milliseconds;
					if (milliseconds >= 0 && milliseconds < 3155760000000L)
					{
						result = ((r.Date.Year >= 2000) ? 1 : 0);
						goto IL_0084;
					}
				}
			}
		}
		result = 0;
		goto IL_0084;
		IL_0084:
		return (byte)result != 0;
	}

	public static Meadow Read(byte[] bytes)
	{
		Meadow meadow = JsonSerializer.Deserialize(bytes, MeadowJson.Default.Meadow) ?? throw new InvalidDataException();
		Validate(meadow);
		return meadow;
	}
}
