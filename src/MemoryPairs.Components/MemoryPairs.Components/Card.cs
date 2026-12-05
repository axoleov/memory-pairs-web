using System;
using System.Threading.Tasks;
using MemoryPairs.Models;
using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.CompilerServices;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace MemoryPairs.Components;

public class Card : ComponentBase
{
	[Parameter]
	public int Index { get; set; }

	[Parameter]
	public string Face { get; set; } = "";

	[Parameter]
	public bool Shown { get; set; }

	[Parameter]
	public bool Matched { get; set; }

	[Parameter]
	public bool Hinted { get; set; }

	[Parameter]
	public bool Locked { get; set; }

	[Parameter]
	public bool Symbols { get; set; }

	[Parameter]
	public int PairSymbol { get; set; }

	[Parameter]
	public CardBack Back { get; set; }

	[Parameter]
	public EventCallback<int> Flip { get; set; }

	private string Label => W.Format("Card {0}", Index + 1) + ", " + (Matched ? (W["Matched"] + " ") : "") + (Shown ? Face : W["Face down"]) + (Hinted ? (", " + W["Hint"]) : "");

	[Inject]
	private NavigationManager Nav { get; set; } = null;

	[Inject]
	private Words W { get; set; } = null;

	[Inject]
	private MeadowState State { get; set; } = null;

	protected override void BuildRenderTree(RenderTreeBuilder __builder)
	{
		__builder.OpenElement(0, "button");
		__builder.AddAttribute(1, "type", "button");
		__builder.AddAttribute(2, "class", "card " + (Shown ? "up" : "") + " " + (Matched ? "matched" : "") + " " + (Hinted ? "hinted" : ""));
		__builder.AddAttribute(3, "aria-label", Label);
		__builder.AddAttribute(4, "aria-disabled", Locked || Matched);
		__builder.AddAttribute(5, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Func<Task>)Click));
		__builder.OpenElement(6, "span");
		__builder.AddAttribute(7, "class", "flipper");
		__builder.AddAttribute(8, "aria-hidden", "true");
		__builder.OpenElement(9, "span");
		__builder.AddAttribute(10, "class", "card-back back-" + Back);
		__builder.OpenComponent<Glyph>(11);
		RenderTreeBuilder renderTreeBuilder = __builder;
		string value;
		if (Back == CardBack.Stars)
		{
			value = "star";
		}
		else
		{
			value = ((Back == CardBack.Waves) ? "map" : "leaf");
		}
		renderTreeBuilder.AddComponentParameter(12, "Name", RuntimeHelpers.TypeCheck(value));
		__builder.CloseComponent();
		__builder.CloseElement();
		__builder.AddMarkupContent(13, "\n    ");
		__builder.OpenElement(14, "span");
		__builder.AddAttribute(15, "class", "card-front");
		__builder.OpenElement(16, "span");
		__builder.AddContent(17, Face);
		__builder.CloseElement();
		if (Matched)
		{
			__builder.AddMarkupContent(18, "<small>✓</small>");
		}
		else if (Symbols)
		{
			__builder.OpenElement(19, "small");
			__builder.AddContent(20, PairSymbol);
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
	}

	private Task Click()
	{
		return (Locked || Matched) ? Task.CompletedTask : Flip.InvokeAsync(Index);
	}
}
