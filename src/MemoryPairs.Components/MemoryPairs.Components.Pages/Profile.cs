using System;
using System.Threading.Tasks;
using MemoryPairs.Models;
using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace MemoryPairs.Components.Pages;

[Route("/profile")]
public class Profile : ComponentBase
{
	private string name = "";

	private string avatar = "";

	private string message = "";

	private CardTheme theme;

	private Accent accent;

	private CardBack back;

	private bool adding;

	[Inject]
	private IProfileService Profiles { get; set; } = null;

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
		__builder.AddComponentParameter(3, "Name", "leaf");
		__builder.CloseComponent();
		__builder.AddContent(4, " ");
		__builder.AddContent(5, W["Your meadow"]);
		__builder.CloseElement();
		__builder.OpenElement(6, "h1");
		__builder.AddContent(7, W["My profile"]);
		__builder.CloseElement();
		__builder.AddMarkupContent(8, "\n");
		__builder.OpenElement(9, "section");
		__builder.AddAttribute(10, "class", "panel");
		__builder.OpenElement(11, "h2");
		__builder.AddContent(12, W["Who is playing?"]);
		__builder.CloseElement();
		__builder.OpenElement(13, "div");
		__builder.AddAttribute(14, "class", "row");
		foreach (Player p in State.Data.Players)
		{
			__builder.OpenElement(15, "button");
			__builder.AddAttribute(16, "class", (p.Id == State.Data.Active) ? "selected" : "");
			__builder.AddAttribute(17, "aria-pressed", p.Id == State.Data.Active);
			__builder.AddAttribute(18, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => Switch(p.Id)));
			__builder.AddContent(19, p.Avatar);
			__builder.AddContent(20, " ");
			__builder.AddContent(21, p.Nickname);
			__builder.CloseElement();
		}
		if (State.Data.Players.Count < 8)
		{
			__builder.OpenElement(22, "button");
			__builder.AddAttribute(23, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)New));
			__builder.OpenComponent<Glyph>(24);
			__builder.AddComponentParameter(25, "Name", "plus");
			__builder.CloseComponent();
			__builder.AddContent(26, " ");
			__builder.AddContent(27, W["Add player"]);
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(28, "\n");
		__builder.OpenElement(29, "section");
		__builder.AddAttribute(30, "class", "panel form");
		__builder.OpenElement(31, "h2");
		__builder.AddContent(32, W[adding ? "New player" : "Customize"]);
		__builder.CloseElement();
		__builder.AddMarkupContent(33, "\n");
		__builder.OpenElement(34, "label");
		__builder.AddContent(35, W["Nickname"]);
		__builder.OpenElement(36, "input");
		__builder.AddAttribute(37, "maxlength", "16");
		__builder.AddAttribute(38, "autocomplete", "off");
		__builder.AddAttribute(39, "value", BindConverter.FormatValue(name));
		__builder.AddAttribute(40, "oninput", EventCallback.Factory.CreateBinder(this, (string? __value) =>
		{
			name = __value;
		}, name));
		__builder.SetUpdatesAttributeName("value");
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.OpenElement(41, "small");
		__builder.AddContent(42, W["Use a pretend name, 2–16 letters."]);
		__builder.CloseElement();
		__builder.AddMarkupContent(43, "\n");
		__builder.OpenElement(44, "fieldset");
		__builder.OpenElement(45, "legend");
		__builder.AddContent(46, W["Avatar"]);
		__builder.CloseElement();
		__builder.OpenElement(47, "div");
		__builder.AddAttribute(48, "class", "row");
		foreach (string a in Catalog.Avatars)
		{
			__builder.OpenElement(49, "button");
			__builder.AddAttribute(50, "class", "avatar " + ((a == avatar) ? "selected" : ""));
			__builder.AddAttribute(51, "aria-label", a);
			__builder.AddAttribute(52, "aria-pressed", a == avatar);
			__builder.AddAttribute(53, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () =>
			{
				avatar = a;
			}));
			__builder.AddContent(54, a);
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(55, "\n");
		__builder.OpenElement(56, "label");
		__builder.AddContent(57, W["Favorite color"]);
		__builder.OpenElement(58, "select");
		__builder.AddAttribute(59, "value", BindConverter.FormatValue(this.accent));
		__builder.AddAttribute(60, "onchange", EventCallback.Factory.CreateBinder(this, (Accent __value) =>
		{
			this.accent = __value;
		}, this.accent));
		__builder.SetUpdatesAttributeName("value");
		Accent[] values = Enum.GetValues<Accent>();
		for (int num = 0; num < values.Length; num++)
		{
			Accent accent = values[num];
			__builder.OpenElement(61, "option");
			__builder.AddAttribute(62, "value", accent);
			__builder.AddContent(63, W[accent.ToString()]);
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(64, "\n");
		__builder.OpenElement(65, "label");
		__builder.AddContent(66, W["Card back"]);
		__builder.OpenElement(67, "select");
		__builder.AddAttribute(68, "value", BindConverter.FormatValue(back));
		__builder.AddAttribute(69, "onchange", EventCallback.Factory.CreateBinder(this, (CardBack __value) =>
		{
			back = __value;
		}, back));
		__builder.SetUpdatesAttributeName("value");
		CardBack[] values2 = Enum.GetValues<CardBack>();
		for (int num2 = 0; num2 < values2.Length; num2++)
		{
			CardBack cardBack = values2[num2];
			__builder.OpenElement(70, "option");
			__builder.AddAttribute(71, "value", cardBack);
			__builder.AddContent(72, W[cardBack.ToString()]);
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(73, "\n");
		__builder.OpenElement(74, "label");
		__builder.AddContent(75, W["Card theme"]);
		__builder.OpenElement(76, "select");
		__builder.AddAttribute(77, "value", BindConverter.FormatValue(theme));
		__builder.AddAttribute(78, "onchange", EventCallback.Factory.CreateBinder(this, (CardTheme __value) =>
		{
			theme = __value;
		}, theme));
		__builder.SetUpdatesAttributeName("value");
		CardTheme[] values3 = Enum.GetValues<CardTheme>();
		for (int num3 = 0; num3 < values3.Length; num3++)
		{
			CardTheme cardTheme = values3[num3];
			__builder.OpenElement(79, "option");
			__builder.AddAttribute(80, "value", cardTheme);
			__builder.AddContent(81, W[cardTheme.ToString()]);
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(82, "\n");
		__builder.OpenElement(83, "button");
		__builder.AddAttribute(84, "class", "primary");
		__builder.AddAttribute(85, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Func<Task>)Save));
		__builder.AddContent(86, W["Save profile"]);
		__builder.CloseElement();
		__builder.OpenElement(87, "p");
		__builder.AddAttribute(88, "role", "status");
		__builder.AddContent(89, W[message]);
		__builder.CloseElement();
		__builder.CloseElement();
	}

	protected override void OnInitialized()
	{
		Load(State.Player);
	}

	private void Load(Player p)
	{
		name = p.Nickname;
		avatar = p.Avatar;
		theme = p.Theme;
		back = p.Back;
		accent = p.Accent;
		message = "";
	}

	private void New()
	{
		adding = true;
		Load(new Player
		{
			Nickname = ""
		});
	}

	private async Task Switch(Guid id)
	{
		if (await Profiles.SelectAsync(id))
		{
			adding = false;
			Load(State.Player);
		}
	}

	private async Task Save()
	{
		name = name.Trim();
		if (!DataRules.ValidName(name))
		{
			message = "Choose a pretend name using letters, spaces or hyphens.";
		}
		else if (await Profiles.SaveProfileAsync(adding, name, avatar, accent, back, theme))
		{
			adding = false;
			message = "Profile saved.";
		}
	}
}
