using System;
using System.Linq;
using System.Threading.Tasks;
using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using __Blazor.MemoryPairs.Components.Pages.Map;

namespace MemoryPairs.Components.Pages;

[Route("/map")]
public class Map : ComponentBase
{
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
		__builder.AddComponentParameter(3, "Name", "map");
		__builder.CloseComponent();
		__builder.AddContent(4, " ");
		__builder.AddContent(5, W["Memory Meadow"]);
		__builder.CloseElement();
		__builder.OpenElement(6, "h1");
		__builder.AddContent(7, W["Stage map"]);
		__builder.CloseElement();
		__builder.AddMarkupContent(8, "\n");
		__builder.OpenElement(9, "p");
		__builder.AddContent(10, W.Format("Stage {0} unlocked", State.Player.Unlocked));
		__builder.AddMarkupContent(11, " · ");
		__builder.AddContent(12, W["Every fifth stage is a bonus round."]);
		__builder.CloseElement();
		__builder.AddMarkupContent(13, "\n");
		__builder.OpenElement(14, "div");
		__builder.AddAttribute(15, "class", "trail");
		__builder.AddAttribute(16, "tabindex", "0");
		__builder.AddAttribute(17, "aria-label", W["Stage map"]);
		TypeInference.CreateVirtualize_0(__builder, 18, 19, Load, 20, 92f, 21, 4, 22, (int stage) => (RenderTreeBuilder renderTreeBuilder) =>
		{
			renderTreeBuilder.OpenElement(23, "div");
			renderTreeBuilder.AddAttribute(24, "class", "stop offset-" + stage % 4);
			renderTreeBuilder.OpenElement(25, "button");
			renderTreeBuilder.AddAttribute(26, "disabled", stage > State.Player.Unlocked);
			renderTreeBuilder.AddAttribute(27, "class", "stage-node " + ((stage == State.Player.Unlocked) ? "current" : ""));
			renderTreeBuilder.AddAttribute(28, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => Open(stage)));
			renderTreeBuilder.OpenElement(29, "span");
			renderTreeBuilder.AddAttribute(30, "class", "medallion");
			RenderTreeBuilder renderTreeBuilder2 = renderTreeBuilder;
			string textContent = ((stage > State.Player.Unlocked) ? "◇" : (StageGenerator.Bonus(stage) ? "✦" : "❧"));
			renderTreeBuilder2.AddContent(31, textContent);
			renderTreeBuilder.CloseElement();
			renderTreeBuilder.AddMarkupContent(32, "\n");
			renderTreeBuilder.OpenElement(33, "span");
			renderTreeBuilder.OpenElement(34, "strong");
			renderTreeBuilder.AddContent(35, W.Format("Stage {0}", stage));
			renderTreeBuilder.CloseElement();
			renderTreeBuilder.OpenElement(36, "small");
			renderTreeBuilder.AddContent(37, (stage > State.Player.Unlocked) ? W["Locked"] : (State.Player.Stars.TryGetValue(stage, out var value) ? new string('★', value) : W["Play next"]));
			renderTreeBuilder.CloseElement();
			renderTreeBuilder.CloseElement();
			renderTreeBuilder.CloseElement();
			renderTreeBuilder.CloseElement();
		});
		__builder.CloseElement();
	}

	private ValueTask<ItemsProviderResult<int>> Load(ItemsProviderRequest request)
	{
		int num = (int)Math.Min(2147483647L, (long)State.Player.Unlocked + 12L);
		int count = Math.Clamp(num - request.StartIndex, 0, request.Count);
		return ValueTask.FromResult(new ItemsProviderResult<int>(Enumerable.Range(request.StartIndex + 1, count), num));
	}

	private async Task Open(int stage)
	{
		if (await State.StartAsync(stage))
		{
			Nav.NavigateTo("/game");
		}
	}
}
