using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using MemoryPairs.Models;
using MemoryPairs.Services;
using Microsoft.JSInterop;

namespace MemoryPairs.Web.Services;

/// <summary>
/// The meadow lives in the browser's localStorage, sealed the same way the phone build seals it
/// (JSON + validation) but stored per browser instead of per device. Nothing is kept on the server,
/// so a redeploy or restart on the host never loses anyone's progress.
/// </summary>
public sealed class WebStorage(IJSRuntime js) : IStorageService
{
	private const string Slot = "meadowStore";

	public async Task<Meadow?> LoadAsync()
	{
		string? json = await js.InvokeAsync<string?>($"{Slot}.load");
		if (string.IsNullOrWhiteSpace(json))
		{
			return null;
		}
		return DataRules.Read(Encoding.UTF8.GetBytes(json));
	}

	public async Task SaveAsync(Meadow data)
	{
		byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(data, MeadowJson.Default.Meadow);
		await js.InvokeVoidAsync($"{Slot}.save", Encoding.UTF8.GetString(bytes));
	}

	public async Task EraseAsync()
	{
		await js.InvokeVoidAsync($"{Slot}.clear");
	}
}
