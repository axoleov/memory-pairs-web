using System;
using System.Threading.Tasks;
using MemoryPairs.Models;
using MemoryPairs.Services;
using Microsoft.JSInterop;

namespace MemoryPairs.Web.Services;

/// <summary>Sound and theming: exactly the calls the phone build makes into js/audio.js, minus Android's ringer.</summary>
public sealed class WebDevice(IJSRuntime js) : IAudioService, IThemeService
{
	public ValueTask ApplyAsync(GameSettings settings, Accent accent)
	{
		return js.InvokeVoidAsync("meadow.apply", settings.Theme.ToString(), settings.ReduceMotion, settings.Symbols,
			settings.TextSize, settings.Language, accent.ToString(), settings.Muted, settings.Effects, settings.Music);
	}

	public ValueTask PlayAsync(string cue, int combo = 1)
	{
		return js.InvokeVoidAsync("meadow.sound", cue, combo);
	}
}
