using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace MemoryPairs.Components;

public class Glyph : ComponentBase
{
	[Parameter]
	public string Name { get; set; } = "";

	private string Shape
	{
		get
		{
			string name = Name;
			if (1 == 0)
			{
			}
			string result = name switch
			{
				"home" => "M3 11 12 3l9 8 M5 10v11h5v-7h4v7h5V10", 
				"map" => "m3 5 6-2 6 3 6-2v15l-6 2-6-3-6 2z M9 3v15 M15 6v15", 
				"star" => "m12 2 3 6.4 7 .9-5 5 1.2 7-6.2-3.4-6.2 3.4 1.2-7-5-5 7-.9z", 
				"book" => "M12 6c-3-3-7-3-10-2v15c4-1 7-1 10 2 3-3 7-3 10-2V4c-4-1-7-1-10 2z M12 6v15", 
				"settings" => "M3 6h7m4 0h7 M3 12h12m4 0h2 M3 18h3m4 0h11 M10 3v6 M16 9v6 M7 15v6", 
				"play" => "m7 3 13 9-13 9z", 
				"next" => "m9 5 7 7-7 7", 
				"pause" => "M8 4v16 M16 4v16", 
				"lock" => "M6 10h12v11H6z M8 10V7a4 4 0 0 1 8 0v3 M12 14v3", 
				"sound" => "m3 9 4 0 5-5v16l-5-5H3z M16 8q5 4 0 8 M19 4q8 8 0 16", 
				"leaf" => "M4 19C0 6 12 3 21 3c0 10-4 18-14 15 M4 21 16 9", 
				"trophy" => "M7 3h10v6a5 5 0 0 1-10 0z M7 5H3v3q0 4 5 4 M17 5h4v3q0 4-5 4 M12 14v5 M7 21h10", 
				_ => "M12 3v18 M3 12h18", 
			};
			if (1 == 0)
			{
			}
			return result;
		}
	}

	[Inject]
	private NavigationManager Nav { get; set; } = null;

	[Inject]
	private Words W { get; set; } = null;

	[Inject]
	private MeadowState State { get; set; } = null;

	protected override void BuildRenderTree(RenderTreeBuilder __builder)
	{
		__builder.OpenElement(0, "svg");
		__builder.AddAttribute(1, "class", "glyph");
		__builder.AddAttribute(2, "viewBox", "0 0 24 24");
		__builder.AddAttribute(3, "fill", "none");
		__builder.AddAttribute(4, "stroke", "currentColor");
		__builder.AddAttribute(5, "stroke-width", "1.8");
		__builder.AddAttribute(6, "stroke-linecap", "round");
		__builder.AddAttribute(7, "stroke-linejoin", "round");
		__builder.AddAttribute(8, "aria-hidden", "true");
		__builder.AddAttribute(9, "focusable", "false");
		__builder.OpenElement(10, "path");
		__builder.AddAttribute(11, "d", Shape);
		__builder.CloseElement();
		__builder.CloseElement();
	}
}
