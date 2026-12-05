using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using MemoryPairs.Models;
using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.CompilerServices;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace MemoryPairs.Components.Pages;

[Route("/game")]
public class Game : ComponentBase, IAsyncDisposable
{
	private readonly CancellationTokenSource stop = new CancellationTokenSource();

	private readonly Stopwatch clock = new Stopwatch();

	private Task? ticking;

	private bool busy;

	private string message = "Find two friends.";

	private string mood = "calm";

	[Inject]
	private IAudioService Audio { get; set; } = null;

	[Inject]
	private IGameEngine Engine { get; set; } = null;

	[Inject]
	private NavigationManager Nav { get; set; } = null;

	[Inject]
	private Words W { get; set; } = null;

	[Inject]
	private MeadowState State { get; set; } = null;

	protected override void BuildRenderTree(RenderTreeBuilder __builder)
	{
		Round game = State.Player.Game;
		if (game == null)
		{
			return;
		}
		__builder.OpenElement(0, "p");
		__builder.AddAttribute(1, "class", "eyebrow");
		__builder.OpenComponent<Glyph>(2);
		__builder.AddComponentParameter(3, "Name", "leaf");
		__builder.CloseComponent();
		__builder.AddContent(4, " ");
		__builder.AddContent(5, W[StageGenerator.Bonus(game.Stage) ? "Bonus round" : "Memory Meadow"]);
		__builder.CloseElement();
		__builder.AddMarkupContent(6, "\n");
		__builder.OpenElement(7, "div");
		__builder.AddAttribute(8, "class", "section-title");
		__builder.OpenElement(9, "h1");
		__builder.AddContent(10, W.Format("Stage {0}", game.Stage));
		__builder.CloseElement();
		if (!game.Paused && game.Finish == null)
		{
			__builder.OpenElement(11, "button");
			__builder.AddAttribute(12, "class", "quiet");
			__builder.AddAttribute(13, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Func<Task>)Pause));
			__builder.OpenComponent<Glyph>(14);
			__builder.AddComponentParameter(15, "Name", "pause");
			__builder.CloseComponent();
			__builder.AddContent(16, W["Pause"]);
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.AddMarkupContent(17, "\n");
		__builder.OpenComponent<HudBar>(18);
		__builder.AddComponentParameter(19, "Game", RuntimeHelpers.TypeCheck(game));
		__builder.CloseComponent();
		if (game.Paused && game.Finish == null)
		{
			__builder.OpenElement(20, "section");
			__builder.AddAttribute(21, "class", "panel pause");
			__builder.OpenComponent<Fox>(22);
			__builder.CloseComponent();
			__builder.OpenElement(23, "h2");
			__builder.AddContent(24, W["Take a little break"]);
			__builder.CloseElement();
			__builder.OpenElement(25, "button");
			__builder.AddAttribute(26, "class", "primary");
			__builder.AddAttribute(27, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Func<Task>)Resume));
			__builder.AddContent(28, W["Resume"]);
			__builder.CloseElement();
			__builder.AddMarkupContent(29, "\n");
			__builder.OpenElement(30, "button");
			__builder.AddAttribute(31, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Func<Task>)Restart));
			__builder.AddContent(32, W["Restart stage"]);
			__builder.CloseElement();
			__builder.CloseElement();
		}
		else
		{
			__builder.OpenElement(33, "div");
			__builder.AddAttribute(34, "class", "play-area");
			__builder.OpenElement(35, "aside");
			__builder.AddAttribute(36, "class", "pip");
			__builder.OpenComponent<Fox>(37);
			__builder.AddComponentParameter(38, "Mood", RuntimeHelpers.TypeCheck(mood));
			__builder.CloseComponent();
			__builder.OpenElement(39, "p");
			__builder.AddAttribute(40, "role", "status");
			__builder.AddContent(41, W[game.Peek ? "Take a peek!" : message]);
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.AddMarkupContent(42, "\n");
			__builder.OpenComponent<GameBoard>(43);
			__builder.AddComponentParameter(44, "Game", RuntimeHelpers.TypeCheck(game));
			__builder.AddComponentParameter(45, "Flip", RuntimeHelpers.TypeCheck(EventCallback.Factory.Create((object)this, (Func<int, Task>)Flip)));
			__builder.AddComponentParameter(46, "Busy", RuntimeHelpers.TypeCheck(busy));
			__builder.CloseComponent();
			__builder.CloseElement();
			__builder.AddMarkupContent(47, "\n");
			__builder.OpenElement(48, "div");
			__builder.AddAttribute(49, "class", "power-bar");
			Booster[] values = Enum.GetValues<Booster>();
			for (int i = 0; i < values.Length; i++)
			{
				Booster power = values[i];
				if (1 == 0)
				{
				}
				int num = power switch
				{
					Booster.Hint => State.Player.Hints, 
					Booster.Shuffle => State.Player.Shuffles, 
					_ => State.Player.Peeks, 
				};
				if (1 == 0)
				{
				}
				int num2 = num;
				__builder.OpenElement(50, "button");
				__builder.AddAttribute(51, "disabled", busy || num2 == 0 || game.First >= 0 || game.RevealMs > 0 || game.Finish != null);
				__builder.AddAttribute(52, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => Use(power)));
				__builder.AddContent(53, W[(power == Booster.Peek) ? "Extra peek" : power.ToString()]);
				__builder.AddContent(54, " ");
				__builder.OpenElement(55, "b");
				__builder.AddMarkupContent(56, "×");
				__builder.AddContent(57, num2);
				__builder.CloseElement();
				__builder.CloseElement();
			}
			__builder.CloseElement();
		}
		Result finish = game.Finish;
		if ((object)finish != null)
		{
			__builder.OpenComponent<StageCompleteDialog>(58);
			__builder.AddComponentParameter(59, "Result", RuntimeHelpers.TypeCheck(finish));
			__builder.AddComponentParameter(60, "Next", RuntimeHelpers.TypeCheck(EventCallback.Factory.Create((object)this, (Func<Task>)Next)));
			__builder.CloseComponent();
		}
	}

	protected override async Task OnInitializedAsync()
	{
		bool flag = State.Player.Game == null;
		bool flag2 = flag;
		if (flag2)
		{
			flag2 = !(await State.StartAsync(State.Player.Unlocked));
		}
		if (!flag2)
		{
			State.Changed += Refresh;
			clock.Start();
			ticking = TickAsync();
		}
	}

	private void Refresh()
	{
		InvokeAsync((Action)StateHasChanged);
	}

	private async Task TickAsync()
	{
		using PeriodicTimer timer = new PeriodicTimer(TimeSpan.FromMilliseconds(500L));
		try
		{
			while (await timer.WaitForNextTickAsync(stop.Token))
			{
				int delta = (int)Math.Min(5000L, clock.ElapsedMilliseconds);
				clock.Restart();
				Round game = State.Player.Game;
				if (game == null || game.Paused || (object)game.Finish != null || busy)
				{
					continue;
				}
				await State.EditAsync((Meadow d) =>
				{
					if (!stop.IsCancellationRequested)
					{
						Round game2 = d.Current.Game;
						if (game2 != null)
						{
							Engine.Advance(game2, delta);
						}
					}
				});
				if (!stop.IsCancellationRequested)
				{
					await InvokeAsync((Action)StateHasChanged);
				}
			}
		}
		catch (OperationCanceledException) when (stop.IsCancellationRequested)
		{
		}
	}

	private async Task Flip(int index)
	{
		if (busy)
		{
			return;
		}
		busy = true;
		try
		{
			Turn turn = Turn.Ignored;
			if (!(await State.EditAsync((Meadow d) =>
			{
				turn = Engine.Flip(d.Current, index, DateTimeOffset.UtcNow);
			})))
			{
				return;
			}
			if (1 == 0)
			{
			}
			(string, string) tuple;
			switch (turn)
			{
			case Turn.Miss:
				tuple = ("Nice try! Remember those pictures.", "calm");
				break;
			case Turn.Match:
			case Turn.Complete:
				tuple = ("A pair! Great remembering!", "happy");
				break;
			default:
				tuple = ("Where is its friend?", "calm");
				break;
			}
			if (1 == 0)
			{
			}
			(message, mood) = tuple;
			if (turn != Turn.Ignored)
			{
				IAudioService audio = Audio;
				if (1 == 0)
				{
				}
				string cue = turn switch
				{
					Turn.Miss => "miss", 
					Turn.Match => "match", 
					Turn.Complete => "complete", 
					_ => "flip", 
				};
				if (1 == 0)
				{
				}
				await audio.PlayAsync(cue, State.Player.Game.Finish?.Stars ?? State.Player.Game.Combo);
			}
		}
		finally
		{
			busy = false;
		}
	}

	private async Task Use(Booster b)
	{
		if (busy)
		{
			return;
		}
		busy = true;
		try
		{
			bool used = false;
			if (await State.EditAsync((Meadow d) =>
			{
				used = Engine.Use(d.Current, b);
			}) & used)
			{
				message = ((b == Booster.Shuffle) ? "A fresh arrangement!" : "Look for the friends!");
				await Audio.PlayAsync("sparkle");
			}
		}
		finally
		{
			busy = false;
		}
	}

	private Task<bool> Pause()
	{
		return State.PauseAsync();
	}

	private async Task Resume()
	{
		clock.Restart();
		await State.EditAsync((Meadow d) =>
		{
			d.Current.Game.Paused = false;
		});
	}

	private async Task Restart()
	{
		clock.Restart();
		await State.StartAsync(State.Player.Game.Stage, restart: true);
		message = "Find two friends.";
		mood = "calm";
	}

	private async Task Next()
	{
		clock.Restart();
		await State.StartAsync(Math.Min(State.Player.Unlocked, State.Player.Game.Stage + 1), restart: true);
		message = "Find two friends.";
		mood = "calm";
	}

	public async ValueTask DisposeAsync()
	{
		State.Changed -= Refresh;
		await stop.CancelAsync();
		if (ticking != null)
		{
			await ticking;
		}
		await State.PauseAsync();
		stop.Dispose();
	}
}
