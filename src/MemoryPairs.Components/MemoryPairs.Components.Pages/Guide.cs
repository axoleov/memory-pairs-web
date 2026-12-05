using System;
using System.Threading.Tasks;
using MemoryPairs.Models;
using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.CompilerServices;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace MemoryPairs.Components.Pages;

[Route("/guide")]
public class Guide : ComponentBase, IAsyncDisposable
{
	private int step;

	private string? message;

	private static readonly (string Title, string Text, string Art)[] Steps = new (string, string, string)[3]
	{
		("Turn a card", "Tap one card to see the picture hiding underneath.", "\ud83c\udf43"),
		("Find its friend", "Turn one more card. Look for two pictures that are the same.", "\ud83e\udd8a \ud83e\udd8a"),
		("Collect your stars", "Match every pair to earn stars and open the next stage. Take your time!", "⭐")
	};

	[Inject]
	private IJSRuntime JS { get; set; } = null;

	[Inject]
	private NavigationManager Nav { get; set; } = null;

	[Inject]
	private Words W { get; set; } = null;

	[Inject]
	private MeadowState State { get; set; } = null;

	protected override void BuildRenderTree(RenderTreeBuilder __builder)
	{
		__builder.OpenElement(0, "p");
		__builder.AddAttribute(1, "class", "eyebrow");
		__builder.OpenComponent<Glyph>(2);
		__builder.AddComponentParameter(3, "Name", "book");
		__builder.CloseComponent();
		__builder.AddContent(4, " ");
		__builder.AddContent(5, W["Pip’s field guide"]);
		__builder.CloseElement();
		__builder.AddMarkupContent(6, "\n");
		__builder.OpenElement(7, "h1");
		__builder.AddContent(8, W["How to play"]);
		__builder.CloseElement();
		__builder.AddMarkupContent(9, "\n");
		__builder.OpenElement(10, "section");
		__builder.AddAttribute(11, "class", "hero guide");
		__builder.OpenElement(12, "div");
		__builder.AddAttribute(13, "class", "hero-copy");
		__builder.OpenElement(14, "div");
		__builder.AddAttribute(15, "class", "step-count");
		__builder.AddContent(16, W.Format("Step {0} of 3", step + 1));
		__builder.CloseElement();
		__builder.OpenElement(17, "h2");
		__builder.AddContent(18, W[Steps[step].Title]);
		__builder.CloseElement();
		__builder.AddMarkupContent(19, "\n");
		__builder.OpenElement(20, "p");
		__builder.AddAttribute(21, "aria-live", "polite");
		__builder.AddContent(22, W[Steps[step].Text]);
		__builder.CloseElement();
		__builder.OpenElement(23, "div");
		__builder.AddAttribute(24, "class", "row");
		__builder.OpenElement(25, "button");
		__builder.AddAttribute(26, "class", "primary");
		__builder.AddAttribute(27, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Func<Task>)Next));
		__builder.AddContent(28, W[(step == 2) ? "Let’s play" : "Next step"]);
		__builder.AddContent(29, " ");
		__builder.OpenComponent<Glyph>(30);
		__builder.AddComponentParameter(31, "Name", "next");
		__builder.CloseComponent();
		__builder.CloseElement();
		__builder.AddMarkupContent(32, "\n");
		__builder.OpenElement(33, "button");
		__builder.AddAttribute(34, "class", "quiet");
		__builder.AddAttribute(35, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Func<Task>)Narrate));
		__builder.OpenComponent<Glyph>(36);
		__builder.AddComponentParameter(37, "Name", "sound");
		__builder.CloseComponent();
		__builder.AddContent(38, " ");
		__builder.AddContent(39, W["Listen"]);
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.OpenComponent<MeadowScene>(40);
		__builder.AddComponentParameter(41, "Mood", RuntimeHelpers.TypeCheck((step == 2) ? "happy" : "calm"));
		__builder.CloseComponent();
		__builder.CloseElement();
		if (message != null)
		{
			__builder.OpenElement(42, "p");
			__builder.AddAttribute(43, "role", "status");
			__builder.AddContent(44, W[message]);
			__builder.CloseElement();
		}
		__builder.OpenElement(45, "div");
		__builder.AddAttribute(46, "class", "guide-steps");
		for (int i = 0; i < Steps.Length; i++)
		{
			int n = i;
			__builder.OpenElement(47, "button");
			__builder.AddAttribute(48, "class", "guide-step " + ((step == i) ? "selected" : ""));
			__builder.AddAttribute(49, "aria-pressed", step == i);
			__builder.AddAttribute(50, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => Select(n)));
			__builder.OpenElement(51, "span");
			__builder.AddAttribute(52, "class", "demo");
			__builder.AddContent(53, Steps[i].Art);
			__builder.CloseElement();
			__builder.OpenElement(54, "strong");
			__builder.AddContent(55, i + 1);
			__builder.AddContent(56, ". ");
			__builder.AddContent(57, W[Steps[i].Title]);
			__builder.CloseElement();
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.AddMarkupContent(58, "\n");
		__builder.OpenElement(59, "button");
		__builder.AddAttribute(60, "class", "quiet");
		__builder.AddAttribute(61, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Func<Task>)Done));
		__builder.AddContent(62, W["Go to home"]);
		__builder.AddContent(63, " ");
		__builder.OpenComponent<Glyph>(64);
		__builder.AddComponentParameter(65, "Name", "next");
		__builder.CloseComponent();
		__builder.CloseElement();
	}

	private async Task Select(int n)
	{
		step = n;
		message = null;
		await JS.InvokeVoidAsync("meadow.stopVoice");
	}

	private async Task Next()
	{
		if (step < 2)
		{
			await Select(step + 1);
			return;
		}
		await Finish();
		MeadowState state = State;
		Round g = State.Player.Game;
		if (await state.StartAsync((g != null && (object)g.Finish == null) ? g.Stage : State.Player.Unlocked))
		{
			Nav.NavigateTo("/game");
		}
	}

	private Task<bool> Finish()
	{
		return State.ConfigureAsync((GameSettings s) =>
		{
			s.GuideSeen = true;
		});
	}

	private async Task Done()
	{
		if (await Finish())
		{
			Nav.NavigateTo("/");
		}
	}

	private async Task Narrate()
	{
		if (!(await JSRuntimeExtensions.InvokeAsync<bool>(JS, "meadow.narrate", new object[2]
		{
			W[Steps[step].Text],
			State.Data.Settings.Language
		})))
		{
			message = "Offline narration is unavailable. Read along with Pip.";
		}
	}

	public async ValueTask DisposeAsync()
	{
		try
		{
			await JS.InvokeVoidAsync("meadow.stopVoice");
		}
		catch (JSDisconnectedException)
		{
		}
	}
}
