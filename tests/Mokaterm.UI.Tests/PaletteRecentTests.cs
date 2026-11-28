using Microsoft.Extensions.Logging.Abstractions;
using Moka.Red.Feedback.CommandPalette;
using Mokaterm.UI.Shell;
using Mokaterm.UI.Tests.Fakes;

namespace Mokaterm.UI.Tests;

/// <summary>The palette's Recent group comes back on the next start, as ids only, and stops being written once the shell goes.</summary>
public sealed class PaletteRecentTests
{
	[Fact]
	public async Task Start_RestoresTheStoredList_AndARunIsStoredAsThePaletteKeepsIt()
	{
		await using UiStateStore uiState = NewStore();
		uiState.Update(state => state with { PaletteRecent = ["mokaterm.settings", "mokaterm.lock"] });
		MokaCommandPaletteService palette = new();
		PaletteRecent recent = new(palette, uiState);

		recent.Start();
		Assert.Equal(["mokaterm.settings", "mokaterm.lock"], palette.Recent);

		palette.SetRecent([.. Enumerable.Range(0, 50).Select(index => $"mokaterm.command{index}")]);
		Assert.Equal(palette.Recent, uiState.Current.PaletteRecent);
		Assert.True(uiState.Current.PaletteRecent.Count < 50);
	}

	[Fact]
	public async Task AfterStop_ARunIsNotStored()
	{
		await using UiStateStore uiState = NewStore();
		MokaCommandPaletteService palette = new();
		PaletteRecent recent = new(palette, uiState);

		recent.Start();
		recent.Stop();
		palette.SetRecent(["mokaterm.lock"]);

		Assert.Empty(uiState.Current.PaletteRecent);
	}

	private static UiStateStore NewStore() =>
		new(new MemoryAppDataStore(), TimeProvider.System, NullLogger<UiStateStore>.Instance);
}
