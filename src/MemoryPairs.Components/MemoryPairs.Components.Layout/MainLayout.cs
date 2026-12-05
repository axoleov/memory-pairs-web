using System;
using System.Threading.Tasks;
using MemoryPairs.Components.Pages;
using MemoryPairs.Models;
using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.CompilerServices;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace MemoryPairs.Components.Layout;

public class MainLayout : LayoutComponentBase, IDisposable
{
	private static readonly (string Url, string Label, string Icon)[] Links = new (string, string, string)[5]
	{
		("/", "Home", "home"),
		("/map", "Stage map", "map"),
		("/history", "Scores", "trophy"),
		("/guide", "How to play", "book"),
		("/settings", "Settings", "settings")
	};

	private bool recovery;

	private string? themeSignature;

	[Inject]
	private IJSRuntime JS { get; set; } = null;

	[Inject]
	private IThemeService Themes { get; set; } = null;

	[Inject]
	private NavigationManager Nav { get; set; } = null;

	[Inject]
	private Words W { get; set; } = null;

	[Inject]
	private MeadowState State { get; set; } = null;

	protected override void BuildRenderTree(RenderTreeBuilder __builder)
	{
		__builder.OpenElement(0, "header");
		__builder.AddAttribute(1, "class", "mast");
		__builder.OpenElement(2, "div");
		__builder.AddAttribute(3, "class", "bar");
		__builder.OpenElement(4, "a");
		__builder.AddAttribute(5, "class", "brand");
		__builder.AddAttribute(6, "href", "/");
		__builder.OpenElement(7, "span");
		__builder.AddAttribute(8, "class", "brandmark");
		__builder.OpenComponent<Glyph>(9);
		__builder.AddComponentParameter(10, "Name", "leaf");
		__builder.CloseComponent();
		__builder.CloseElement();
		__builder.AddContent(11, "Memory Pairs");
		__builder.CloseElement();
		if (State.Ready)
		{
			__builder.OpenElement(12, "a");
			__builder.AddAttribute(13, "class", "player-pill");
			__builder.AddAttribute(14, "href", "/profile");
			__builder.OpenElement(15, "span");
			__builder.AddContent(16, State.Player.Avatar);
			__builder.CloseElement();
			__builder.AddContent(17, State.Player.Nickname);
			__builder.AddContent(18, " ");
			__builder.OpenComponent<Glyph>(19);
			__builder.AddComponentParameter(20, "Name", "next");
			__builder.CloseComponent();
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.CloseElement();
		if (State.Error != null)
		{
			__builder.OpenElement(21, "p");
			__builder.AddAttribute(22, "class", "error");
			__builder.AddAttribute(23, "role", "alert");
			__builder.AddContent(24, W[State.Error]);
			__builder.CloseElement();
		}
		if (State.Ready)
		{
			__builder.OpenElement(25, "main");
			__builder.AddAttribute(26, "id", "content");
			__builder.AddAttribute(27, "class", "page-shell");
			__builder.AddContent(28, Body);
			__builder.CloseElement();
			__builder.AddMarkupContent(29, "\n    ");
			__builder.OpenElement(30, "nav");
			__builder.AddAttribute(31, "class", "dock");
			__builder.AddAttribute(32, "aria-label", W["Main navigation"]);
			(string, string, string)[] links = Links;
			for (int i = 0; i < links.Length; i++)
			{
				(string Url, string Label, string Icon) link = links[i];
				__builder.OpenComponent<NavLink>(33);
				__builder.AddComponentParameter(34, "href", link.Url);
				__builder.AddComponentParameter(35, "Match", RuntimeHelpers.TypeCheck(NavLinkMatch.All));
				__builder.AddAttribute(36, "ChildContent", (RenderFragment)((RenderTreeBuilder renderTreeBuilder) =>
				{
					renderTreeBuilder.OpenComponent<Glyph>(37);
					renderTreeBuilder.AddComponentParameter(38, "Name", RuntimeHelpers.TypeCheck(link.Icon));
					renderTreeBuilder.CloseComponent();
					renderTreeBuilder.OpenElement(39, "span");
					renderTreeBuilder.AddContent(40, W[link.Label]);
					renderTreeBuilder.CloseElement();
				}));
				__builder.CloseComponent();
			}
			__builder.CloseElement();
		}
		else if (State.Error != null)
		{
			__builder.OpenElement(41, "main");
			__builder.AddAttribute(42, "class", "page-shell");
			__builder.OpenElement(43, "div");
			__builder.AddAttribute(44, "class", "row");
			__builder.OpenElement(45, "button");
			__builder.AddAttribute(46, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Func<Task>)State.InitializeAsync));
			__builder.AddContent(47, W["Try again"]);
			__builder.CloseElement();
			__builder.AddMarkupContent(48, "\n    ");
			__builder.OpenElement(49, "button");
			__builder.AddAttribute(50, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () =>
			{
				recovery = true;
			}));
			__builder.AddContent(51, W["Parent Area"]);
			__builder.CloseElement();
			__builder.CloseElement();
			if (recovery)
			{
				__builder.OpenComponent<Parents>(52);
				__builder.CloseComponent();
			}
			__builder.CloseElement();
		}
	}

	protected override async Task OnInitializedAsync()
	{
		State.Changed += Refresh;
		await State.InitializeAsync();
		if (State.Ready && !State.Data.Settings.GuideSeen && !Nav.Uri.EndsWith("/guide"))
		{
			Nav.NavigateTo("/guide", forceLoad: false, replace: true);
		}
	}

	private void Refresh()
	{
		InvokeAsync((Action)StateHasChanged);
	}

	protected override async Task OnAfterRenderAsync(bool first)
	{
		if (State.Ready)
		{
			GameSettings s = State.Data.Settings;
			string signature = $"{s.Theme}/{s.ReduceMotion}/{s.Symbols}/{s.TextSize}/{s.Language}/{State.Player.Accent}/{s.Muted}/{s.Effects}/{s.Music}";
			if (signature != themeSignature)
			{
				themeSignature = signature;
				await Themes.ApplyAsync(s, State.Player.Accent);
			}
		}
	}

	public void Dispose()
	{
		State.Changed -= Refresh;
	}
}
