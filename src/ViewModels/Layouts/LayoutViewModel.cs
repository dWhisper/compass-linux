using COMPASS.Models;
using COMPASS.Services;
using System;

namespace COMPASS.ViewModels.Layouts
{
    public abstract class LayoutViewModel : ViewModelBase
    {
        public enum Layout
        {
            List,
            Card,
            Tile,
            Home
        }

        // Should put this function separate Factory class for proper factory pattern
        // but I don't see the point, seems a lot of boilerplate without real advantages
        public static LayoutViewModel GetLayout(Layout? layout = null)
        {
            layout ??= PreferencesService.GetInstance().Preferences.UIState.StartupLayout;
            PreferencesService.GetInstance().Preferences.UIState.StartupLayout = (Layout)layout;
            return layout switch
            {
                Layout.Home => new HomeLayoutViewModel(),
                Layout.List => new ListLayoutViewModel(),
                Layout.Card => new CardLayoutViewModel(),
                Layout.Tile => new TileLayoutViewModel(),
                _ => throw new NotImplementedException(layout.ToString())
            };
        }

        public void UpdateDoVirtualization() => OnPropertyChanged(nameof(DoVirtualization));

        #region Properties

        public CodexViewModel CodexVM { get; init; } = new();

        //Selected File
        private Codex? _selectedCodex;
        public Codex? SelectedCodex
        {
            get => _selectedCodex;
            set => SetProperty(ref _selectedCodex, value);
        }

        public abstract bool DoVirtualization { get; }

        //Set Type of view
        public Layout LayoutType { get; init; }
        #endregion

        // TODO Phase 3: OS-level file drag-drop (importing files/folders dropped onto the app) was
        // implemented here via GongSolutions.Wpf.DragDrop's IDropTarget. Re-implement using
        // Avalonia's DragDrop API (validated in the Phase 0 spike) once Views are ported.
    }
}
