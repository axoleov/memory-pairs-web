using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace MemoryPairs.Components.Pages;

[Route("/not-found")]
public class NotFound : ComponentBase
{
	[Inject]
	private NavigationManager Nav { get; set; } = null;

	[Inject]
	private Words W { get; set; } = null;

	[Inject]
	private MeadowState State { get; set; } = null;

	protected override void BuildRenderTree(RenderTreeBuilder __builder)
	{
		__builder.OpenElement(0, "h1");
		__builder.AddContent(1, W["Page not found"]);
		__builder.CloseElement();
		__builder.OpenElement(2, "a");
		__builder.AddAttribute(3, "href", "/");
		__builder.AddAttribute(4, "class", "button primary");
		__builder.AddContent(5, W["Go to home"]);
		__builder.CloseElement();
	}
}
