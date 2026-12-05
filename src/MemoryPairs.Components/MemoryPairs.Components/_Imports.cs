using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;

namespace MemoryPairs.Components;

public class _Imports
{
	[Inject]
	private NavigationManager Nav { get; set; } = null;

	[Inject]
	private Words W { get; set; } = null;

	[Inject]
	private MeadowState State { get; set; } = null;

	protected void Execute()
	{
	}
}
