using MemoryPairs.Components.Layout;
using MemoryPairs.Components.Pages;
using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.CompilerServices;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Routing;

namespace MemoryPairs.Components;

public class Routes : ComponentBase
{
	[Inject]
	private NavigationManager Nav { get; set; } = null;

	[Inject]
	private Words W { get; set; } = null;

	[Inject]
	private MeadowState State { get; set; } = null;

	protected override void BuildRenderTree(RenderTreeBuilder __builder)
	{
		__builder.OpenComponent<Router>(0);
		__builder.AddComponentParameter(1, "AppAssembly", RuntimeHelpers.TypeCheck(typeof(Routes).Assembly));
		__builder.AddComponentParameter(2, "NotFoundPage", RuntimeHelpers.TypeCheck(typeof(NotFound)));
		__builder.AddAttribute(3, "Found", (RenderFragment<RouteData>)((RouteData routeData) => (RenderTreeBuilder renderTreeBuilder) =>
		{
			renderTreeBuilder.OpenComponent<RouteView>(4);
			renderTreeBuilder.AddComponentParameter(5, "RouteData", RuntimeHelpers.TypeCheck(routeData));
			renderTreeBuilder.AddComponentParameter(6, "DefaultLayout", RuntimeHelpers.TypeCheck(typeof(MainLayout)));
			renderTreeBuilder.CloseComponent();
			renderTreeBuilder.AddMarkupContent(7, "\r\n        ");
			renderTreeBuilder.OpenComponent<FocusOnNavigate>(8);
			renderTreeBuilder.AddComponentParameter(9, "RouteData", RuntimeHelpers.TypeCheck(routeData));
			renderTreeBuilder.AddComponentParameter(10, "Selector", "h1");
			renderTreeBuilder.CloseComponent();
		}));
		__builder.CloseComponent();
	}
}
