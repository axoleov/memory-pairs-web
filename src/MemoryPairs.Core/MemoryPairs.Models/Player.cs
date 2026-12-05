using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MemoryPairs.Models;

public sealed class Player
{
	public const string NamePattern = "[\\p{L}][\\p{L} \\-]*";

	[JsonRequired]
	public Guid Id { get; set; } = Guid.NewGuid();

	[Required]
	[StringLength(16, MinimumLength = 2)]
	[RegularExpression("[\\p{L}][\\p{L} \\-]*")]
	[JsonRequired]
	public string Nickname { get; set; } = "Little Fox";

	[JsonRequired]
	public string Avatar { get; set; } = "\ud83e\udd8a";

	[JsonRequired]
	public Accent Accent { get; set; }

	[JsonRequired]
	public CardBack Back { get; set; }

	[JsonRequired]
	public CardTheme Theme { get; set; }

	[JsonRequired]
	public int Unlocked { get; set; } = 1;

	[JsonRequired]
	public Dictionary<int, int> Stars { get; set; } = new Dictionary<int, int>();

	[JsonRequired]
	public List<Result> History { get; set; } = new List<Result>();

	[JsonRequired]
	public Round? Game { get; set; }

	[JsonRequired]
	public int Hints { get; set; } = 1;

	[JsonRequired]
	public int Shuffles { get; set; } = 1;

	[JsonRequired]
	public int Peeks { get; set; } = 1;
}
