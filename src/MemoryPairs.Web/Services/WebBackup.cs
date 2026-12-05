using System;
using System.Threading.Tasks;
using MemoryPairs.Services;
using Microsoft.JSInterop;

namespace MemoryPairs.Web.Services;

/// <summary>Grown-up backups: the browser's download and file picker instead of Android's document picker.</summary>
public sealed class WebBackup(IJSRuntime js) : IBackupService
{
	public async Task<byte[]?> PickAsync()
	{
		string? encoded = await js.InvokeAsync<string?>("meadow.pickFile");
		return string.IsNullOrEmpty(encoded) ? null : Convert.FromBase64String(encoded);
	}

	public async Task<bool> SaveAsync(byte[] data)
	{
		await js.InvokeVoidAsync("meadow.saveFile", Convert.ToBase64String(data), "memory-pairs-backup.json");
		return true;
	}
}
