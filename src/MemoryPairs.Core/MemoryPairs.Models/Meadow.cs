using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;

namespace MemoryPairs.Models;

public sealed class Meadow
{
	[JsonRequired]
	public int Version { get; set; } = 1;

	[JsonRequired]
	public GameSettings Settings { get; set; } = new GameSettings();

	[JsonRequired]
	public List<Player> Players { get; set; }

	[JsonRequired]
	public Guid Active { get; set; }

	[JsonIgnore]
	public Player Current => Players.Single((Player p) => p.Id == Active);

	public static Meadow Fresh()
	{
		Meadow meadow = new Meadow();
		meadow.Active = meadow.Players[0].Id;
		return meadow;
	}

	public Meadow()
	{
		int num = 1;
		List<Player> list = new List<Player>(num);
		CollectionsMarshal.SetCount(list, num);
		CollectionsMarshal.AsSpan(list)[0] = new Player();
		Players = list;

	}
}
