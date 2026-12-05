using System;
using System.Linq;
using MemoryPairs.Models;
using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace MemoryPairs.Components;

public class HudBar : ComponentBase
{
	[Parameter]
	[EditorRequired]
	public Round Game { get; set; } = null;

	[Inject]
	private NavigationManager Nav { get; set; } = null;

	[Inject]
	private Words W { get; set; } = null;

	[Inject]
	private MeadowState State { get; set; } = null;

	protected override void BuildRenderTree(RenderTreeBuilder __builder)
	{
		__builder.OpenElement(0, "div");
		__builder.AddAttribute(1, "class", "hud");
		__builder.OpenElement(2, "div");
		__builder.OpenElement(3, "span");
		__builder.AddContent(4, W["Pairs"]);
		__builder.CloseElement();
		__builder.OpenElement(5, "strong");
		__builder.AddContent(6, Game.Matched.Count((bool x) => x) / 2);
		__builder.AddContent(7, " / ");
		__builder.AddContent(8, Game.Deck.Length / 2);
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(9, "\n");
		__builder.OpenElement(10, "div");
		__builder.OpenElement(11, "span");
		__builder.AddContent(12, W["Moves"]);
		__builder.CloseElement();
		__builder.OpenElement(13, "strong");
		__builder.AddContent(14, Game.Moves);
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.OpenElement(15, "div");
		__builder.OpenElement(16, "span");
		__builder.AddContent(17, W["Points"]);
		__builder.CloseElement();
		__builder.OpenElement(18, "strong");
		__builder.AddContent(19, Game.Points);
		__builder.CloseElement();
		__builder.CloseElement();
		if (State.Data.Settings.Timer)
		{
			__builder.OpenElement(20, "div");
			__builder.OpenElement(21, "span");
			__builder.AddContent(22, W["Time"]);
			__builder.CloseElement();
			__builder.OpenElement(23, "strong");
			__builder.AddContent(24, TimeSpan.FromMilliseconds(Game.ElapsedMs).ToString("m\\:ss"));
			__builder.CloseElement();
			__builder.CloseElement();
		}
		__builder.CloseElement();
		if (State.Data.Settings.Timer && Game.Stage > 17)
		{
			__builder.OpenElement(25, "p");
			__builder.AddAttribute(26, "class", "pace");
			__builder.AddContent(27, W.Format("Try for {0} seconds. Play on at any pace!", Math.Max(50, 140 - Math.Min(Game.Stage, 90))));
			__builder.CloseElement();
		}
	}
}
