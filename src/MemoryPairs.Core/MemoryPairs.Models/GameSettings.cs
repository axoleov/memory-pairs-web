using System.Text.Json.Serialization;

namespace MemoryPairs.Models;

public sealed class GameSettings
{
	[JsonRequired]
	public bool GuideSeen { get; set; }

	[JsonRequired]
	public Palette Theme { get; set; }

	[JsonRequired]
	public bool ReduceMotion { get; set; }

	[JsonRequired]
	public bool Symbols { get; set; }

	[JsonRequired]
	public bool Muted { get; set; }

	[JsonRequired]
	public bool Haptics { get; set; }

	[JsonRequired]
	public bool Timer { get; set; }

	[JsonRequired]
	public int Effects { get; set; } = 35;

	[JsonRequired]
	public int Music { get; set; } = 12;

	[JsonRequired]
	public int TextSize { get; set; } = 100;

	[JsonRequired]
	public string Language { get; set; } = "en";
}
