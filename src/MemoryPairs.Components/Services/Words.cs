using System.Globalization;
using System.Resources;

namespace MemoryPairs.Services;

public sealed class Words(MeadowState state)
{
	private readonly ResourceManager resources = new ResourceManager("MemoryPairs.Resources.Strings.Words", typeof(Words).Assembly);

	public string this[string key] => (key.Length == 0) ? string.Empty : (resources.GetString(key, CultureInfo.GetCultureInfo(state.Data.Settings.Language)) ?? key);

	public string Format(string key, params object[] values)
	{
		return string.Format(CultureInfo.GetCultureInfo(state.Data.Settings.Language), this[key], values);
	}
}
