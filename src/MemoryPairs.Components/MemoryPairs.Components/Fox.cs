using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace MemoryPairs.Components;

public class Fox : ComponentBase
{
	[Parameter]
	public string Mood { get; set; } = "calm";

	[Inject]
	private NavigationManager Nav { get; set; } = null;

	[Inject]
	private Words W { get; set; } = null;

	[Inject]
	private MeadowState State { get; set; } = null;

	protected override void BuildRenderTree(RenderTreeBuilder __builder)
	{
		__builder.OpenElement(0, "svg");
		__builder.AddAttribute(1, "class", "fox " + Mood);
		__builder.AddAttribute(2, "viewBox", "0 0 180 170");
		__builder.AddAttribute(3, "role", "img");
		__builder.AddAttribute(4, "aria-label", W["Pip the fox"]);
		__builder.AddMarkupContent(5, "<ellipse cx=\"94\" cy=\"151\" rx=\"67\" ry=\"8\" fill=\"#425b46\" opacity=\".17\"></ellipse>\n    <path d=\"M107 144C146 151 169 128 163 95c-13 16-31 11-44 22z\" fill=\"#c76a45\"></path>\n    <path d=\"M145 111q12-5 18-16 4 20-5 32l-3-10-7 3z\" fill=\"#fbebce\"></path>\n    <path d=\"M54 142q-6-53 30-61 43-6 48 59-32 19-78 2z\" fill=\"#df8959\"></path>\n    <ellipse cx=\"91\" cy=\"130\" rx=\"21\" ry=\"19\" fill=\"#f8ddaf\"></ellipse>\n    <path d=\"M41 80 43 19q19 4 35 23 16-5 32 0 12-19 29-25l4 57q16 32-45 48-41-4-61-28z\" fill=\"#de8554\" stroke=\"#704b39\" stroke-width=\"2.8\" stroke-linejoin=\"round\"></path>\n    <path d=\"m49 32 3 30 16-16z M130 32l-14 16 17 10z\" fill=\"#744a43\"></path>\n    <path d=\"M38 82q27-13 55 20 25-34 50-27-4 35-48 46-38-9-57-39z\" fill=\"#fff0d2\"></path>\n    ");
		__builder.OpenElement(6, "g");
		__builder.AddAttribute(7, "fill", "none");
		__builder.AddAttribute(8, "stroke", "#493d35");
		__builder.AddAttribute(9, "stroke-width", "4");
		__builder.AddAttribute(10, "stroke-linecap", "round");
		if (Mood == "happy")
		{
			__builder.AddMarkupContent(11, "<path d=\"M61 76q6-10 12 0 M111 75q6-10 12 0\"></path>");
		}
		else
		{
			__builder.AddMarkupContent(12, "<path d=\"M66 73v4 M116 72v4\"></path>");
		}
		__builder.AddMarkupContent(13, "<path d=\"M89 101q5 7 11 0\"></path>");
		__builder.CloseElement();
		__builder.AddMarkupContent(14, "\n    <path d=\"M85 91q9-5 18-1-4 11-9 10z\" fill=\"#493d35\"></path>\n    ");
		__builder.AddMarkupContent(15, "<g fill=\"#dc997c\"><ellipse cx=\"57\" cy=\"85\" rx=\"7\" ry=\"3.6\"></ellipse><ellipse cx=\"125\" cy=\"83\" rx=\"7\" ry=\"3.6\"></ellipse></g>\n    <path d=\"M57 110q32 21 67-2l-3 11q-25 19-59 3z\" fill=\"#536e59\"></path><path d=\"m105 123 15-5 4 20-13-5z\" fill=\"#536e59\"></path>\n    <path d=\"M58 146q7-10 17 0 M108 146q8-10 17-1\" fill=\"none\" stroke=\"#80513c\" stroke-width=\"4\" stroke-linecap=\"round\"></path>");
		__builder.CloseElement();
	}
}
