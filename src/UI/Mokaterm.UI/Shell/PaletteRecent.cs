using Moka.Red.Feedback.CommandPalette;

namespace Mokaterm.UI.Shell;

/// <summary>
/// Keeps the palette's Recent group across starts, in the plain <c>ui-state</c> document, while the shell is mounted.
/// The list holds command ids, and a login's command is named by the login's id, so no host or user name reaches the file.
/// </summary>
internal sealed class PaletteRecent
{
	private readonly IMokaCommandPaletteService _palette;
	private readonly UiStateStore _uiState;

	public PaletteRecent(IMokaCommandPaletteService palette, UiStateStore uiState)
	{
		_palette = palette;
		_uiState = uiState;
	}

	public void Start()
	{
		_palette.SetRecent(_uiState.Current.PaletteRecent);
		_palette.RecentChanged += OnRecentChanged;
	}

	public void Stop() => _palette.RecentChanged -= OnRecentChanged;

	private void OnRecentChanged()
	{
		IReadOnlyList<string> recent = _palette.Recent;
		_uiState.Update(state => state.PaletteRecent.SequenceEqual(recent, StringComparer.Ordinal)
			? state
			: state with { PaletteRecent = recent });
	}
}
