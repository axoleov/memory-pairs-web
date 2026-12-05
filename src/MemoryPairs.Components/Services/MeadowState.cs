using System;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using MemoryPairs.Models;
using Microsoft.Extensions.Logging;

namespace MemoryPairs.Services;

public sealed class MeadowState(IStorageService storage, IStageGenerator stages, ILogger<MeadowState> logger) : IProfileService, ISettingsService
{
	private readonly SemaphoreSlim writer = new SemaphoreSlim(1, 1);

	public Meadow Data { get; private set; } = Meadow.Fresh();

	public Player Player => Data.Current;

	public bool Ready { get; private set; }

	public string? Error { get; private set; }

	public event Action? Changed;

	public event Action? Backgrounded;

	public async Task InitializeAsync()
	{
		await writer.WaitAsync();
		try
		{
			if (!Ready)
			{
				Meadow restored = await storage.LoadAsync();
				if (restored != null)
				{
					Data = restored;
				}
				Round game = Player.Game;
				if (game != null && (object)game.Finish == null)
				{
					game.Paused = true;
				}
				Ready = true;
				Error = null;
			}
		}
		catch
		{
			logger.LogWarning(new EventId(1001, "StorageOpen"), "Local storage could not be opened.");
			Error = "Your meadow could not be opened. Check device storage and try again.";
		}
		finally
		{
			writer.Release();
			Changed?.Invoke();
		}
	}

	public async Task<bool> EditAsync(Action<Meadow> edit)
	{
		await writer.WaitAsync();
		try
		{
			if (!Ready)
			{
				return false;
			}
			byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(Data, MeadowJson.Default.Meadow);
			Meadow next = JsonSerializer.Deserialize(bytes, MeadowJson.Default.Meadow);
			edit(next);
			await storage.SaveAsync(next);
			Data = next;
			Error = null;
			return true;
		}
		catch
		{
			logger.LogWarning(new EventId(1002, "StorageWrite"), "A local state change failed.");
			Error = "Your change could not be saved. Please try again.";
			return false;
		}
		finally
		{
			writer.Release();
			Changed?.Invoke();
		}
	}

	public Task<bool> StartAsync(int stage, bool restart = false)
	{
		return EditAsync((Meadow d) =>
		{
			Player current = d.Current;
			DataRules.Check(stage >= 1 && stage <= current.Unlocked);
			if (!restart)
			{
				Round? game = current.Game;
				if (game != null && game.Stage == stage && !(current.Game.Finish != null))
				{
					return;
				}
			}
			current.Game = stages.Create(stage, current.Theme);
		});
	}

	public Task<bool> SelectAsync(Guid id)
	{
		return EditAsync((Meadow d) =>
		{
			DataRules.Check(d.Players.Any((Player p) => p.Id == id));
			Round game = d.Current.Game;
			if (game != null)
			{
				game.Paused = true;
			}
			d.Active = id;
		});
	}

	public Task<bool> SaveProfileAsync(bool create, string name, string avatar, Accent accent, CardBack back, CardTheme theme)
	{
		return EditAsync((Meadow d) =>
		{
			DataRules.Check(DataRules.ValidName(name) && Catalog.Avatars.Contains(avatar) && Enum.IsDefined(accent) && Enum.IsDefined(back) && Enum.IsDefined(theme));
			if (create)
			{
				DataRules.Check(d.Players.Count < 8);
				Round game = d.Current.Game;
				if (game != null)
				{
					game.Paused = true;
				}
				Player player = new Player();
				d.Players.Add(player);
				d.Active = player.Id;
			}
			Player current = d.Current;
			current.Nickname = name;
			current.Avatar = avatar;
			current.Accent = accent;
			current.Back = back;
			current.Theme = theme;
		});
	}

	public Task<bool> ConfigureAsync(Action<GameSettings> edit)
	{
		return EditAsync((Meadow d) =>
		{
			edit(d.Settings);
			DataRules.ValidateSettings(d.Settings);
		});
	}

	public Task<bool> PauseAsync()
	{
		Round game = Player.Game;
		return (game != null && (object)game.Finish == null && !game.Paused) ? EditAsync((Meadow d) =>
		{
			Round game2 = d.Current.Game;
			if (game2 != null && (object)game2.Finish == null)
			{
				game2.Paused = true;
			}
		}) : Task.FromResult(result: true);
	}

	public async Task BackgroundAsync()
	{
		Backgrounded?.Invoke();
		await PauseAsync();
	}

	public async Task ReplaceAsync(Meadow? replacement)
	{
		await writer.WaitAsync();
		try
		{
			if (replacement == null)
			{
				await storage.EraseAsync();
			}
			else
			{
				DataRules.Validate(replacement);
				await storage.SaveAsync(replacement);
			}
			Data = replacement ?? Meadow.Fresh();
			Ready = true;
			Error = null;
		}
		finally
		{
			writer.Release();
			Changed?.Invoke();
		}
	}
}
