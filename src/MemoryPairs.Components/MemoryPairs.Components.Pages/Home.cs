using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MemoryPairs.Models;
using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace MemoryPairs.Components.Pages;

[Route("/")]
public class Home : ComponentBase
{
	private bool InProgress
	{
		get
		{
			Round game = State.Player.Game;
			return game != null && (object)game.Finish == null;
		}
	}

	private int Stage => InProgress ? State.Player.Game.Stage : State.Player.Unlocked;

	[Inject]
	private NavigationManager Nav { get; set; } = null;

	[Inject]
	private Words W { get; set; } = null;

	[Inject]
	private MeadowState State { get; set; } = null;

	protected override void BuildRenderTree(RenderTreeBuilder __builder)
	{
		__builder.OpenElement(0, "div");
		__builder.AddAttribute(1, "class", "intro");
		__builder.OpenElement(2, "p");
		__builder.AddAttribute(3, "class", "eyebrow");
		__builder.OpenComponent<Glyph>(4);
		__builder.AddComponentParameter(5, "Name", "leaf");
		__builder.CloseComponent();
		__builder.AddContent(6, " ");
		__builder.AddContent(7, W["Memory Meadow"]);
		__builder.CloseElement();
		__builder.OpenElement(8, "h1");
		__builder.AddContent(9, W.Format("Hello, {0}!", State.Player.Nickname));
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(10, "\n");
		__builder.OpenElement(11, "section");
		__builder.AddAttribute(12, "class", "hero");
		__builder.OpenElement(13, "div");
		__builder.AddAttribute(14, "class", "hero-copy");
		__builder.OpenElement(15, "p");
		__builder.AddAttribute(16, "class", "eyebrow");
		__builder.AddContent(17, W["Your adventure"]);
		__builder.CloseElement();
		__builder.OpenElement(18, "h2");
		__builder.AddContent(19, W["Into the meadow"]);
		__builder.CloseElement();
		__builder.OpenElement(20, "p");
		__builder.AddContent(21, W["Find matching pairs with Pip the fox."]);
		__builder.CloseElement();
		__builder.AddMarkupContent(22, "\n");
		__builder.OpenElement(23, "button");
		__builder.AddAttribute(24, "class", "primary");
		__builder.AddAttribute(25, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Func<Task>)Play));
		__builder.OpenComponent<Glyph>(26);
		__builder.AddComponentParameter(27, "Name", "play");
		__builder.CloseComponent();
		__builder.AddContent(28, W[InProgress ? "Continue playing" : "Play stage"]);
		__builder.AddContent(29, " ");
		__builder.AddContent(30, Stage);
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.OpenComponent<MeadowScene>(31);
		__builder.CloseComponent();
		__builder.CloseElement();
		__builder.AddMarkupContent(32, "\n");
		__builder.OpenElement(33, "div");
		__builder.AddAttribute(34, "class", "section-title");
		__builder.OpenElement(35, "h2");
		__builder.AddContent(36, W["Your meadow"]);
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(37, "\n");
		__builder.OpenElement(38, "div");
		__builder.AddAttribute(39, "class", "tiles");
		__builder.OpenElement(40, "a");
		__builder.AddAttribute(41, "class", "tile");
		__builder.AddAttribute(42, "href", "/map");
		__builder.OpenElement(43, "span");
		__builder.AddAttribute(44, "class", "tile-icon mint");
		__builder.OpenComponent<Glyph>(45);
		__builder.AddComponentParameter(46, "Name", "map");
		__builder.CloseComponent();
		__builder.CloseElement();
		__builder.OpenElement(47, "div");
		__builder.OpenElement(48, "h3");
		__builder.AddContent(49, W["Stage map"]);
		__builder.CloseElement();
		__builder.OpenElement(50, "p");
		__builder.AddContent(51, W.Format("Stage {0} unlocked", State.Player.Unlocked));
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.OpenComponent<Glyph>(52);
		__builder.AddComponentParameter(53, "Name", "next");
		__builder.CloseComponent();
		__builder.CloseElement();
		__builder.AddMarkupContent(54, "\n");
		__builder.OpenElement(55, "a");
		__builder.AddAttribute(56, "class", "tile");
		__builder.AddAttribute(57, "href", "/history");
		__builder.OpenElement(58, "span");
		__builder.AddAttribute(59, "class", "tile-icon honey");
		__builder.OpenComponent<Glyph>(60);
		__builder.AddComponentParameter(61, "Name", "star");
		__builder.CloseComponent();
		__builder.CloseElement();
		__builder.OpenElement(62, "div");
		__builder.OpenElement(63, "h3");
		__builder.AddContent(64, W["Score history"]);
		__builder.CloseElement();
		__builder.OpenElement(65, "p");
		__builder.AddContent(66, W.Format("{0} stars collected", ((IEnumerable<int>)State.Player.Stars.Values).Sum((Func<int, long>)((int x) => x))));
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.OpenComponent<Glyph>(67);
		__builder.AddComponentParameter(68, "Name", "next");
		__builder.CloseComponent();
		__builder.CloseElement();
		__builder.AddMarkupContent(69, "\n");
		__builder.OpenElement(70, "a");
		__builder.AddAttribute(71, "class", "tile");
		__builder.AddAttribute(72, "href", "/profile");
		__builder.OpenElement(73, "span");
		__builder.AddAttribute(74, "class", "tile-icon peach");
		__builder.AddContent(75, State.Player.Avatar);
		__builder.CloseElement();
		__builder.OpenElement(76, "div");
		__builder.OpenElement(77, "h3");
		__builder.AddContent(78, W["My profile"]);
		__builder.CloseElement();
		__builder.OpenElement(79, "p");
		__builder.AddContent(80, W["Choose your play style"]);
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.OpenComponent<Glyph>(81);
		__builder.AddComponentParameter(82, "Name", "next");
		__builder.CloseComponent();
		__builder.CloseElement();
		__builder.CloseElement();
	}

	private async Task Play()
	{
		if (await State.StartAsync(Stage))
		{
			Nav.NavigateTo("/game");
		}
	}
}
