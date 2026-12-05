using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MemoryPairs.Models;
using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace MemoryPairs.Components.Pages;

[Route("/history")]
public class History : ComponentBase
{
	private string filter = "All";

	private readonly string[] Filters = new string[3] { "All", "Today", "Week" };

	private readonly string[] Headers = new string[6] { "Date", "Stage", "Points", "Stars", "Moves", "Time" };

	private CultureInfo Culture => CultureInfo.GetCultureInfo(State.Data.Settings.Language);

	private List<Result> Rows => (from r in State.Player.History
		where filter == "All" || r.Date.LocalDateTime.Date >= DateTime.Today.AddDays((filter == "Week") ? (-6) : 0)
		orderby r.Date
		select r).ToList();

	private (int X, int Y)[] Points
	{
		get
		{
			List<Result> rows = Rows;
			int max = rows.Max((Result r) => r.Points);
			return rows.Select((Result r, int i) => (5 + 290 * i / Math.Max(1, rows.Count - 1), 75 - 65 * r.Points / max)).ToArray();
		}
	}

	private string Plot => string.Join(" ", Points.Select(((int X, int Y) p) => $"{p.X},{p.Y}"));

	private int LastX => Points[^1].X;

	private int LastY => Points[^1].Y;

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
		__builder.AddComponentParameter(3, "Name", "trophy");
		__builder.CloseComponent();
		__builder.AddContent(4, " ");
		__builder.AddContent(5, W["Your meadow"]);
		__builder.CloseElement();
		__builder.OpenElement(6, "h1");
		__builder.AddContent(7, W["Score history"]);
		__builder.CloseElement();
		__builder.AddMarkupContent(8, "\n");
		__builder.OpenElement(9, "div");
		__builder.AddAttribute(10, "class", "row");
		string[] filters = Filters;
		foreach (string f in filters)
		{
			__builder.OpenElement(11, "button");
			__builder.AddAttribute(12, "class", (filter == f) ? "selected" : "");
			__builder.AddAttribute(13, "aria-pressed", filter == f);
			__builder.AddAttribute(14, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () =>
			{
				filter = f;
			}));
			__builder.AddContent(15, W[f]);
			__builder.CloseElement();
		}
		__builder.CloseElement();
		if (Rows.Count == 0)
		{
			__builder.OpenElement(16, "section");
			__builder.AddAttribute(17, "class", "panel empty");
			__builder.OpenComponent<Glyph>(18);
			__builder.AddComponentParameter(19, "Name", "star");
			__builder.CloseComponent();
			__builder.OpenElement(20, "h2");
			__builder.AddContent(21, W["Room for your stars"]);
			__builder.CloseElement();
			__builder.OpenElement(22, "p");
			__builder.AddContent(23, W["Your finished stages will appear here."]);
			__builder.CloseElement();
			__builder.OpenElement(24, "a");
			__builder.AddAttribute(25, "class", "button primary");
			__builder.AddAttribute(26, "href", "/map");
			__builder.AddContent(27, W["Stage map"]);
			__builder.CloseElement();
			__builder.CloseElement();
		}
		else
		{
			__builder.OpenElement(28, "section");
			__builder.AddAttribute(29, "class", "panel");
			__builder.OpenElement(30, "div");
			__builder.AddAttribute(31, "class", "section-title");
			__builder.OpenElement(32, "h2");
			__builder.AddContent(33, W["Personal best"]);
			__builder.CloseElement();
			__builder.OpenElement(34, "strong");
			__builder.AddContent(35, Rows.Max((Result x) => x.Points));
			__builder.AddContent(36, " ");
			__builder.AddContent(37, W["Points"]);
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.AddMarkupContent(38, "\n");
			__builder.OpenElement(39, "svg");
			__builder.AddAttribute(40, "class", "chart");
			__builder.AddAttribute(41, "role", "img");
			__builder.AddAttribute(42, "aria-label", W["Scores over time, oldest to newest"]);
			__builder.AddAttribute(43, "viewBox", "0 0 300 85");
			__builder.AddMarkupContent(44, "<path d=\"M5 75H295\" stroke=\"currentColor\" opacity=\".3\"></path>");
			__builder.OpenElement(45, "polyline");
			__builder.AddAttribute(46, "fill", "none");
			__builder.AddAttribute(47, "stroke", "currentColor");
			__builder.AddAttribute(48, "stroke-width", "3");
			__builder.AddAttribute(49, "points", Plot);
			__builder.CloseElement();
			__builder.OpenElement(50, "circle");
			__builder.AddAttribute(51, "cx", LastX);
			__builder.AddAttribute(52, "cy", LastY);
			__builder.AddAttribute(53, "r", "4");
			__builder.AddAttribute(54, "fill", "currentColor");
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.AddMarkupContent(55, "\n");
			__builder.OpenElement(56, "div");
			__builder.AddAttribute(57, "class", "table-wrap");
			__builder.OpenElement(58, "table");
			__builder.OpenElement(59, "thead");
			__builder.OpenElement(60, "tr");
			string[] headers = Headers;
			foreach (string key in headers)
			{
				__builder.OpenElement(61, "th");
				__builder.AddContent(62, W[key]);
				__builder.CloseElement();
			}
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.OpenElement(63, "tbody");
			foreach (Result item in Rows.AsEnumerable().Reverse())
			{
				__builder.OpenElement(64, "tr");
				__builder.OpenElement(65, "td");
				__builder.AddContent(66, item.Date.ToLocalTime().ToString("d", Culture));
				__builder.CloseElement();
				__builder.OpenElement(67, "td");
				__builder.AddContent(68, item.Stage);
				__builder.CloseElement();
				__builder.OpenElement(69, "td");
				__builder.AddContent(70, item.Points);
				__builder.CloseElement();
				__builder.OpenElement(71, "td");
				__builder.AddContent(72, new string('★', item.Stars));
				__builder.CloseElement();
				__builder.OpenElement(73, "td");
				__builder.AddContent(74, item.Moves);
				__builder.CloseElement();
				__builder.OpenElement(75, "td");
				__builder.AddContent(76, TimeSpan.FromMilliseconds(item.Milliseconds).ToString("m\\:ss"));
				__builder.CloseElement();
				__builder.CloseElement();
			}
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.CloseElement();
		}
		__builder.OpenElement(77, "a");
		__builder.AddAttribute(78, "class", "button quiet");
		__builder.AddAttribute(79, "href", "/parents");
		__builder.AddContent(80, W["Clear history in Parent Area"]);
		__builder.CloseElement();
	}
}
