using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.CompilerServices;
using Microsoft.AspNetCore.Components.Rendering;

namespace MemoryPairs.Components;

public class MeadowScene : ComponentBase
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
		__builder.OpenElement(0, "div");
		__builder.AddAttribute(1, "class", "scene");
		__builder.AddAttribute(2, "aria-hidden", "true");
		__builder.AddMarkupContent(3, "<svg viewBox=\"0 0 640 310\" preserveAspectRatio=\"xMidYMax slice\" focusable=\"false\"><rect width=\"640\" height=\"310\" fill=\"#c9dfd3\"></rect>\n<circle cx=\"491\" cy=\"70\" r=\"37\" fill=\"#fae8b1\"></circle>\n<g fill=\"#e9f0d9\"><path d=\"M51 65q9-16 22-10 9-25 31-10 13-6 22 9 14-1 18 11z\"></path><path d=\"M308 46q7-14 20-9 10-18 26-7 16-3 25 16z\"></path></g>\n<path d=\"M0 125Q93 73 221 152T455 137Q553 81 640 122v188H0\" fill=\"#a9c4a9\"></path>\n<path d=\"M0 168q156 49 304-11t336 22v131H0\" fill=\"#8cae90\"></path>\n<path d=\"M0 187q109-45 246 10t394-12v125H0\" fill=\"#bad19b\"></path>\n<path d=\"M376 184q-86 29-41 45t-72 81h110q65-44 18-68t-15-58z\" fill=\"#e7d6aa\"></path>\n<g fill=\"#668c73\"><path d=\"m504 148 17-44 15 44h-9l12 15h-39l12-15z\"></path><path d=\"m544 144 20-58 18 58h-10l13 19h-48l14-19z\"></path><path d=\"m95 159 12-32 11 32h-6l9 13H91l9-13z\"></path></g>\n<path d=\"M0 255q94-36 183 24t186 31H0 M404 310q116-89 236-61v61\" fill=\"#91af78\"></path>\n<g stroke=\"#5a805d\" fill=\"none\" stroke-width=\"3\" stroke-linecap=\"round\"><path d=\"m36 263 3-9 4 9 M87 285l4-12 5 11 M487 277l4-10 4 9 M590 236l4-9 4 8 M201 255l4-8 4 7\"></path></g>\n<g fill=\"#f6dda0\"><circle cx=\"68\" cy=\"252\" r=\"4\"></circle><circle cx=\"176\" cy=\"278\" r=\"4\"></circle><circle cx=\"540\" cy=\"248\" r=\"5\"></circle><circle cx=\"575\" cy=\"286\" r=\"4\"></circle></g></svg>");
		__builder.OpenComponent<Fox>(4);
		__builder.AddComponentParameter(5, "Mood", RuntimeHelpers.TypeCheck(Mood));
		__builder.CloseComponent();
		__builder.CloseElement();
	}
}
