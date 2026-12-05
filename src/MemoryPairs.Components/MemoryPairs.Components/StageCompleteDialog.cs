using System.Threading.Tasks;
using MemoryPairs.Models;
using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace MemoryPairs.Components;

public class StageCompleteDialog : ComponentBase
{
	private ElementReference dialog;

	[Parameter]
	[EditorRequired]
	public Result Result { get; set; } = null;

	[Parameter]
	public EventCallback Next { get; set; }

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
		__builder.OpenElement(0, "dialog");
		__builder.AddAttribute(1, "aria-labelledby", "complete-heading");
		__builder.AddAttribute(2, "@oncancel:preventDefault");
		__builder.AddElementReferenceCapture(3, (ElementReference __value) =>
		{
			dialog = __value;
		});
		__builder.AddMarkupContent(4, "<div class=\"celebration\"><span>✦</span><span>✧</span><span>✦</span><span>✧</span></div>\n");
		__builder.OpenComponent<Fox>(5);
		__builder.AddComponentParameter(6, "Mood", "happy");
		__builder.CloseComponent();
		__builder.OpenElement(7, "p");
		__builder.AddAttribute(8, "class", "eyebrow");
		__builder.AddContent(9, W.Format("Stage {0}", Result.Stage));
		__builder.CloseElement();
		__builder.OpenElement(10, "h2");
		__builder.AddAttribute(11, "id", "complete-heading");
		__builder.AddContent(12, W["You found them all!"]);
		__builder.CloseElement();
		__builder.AddMarkupContent(13, "\n");
		__builder.OpenElement(14, "p");
		__builder.AddAttribute(15, "class", "stars");
		__builder.AddAttribute(16, "aria-label", W.Format("{0} stars", Result.Stars));
		__builder.AddContent(17, new string('★', Result.Stars));
		__builder.AddContent(18, new string('☆', 3 - Result.Stars));
		__builder.CloseElement();
		__builder.AddMarkupContent(19, "\n");
		__builder.OpenElement(20, "p");
		__builder.AddContent(21, Result.Points);
		__builder.AddContent(22, " ");
		__builder.AddContent(23, W["Points"]);
		__builder.AddMarkupContent(24, " · ");
		__builder.AddContent(25, Result.Moves);
		__builder.AddContent(26, " ");
		__builder.AddContent(27, W["Moves"]);
		__builder.CloseElement();
		__builder.AddMarkupContent(28, "\n");
		__builder.OpenElement(29, "button");
		__builder.AddAttribute(30, "class", "primary");
		__builder.AddAttribute(31, "autofocus");
		__builder.AddAttribute(32, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, Next));
		__builder.AddContent(33, W["Next stage"]);
		__builder.AddContent(34, " ");
		__builder.OpenComponent<Glyph>(35);
		__builder.AddComponentParameter(36, "Name", "next");
		__builder.CloseComponent();
		__builder.CloseElement();
		__builder.AddContent(37, " ");
		__builder.OpenElement(38, "a");
		__builder.AddAttribute(39, "class", "button quiet");
		__builder.AddAttribute(40, "href", "/map");
		__builder.AddContent(41, W["Stage map"]);
		__builder.CloseElement();
		__builder.CloseElement();
	}

	protected override async Task OnAfterRenderAsync(bool first)
	{
		if (first)
		{
			await JS.InvokeVoidAsync("meadow.openDialog", dialog);
		}
	}
}
