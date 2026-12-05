using System;
using System.Threading.Tasks;
using MemoryPairs.Models;
using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.CompilerServices;
using Microsoft.AspNetCore.Components.Rendering;

namespace MemoryPairs.Components.Pages;

[Route("/settings")]
public class Settings : ComponentBase
{
	private GameSettings S => State.Data.Settings;

	[Inject]
	private ISettingsService SettingsService { get; set; } = null;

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
		__builder.AddComponentParameter(3, "Name", "settings");
		__builder.CloseComponent();
		__builder.AddContent(4, " ");
		__builder.AddContent(5, W["Your meadow"]);
		__builder.CloseElement();
		__builder.OpenElement(6, "h1");
		__builder.AddContent(7, W["Settings"]);
		__builder.CloseElement();
		__builder.AddMarkupContent(8, "\n");
		__builder.OpenElement(9, "section");
		__builder.AddAttribute(10, "class", "panel form");
		__builder.OpenElement(11, "h2");
		__builder.AddContent(12, W["Look and feel"]);
		__builder.CloseElement();
		__builder.AddMarkupContent(13, "\n");
		__builder.OpenElement(14, "label");
		__builder.AddContent(15, W["Theme"]);
		__builder.OpenElement(16, "select");
		__builder.AddAttribute(17, "value", BindConverter.FormatValue(S.Theme));
		__builder.AddAttribute(18, "onchange", EventCallback.Factory.CreateBinder(this, RuntimeHelpers.CreateInferredBindSetter((Palette v) => Set((GameSettings s) =>
		{
			s.Theme = v;
		}), S.Theme), S.Theme));
		__builder.SetUpdatesAttributeName("value");
		Palette[] values = Enum.GetValues<Palette>();
		for (int num = 0; num < values.Length; num++)
		{
			Palette palette = values[num];
			__builder.OpenElement(19, "option");
			__builder.AddAttribute(20, "value", palette);
			__builder.AddContent(21, W[palette.ToString()]);
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(22, "\n");
		__builder.OpenElement(23, "label");
		__builder.AddContent(24, W["Text size"]);
		__builder.OpenElement(25, "select");
		__builder.AddAttribute(26, "value", BindConverter.FormatValue(S.TextSize));
		__builder.AddAttribute(27, "onchange", EventCallback.Factory.CreateBinder(this, RuntimeHelpers.CreateInferredBindSetter((int v) => Set((GameSettings s) =>
		{
			s.TextSize = v;
		}), S.TextSize), S.TextSize));
		__builder.SetUpdatesAttributeName("value");
		int[] array = new int[3] { 100, 115, 130 };
		foreach (int num3 in array)
		{
			__builder.OpenElement(28, "option");
			__builder.AddAttribute(29, "value", num3);
			__builder.AddContent(30, num3);
			__builder.AddContent(31, "%");
			__builder.CloseElement();
		}
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(32, "\n");
		__builder.OpenElement(33, "label");
		__builder.AddContent(34, W["Language"]);
		__builder.OpenElement(35, "select");
		__builder.AddAttribute(36, "value", BindConverter.FormatValue(S.Language));
		__builder.AddAttribute(37, "onchange", EventCallback.Factory.CreateBinder(this, RuntimeHelpers.CreateInferredBindSetter((string v) => Set((GameSettings s) =>
		{
			s.Language = v;
		}), S.Language), S.Language));
		__builder.SetUpdatesAttributeName("value");
		__builder.OpenElement(38, "option");
		__builder.AddAttribute(39, "value", "en");
		__builder.AddContent(40, "English");
		__builder.CloseElement();
		__builder.OpenElement(41, "option");
		__builder.AddAttribute(42, "value", "es");
		__builder.AddMarkupContent(43, "Español");
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(44, "\n");
		__builder.OpenElement(45, "label");
		__builder.AddAttribute(46, "class", "switch");
		__builder.OpenElement(47, "input");
		__builder.AddAttribute(48, "type", "checkbox");
		__builder.AddAttribute(49, "checked", BindConverter.FormatValue(S.ReduceMotion));
		__builder.AddAttribute(50, "onchange", EventCallback.Factory.CreateBinder(this, RuntimeHelpers.CreateInferredBindSetter((bool v) => Set((GameSettings s) =>
		{
			s.ReduceMotion = v;
		}), S.ReduceMotion), S.ReduceMotion));
		__builder.SetUpdatesAttributeName("checked");
		__builder.CloseElement();
		__builder.AddContent(51, W["Reduce motion"]);
		__builder.CloseElement();
		__builder.AddMarkupContent(52, "\n");
		__builder.OpenElement(53, "label");
		__builder.AddAttribute(54, "class", "switch");
		__builder.OpenElement(55, "input");
		__builder.AddAttribute(56, "type", "checkbox");
		__builder.AddAttribute(57, "checked", BindConverter.FormatValue(S.Symbols));
		__builder.AddAttribute(58, "onchange", EventCallback.Factory.CreateBinder(this, RuntimeHelpers.CreateInferredBindSetter((bool v) => Set((GameSettings s) =>
		{
			s.Symbols = v;
		}), S.Symbols), S.Symbols));
		__builder.SetUpdatesAttributeName("checked");
		__builder.CloseElement();
		__builder.AddContent(59, W["Color-blind mode · numbered pairs"]);
		__builder.CloseElement();
		__builder.AddMarkupContent(60, "\n");
		__builder.OpenElement(61, "label");
		__builder.AddAttribute(62, "class", "switch");
		__builder.OpenElement(63, "input");
		__builder.AddAttribute(64, "type", "checkbox");
		__builder.AddAttribute(65, "checked", BindConverter.FormatValue(S.Timer));
		__builder.AddAttribute(66, "onchange", EventCallback.Factory.CreateBinder(this, RuntimeHelpers.CreateInferredBindSetter((bool v) => Set((GameSettings s) =>
		{
			s.Timer = v;
		}), S.Timer), S.Timer));
		__builder.SetUpdatesAttributeName("checked");
		__builder.CloseElement();
		__builder.AddContent(67, W["Show gentle timer"]);
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(68, "\n");
		__builder.OpenElement(69, "section");
		__builder.AddAttribute(70, "class", "panel form");
		__builder.OpenElement(71, "h2");
		__builder.AddContent(72, W["Sound and touch"]);
		__builder.CloseElement();
		__builder.AddMarkupContent(73, "\n");
		__builder.OpenElement(74, "label");
		__builder.AddAttribute(75, "class", "switch");
		__builder.OpenElement(76, "input");
		__builder.AddAttribute(77, "type", "checkbox");
		__builder.AddAttribute(78, "checked", BindConverter.FormatValue(S.Muted));
		__builder.AddAttribute(79, "onchange", EventCallback.Factory.CreateBinder(this, RuntimeHelpers.CreateInferredBindSetter((bool v) => Set((GameSettings s) =>
		{
			s.Muted = v;
		}), S.Muted), S.Muted));
		__builder.SetUpdatesAttributeName("checked");
		__builder.CloseElement();
		__builder.AddContent(80, W["Mute all sounds"]);
		__builder.CloseElement();
		__builder.AddMarkupContent(81, "\n");
		__builder.OpenElement(82, "label");
		__builder.AddContent(83, W["Sound effects"]);
		__builder.AddMarkupContent(84, " · ");
		__builder.AddContent(85, S.Effects);
		__builder.AddContent(86, "%");
		__builder.OpenElement(87, "input");
		__builder.AddAttribute(88, "type", "range");
		__builder.AddAttribute(89, "min", "0");
		__builder.AddAttribute(90, "max", "100");
		__builder.AddAttribute(91, "value", BindConverter.FormatValue(S.Effects));
		__builder.AddAttribute(92, "onchange", EventCallback.Factory.CreateBinder(this, RuntimeHelpers.CreateInferredBindSetter((int v) => Set((GameSettings s) =>
		{
			s.Effects = v;
		}), S.Effects), S.Effects));
		__builder.SetUpdatesAttributeName("value");
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(93, "\n");
		__builder.OpenElement(94, "label");
		__builder.AddContent(95, W["Music"]);
		__builder.AddMarkupContent(96, " · ");
		__builder.AddContent(97, S.Music);
		__builder.AddContent(98, "%");
		__builder.OpenElement(99, "input");
		__builder.AddAttribute(100, "type", "range");
		__builder.AddAttribute(101, "min", "0");
		__builder.AddAttribute(102, "max", "100");
		__builder.AddAttribute(103, "value", BindConverter.FormatValue(S.Music));
		__builder.AddAttribute(104, "onchange", EventCallback.Factory.CreateBinder(this, RuntimeHelpers.CreateInferredBindSetter((int v) => Set((GameSettings s) =>
		{
			s.Music = v;
		}), S.Music), S.Music));
		__builder.SetUpdatesAttributeName("value");
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(105, "\n");
		__builder.OpenElement(106, "label");
		__builder.AddAttribute(107, "class", "switch");
		__builder.OpenElement(108, "input");
		__builder.AddAttribute(109, "type", "checkbox");
		__builder.AddAttribute(110, "checked", BindConverter.FormatValue(S.Haptics));
		__builder.AddAttribute(111, "onchange", EventCallback.Factory.CreateBinder(this, RuntimeHelpers.CreateInferredBindSetter((bool v) => Set((GameSettings s) =>
		{
			s.Haptics = v;
		}), S.Haptics), S.Haptics));
		__builder.SetUpdatesAttributeName("checked");
		__builder.CloseElement();
		__builder.AddContent(112, W["Haptic feedback"]);
		__builder.CloseElement();
		__builder.CloseElement();
		__builder.AddMarkupContent(113, "\n");
		__builder.OpenElement(114, "a");
		__builder.AddAttribute(115, "class", "button quiet");
		__builder.AddAttribute(116, "href", "/parents");
		__builder.OpenComponent<Glyph>(117);
		__builder.AddComponentParameter(118, "Name", "lock");
		__builder.CloseComponent();
		__builder.AddContent(119, " ");
		__builder.AddContent(120, W["Parent Area"]);
		__builder.CloseElement();
	}

	private Task<bool> Set(Action<GameSettings> act)
	{
		return SettingsService.ConfigureAsync(act);
	}
}
