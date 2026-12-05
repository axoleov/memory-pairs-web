using System;
using System.Linq;
using MemoryPairs.Models;
using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.CompilerServices;
using Microsoft.AspNetCore.Components.Rendering;

namespace MemoryPairs.Components;

public class GameBoard : ComponentBase
{
	[Parameter]
	[EditorRequired]
	public Round Game { get; set; } = null;

	[Parameter]
	public bool Busy { get; set; }

	[Parameter]
	public EventCallback<int> Flip { get; set; }

	private string[] Faces => Game.Deck.Distinct().Order(StringComparer.Ordinal).ToArray();

	[Inject]
	private NavigationManager Nav { get; set; } = null;

	[Inject]
	private Words W { get; set; } = null;

	[Inject]
	private MeadowState State { get; set; } = null;

	protected override void BuildRenderTree(RenderTreeBuilder __builder)
	{
		__builder.OpenElement(0, "div");
		__builder.AddAttribute(1, "class", "board");
		__builder.AddAttribute(2, "style", "--columns:" + StageGenerator.Columns(Game.Deck.Length / 2));
		__builder.AddAttribute(3, "role", "group");
		__builder.AddAttribute(4, "aria-label", W["Game board"]);
		for (int i = 0; i < Game.Deck.Length; i++)
		{
			string text = Game.Deck[i];
			__builder.OpenComponent<Card>(5);
			__builder.AddComponentParameter(6, "Index", RuntimeHelpers.TypeCheck(i));
			__builder.AddComponentParameter(7, "Face", RuntimeHelpers.TypeCheck(text));
			__builder.AddComponentParameter(8, "Shown", RuntimeHelpers.TypeCheck(Game.Peek || Game.Matched[i] || Game.First == i || Game.Second == i || Game.Hint == text));
			__builder.AddComponentParameter(9, "Matched", RuntimeHelpers.TypeCheck(Game.Matched[i]));
			__builder.AddComponentParameter(10, "Hinted", RuntimeHelpers.TypeCheck(Game.Hint == text));
			__builder.AddComponentParameter(11, "Locked", RuntimeHelpers.TypeCheck(Game.Paused || Game.Peek || Game.Second >= 0 || Busy));
			__builder.AddComponentParameter(12, "Symbols", RuntimeHelpers.TypeCheck(State.Data.Settings.Symbols));
			__builder.AddComponentParameter(13, "PairSymbol", RuntimeHelpers.TypeCheck(Array.IndexOf(Faces, text) + 1));
			__builder.AddComponentParameter(14, "Back", RuntimeHelpers.TypeCheck(State.Player.Back));
			__builder.AddComponentParameter(15, "Flip", RuntimeHelpers.TypeCheck(EventCallback.Factory.Create(this, Flip)));
			__builder.CloseComponent();
		}
		__builder.CloseElement();
	}
}
