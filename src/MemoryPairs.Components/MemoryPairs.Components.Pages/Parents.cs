using System;
using System.Security.Cryptography;
using System.Threading.Tasks;
using MemoryPairs.Models;
using MemoryPairs.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace MemoryPairs.Components.Pages;

[Route("/parents")]
public class Parents : ComponentBase, IDisposable
{
	private static readonly string[] Actions = new string[3] { "Clear history", "Reset this player’s progress", "Delete all local data" };

	private int a;

	private int b;

	private int c;

	private bool open;

	private bool busy;

	private string answer = "";

	private string phrase = "";

	private string message = "";

	private string? pending;

	private Meadow? candidate;

	[Inject]
	private NavigationManager Nav { get; set; } = null;

	[Inject]
	private IBackupService Backup { get; set; } = null;

	[Inject]
	private Words W { get; set; } = null;

	[Inject]
	private MeadowState State { get; set; } = null;

	protected override void BuildRenderTree(RenderTreeBuilder __builder)
	{
		__builder.OpenElement(0, "p");
		__builder.AddAttribute(1, "class", "eyebrow");
		__builder.OpenComponent<Glyph>(2);
		__builder.AddComponentParameter(3, "Name", "lock");
		__builder.CloseComponent();
		__builder.AddContent(4, " ");
		__builder.AddContent(5, W["Grown-ups"]);
		__builder.CloseElement();
		__builder.OpenElement(6, "h1");
		__builder.AddContent(7, W["Parent Area"]);
		__builder.CloseElement();
		if (!open)
		{
			__builder.OpenElement(8, "section");
			__builder.AddAttribute(9, "class", "panel form");
			__builder.OpenElement(10, "h2");
			__builder.AddContent(11, W["Ask a grown-up"]);
			__builder.CloseElement();
			__builder.OpenElement(12, "p");
			__builder.AddContent(13, W["Solve the question to open family controls."]);
			__builder.CloseElement();
			__builder.AddMarkupContent(14, "\n");
			__builder.OpenElement(15, "label");
			__builder.AddContent(16, a);
			__builder.AddMarkupContent(17, " × ");
			__builder.AddContent(18, b);
			__builder.AddContent(19, " + ");
			__builder.AddContent(20, c);
			__builder.AddContent(21, " = ");
			__builder.OpenElement(22, "input");
			__builder.AddAttribute(23, "type", "text");
			__builder.AddAttribute(24, "inputmode", "numeric");
			__builder.AddAttribute(25, "maxlength", "4");
			__builder.AddAttribute(26, "autocomplete", "off");
			__builder.AddAttribute(27, "value", BindConverter.FormatValue(answer));
			__builder.AddAttribute(28, "onchange", EventCallback.Factory.CreateBinder(this, (string? __value) =>
			{
				answer = __value;
			}, answer));
			__builder.SetUpdatesAttributeName("value");
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.OpenElement(29, "button");
			__builder.AddAttribute(30, "class", "primary");
			__builder.AddAttribute(31, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)Unlock));
			__builder.AddContent(32, W["Unlock"]);
			__builder.CloseElement();
			__builder.CloseElement();
		}
		else
		{
			__builder.OpenElement(33, "section");
			__builder.AddAttribute(34, "class", "panel");
			__builder.OpenElement(35, "h2");
			__builder.AddContent(36, W["Privacy notice"]);
			__builder.CloseElement();
			__builder.OpenElement(37, "p");
			__builder.AddContent(38, W["Your meadow stays on this device. Choose a pretend name. Only your family sees your stars."]);
			__builder.CloseElement();
			__builder.AddMarkupContent(39, "\n");
			__builder.OpenElement(40, "p");
			__builder.AddContent(41, W["Memory Pairs stores nicknames, avatars, preferences, stages and recent scores in an encrypted database. There are no accounts, ads, purchases, analytics or online services."]);
			__builder.CloseElement();
			__builder.AddMarkupContent(42, "\n");
			__builder.OpenElement(43, "p");
			__builder.AddContent(44, W["A grown-up can save an encrypted backup. Keep its passphrase safe. Deleting app data leaves copies you saved elsewhere."]);
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.AddMarkupContent(45, "\n");
			__builder.OpenElement(46, "section");
			__builder.AddAttribute(47, "class", "panel form");
			__builder.OpenElement(48, "h2");
			__builder.AddContent(49, W["Family backup"]);
			__builder.CloseElement();
			__builder.OpenElement(50, "p");
			__builder.AddContent(51, W["A backup includes every player. Import replaces this device’s meadow. Maximum file size is 4 MiB."]);
			__builder.CloseElement();
			__builder.AddMarkupContent(52, "\n");
			__builder.OpenElement(53, "label");
			__builder.AddContent(54, W["Backup passphrase · 10–128 characters"]);
			__builder.OpenElement(55, "input");
			__builder.AddAttribute(56, "type", "password");
			__builder.AddAttribute(57, "maxlength", "128");
			__builder.AddAttribute(58, "autocomplete", "off");
			__builder.AddAttribute(59, "value", BindConverter.FormatValue(phrase));
			__builder.AddAttribute(60, "onchange", EventCallback.Factory.CreateBinder(this, (string? __value) =>
			{
				phrase = __value;
			}, phrase));
			__builder.SetUpdatesAttributeName("value");
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.AddMarkupContent(61, "\n");
			__builder.OpenElement(62, "div");
			__builder.AddAttribute(63, "class", "row");
			__builder.OpenElement(64, "button");
			__builder.AddAttribute(65, "disabled", busy);
			__builder.AddAttribute(66, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Func<Task>)Export));
			__builder.AddContent(67, W["Export JSON"]);
			__builder.CloseElement();
			__builder.OpenElement(68, "button");
			__builder.AddAttribute(69, "disabled", busy);
			__builder.AddAttribute(70, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Func<Task>)Import));
			__builder.AddContent(71, W["Import JSON"]);
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.CloseElement();
			__builder.AddMarkupContent(72, "\n");
			__builder.OpenElement(73, "section");
			__builder.AddAttribute(74, "class", "panel");
			__builder.OpenElement(75, "h2");
			__builder.AddContent(76, W["Manage data"]);
			__builder.CloseElement();
			__builder.OpenElement(77, "p");
			__builder.AddContent(78, State.Player.Avatar);
			__builder.AddContent(79, " ");
			__builder.AddContent(80, State.Player.Nickname);
			__builder.CloseElement();
			__builder.AddMarkupContent(81, "\n");
			__builder.OpenElement(82, "div");
			__builder.AddAttribute(83, "class", "row");
			string[] actions = Actions;
			foreach (string action in actions)
			{
				__builder.OpenElement(84, "button");
				__builder.AddAttribute(85, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () =>
				{
					Ask(action);
				}));
				__builder.AddContent(86, W[action]);
				__builder.CloseElement();
			}
			__builder.CloseElement();
			if (pending != null)
			{
				__builder.OpenElement(87, "div");
				__builder.AddAttribute(88, "class", "confirm");
				__builder.AddAttribute(89, "role", "group");
				__builder.OpenElement(90, "p");
				__builder.AddContent(91, W["Confirm this change?"]);
				__builder.AddContent(92, " ");
				__builder.OpenElement(93, "strong");
				__builder.AddContent(94, W[pending]);
				__builder.CloseElement();
				__builder.CloseElement();
				__builder.AddMarkupContent(95, "\n");
				__builder.OpenElement(96, "button");
				__builder.AddAttribute(97, "class", "primary");
				__builder.AddAttribute(98, "disabled", busy);
				__builder.AddAttribute(99, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Func<Task>)Confirm));
				__builder.AddContent(100, W["Confirm"]);
				__builder.CloseElement();
				__builder.AddContent(101, " ");
				__builder.OpenElement(102, "button");
				__builder.AddAttribute(103, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)Cancel));
				__builder.AddContent(104, W["Cancel"]);
				__builder.CloseElement();
				__builder.CloseElement();
			}
			__builder.CloseElement();
			__builder.AddMarkupContent(105, "\n");
			__builder.OpenElement(106, "section");
			__builder.AddAttribute(107, "class", "panel");
			__builder.OpenElement(108, "h2");
			__builder.AddContent(109, W["About"]);
			__builder.CloseElement();
			__builder.OpenElement(110, "p");
			__builder.AddContent(111, W["Memory Pairs · Version 1.0. An offline matching game for ages 4–9."]);
			__builder.CloseElement();
			__builder.OpenElement(112, "button");
			__builder.AddAttribute(113, "onclick", EventCallback.Factory.Create<MouseEventArgs>((object)this, (Action)Lock));
			__builder.AddContent(114, W["Lock Parent Area"]);
			__builder.CloseElement();
			__builder.CloseElement();
		}
		__builder.OpenElement(115, "p");
		__builder.AddAttribute(116, "aria-live", "polite");
		__builder.AddContent(117, W[message]);
		__builder.CloseElement();
	}

	protected override void OnInitialized()
	{
		Question();
		State.Backgrounded += Background;
	}

	private void Background()
	{
		InvokeAsync(() =>
		{
			Lock();
			StateHasChanged();
		});
	}

	private void Question()
	{
		a = RandomNumberGenerator.GetInt32(12, 26);
		b = RandomNumberGenerator.GetInt32(4, 10);
		c = RandomNumberGenerator.GetInt32(2, 15);
		answer = "";
	}

	private void Unlock()
	{
		open = int.TryParse(answer, out var result) && result == a * b + c;
		message = (open ? "" : "Try a new question.");
		Question();
	}

	private void Lock()
	{
		open = false;
		phrase = "";
		Cancel();
		message = "";
		Question();
	}

	private void Cancel()
	{
		pending = null;
		candidate = null;
	}

	private void Ask(string action)
	{
		Cancel();
		pending = action;
		message = "";
	}

	private async Task Confirm()
	{
		if (!open || busy || pending == null)
		{
			return;
		}
		busy = true;
		try
		{
			switch (pending)
			{
			case "Clear history":
				await State.EditAsync((Meadow d) =>
				{
					d.Current.History.Clear();
					if (d.Current.Game?.Finish != null)
					{
						d.Current.Game = null;
					}
				});
				break;
			case "Reset this player’s progress":
				await State.EditAsync((Meadow d) =>
				{
					Player current = d.Current;
					current.Game = null;
					current.Unlocked = 1;
					current.Stars.Clear();
					current.History.Clear();
					int num = (current.Peeks = 1);
					int hints = (current.Shuffles = num);
					current.Hints = hints;
				});
				break;
			case "Delete all local data":
				await State.ReplaceAsync(null);
				Lock();
				Nav.NavigateTo("/guide");
				return;
			case "Import JSON":
				if (candidate != null)
				{
					await State.ReplaceAsync(candidate);
				}
				break;
			}
			message = ((State.Error == null) ? "Changes saved." : State.Error);
		}
		catch
		{
			message = "The change could not be saved.";
		}
		finally
		{
			busy = false;
			Cancel();
		}
	}

	private bool CanBackup()
	{
		if (!open || busy)
		{
			return false;
		}
		int length = phrase.Length;
		if (length >= 10 && length <= 128)
		{
			return true;
		}
		message = "Use a passphrase of 10–128 characters.";
		return false;
	}

	private async Task Export()
	{
		if (!CanBackup())
		{
			return;
		}
		busy = true;
		string password = phrase;
		Meadow snapshot = State.Data;
		try
		{
			byte[] bytes = await Task.Run(() => DataProtection.Export(snapshot, password));
			if (open)
			{
				message = ((await Backup.SaveAsync(bytes)) ? "Backup saved." : "Cancelled.");
			}
		}
		catch
		{
			message = "The backup could not be saved.";
		}
		finally
		{
			busy = false;
			phrase = "";
		}
	}

	private async Task Import()
	{
		if (!CanBackup())
		{
			return;
		}
		busy = true;
		string password = phrase;
		try
		{
			byte[] bytes = await Backup.PickAsync();
			if (bytes == null)
			{
				message = "Cancelled.";
				return;
			}
			candidate = await Task.Run(() => DataProtection.Import(bytes, password));
			pending = "Import JSON";
			message = "Backup checked. Confirm to replace all players.";
		}
		catch
		{
			Cancel();
			message = "Check the backup file and passphrase.";
		}
		finally
		{
			busy = false;
			phrase = "";
		}
	}

	public void Dispose()
	{
		State.Backgrounded -= Background;
		Lock();
	}
}
