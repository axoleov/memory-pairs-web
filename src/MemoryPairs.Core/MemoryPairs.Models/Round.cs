using System;
using System.Text.Json.Serialization;

namespace MemoryPairs.Models;

public sealed class Round
{
	[JsonRequired]
	public int Stage { get; set; }

	[JsonRequired]
	public CardTheme Theme { get; set; }

	[JsonRequired]
	public string[] Deck { get; set; } = Array.Empty<string>();

	[JsonRequired]
	public bool[] Matched { get; set; } = Array.Empty<bool>();

	[JsonRequired]
	public int First { get; set; } = -1;

	[JsonRequired]
	public int Second { get; set; } = -1;

	[JsonRequired]
	public string? Hint { get; set; }

	[JsonRequired]
	public int RevealMs { get; set; }

	[JsonRequired]
	public bool Peek { get; set; }

	[JsonRequired]
	public long ElapsedMs { get; set; }

	[JsonRequired]
	public int Moves { get; set; }

	[JsonRequired]
	public int Combo { get; set; }

	[JsonRequired]
	public int Points { get; set; }

	[JsonRequired]
	public bool Paused { get; set; }

	[JsonRequired]
	public Result? Finish { get; set; }
}
