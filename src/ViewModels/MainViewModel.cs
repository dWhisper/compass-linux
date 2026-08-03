using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using COMPASS.Models;
using COMPASS.Services;
using COMPASS.Tools;
using COMPASS.ViewModels.Layouts;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace COMPASS.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        public MainViewModel()
        {
            Logger.Init();
            ViewModelBase.MVM = this;

            //Load everything
            UpgradeSettings();
            CollectionVM = new(this);
            _currentLayout = LayoutViewModel.GetLayout();
            LeftDockVM = new(this);
            CodexInfoVM = new(this);
            // TODO Phase 2/3: re-wire SettingsViewModel once it's ported off WPF

            //Update stuff
            WebDriverService.InitWebdriver();
            // TODO Phase 2: auto-update is Windows-only (AutoUpdater.NET); Linux uses Flatpak/Flathub,
            // macOS needs a separate update mechanism. InitAutoUpdates() is parked until then.

            //Start timer that periodically checks if there is an internet connection
            InitConnectionTimer();
        }

        #region Init Functions

        private void UpgradeSettings()
        {
            if (Properties.Settings.Default.justUpdated)
            {
                try
                {
                    Properties.Settings.Default.Upgrade();
                    Properties.Settings.Default.justUpdated = false;
                    Properties.Settings.Default.Save();
                }
                catch (Exception ex)
                {
                    Logger.Error("Failed to Update & Save Preferences", ex);
                }
            }
        }

        // TODO Phase 2: Windows-only (AutoUpdater.NET). Linux uses Flatpak/Flathub for updates;
        // macOS needs its own mechanism. Parked here, not called, until that's designed.
        // private void InitAutoUpdates() { ... }

        private void InitConnectionTimer()
        {
            //Start internet checkup timer
            DispatcherTimer checkConnectionTimer = new();
            checkConnectionTimer.Tick += (_, _) => Task.Run(() => IsOnline = IOService.PingURL());
            checkConnectionTimer.Interval = new TimeSpan(0, 0, 10);
            checkConnectionTimer.Start();
            //to check right away on startup
            Task.Run(() => IsOnline = IOService.PingURL());
        }

        #endregion

        #region Properties

        public static bool SaveOnClose { get; set; } = true;

        private bool _isOnline;
        public bool IsOnline
        {
            get => _isOnline;
            private set => SetProperty(ref _isOnline, value);
        }

        public string VersionName => $"v{Reflection.Version}";
        public ProgressViewModel ProgressVM => ProgressViewModel.GetInstance();

        #endregion

        #region ViewModels

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        public static CollectionViewModel CollectionVM { get; private set; }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

        public CollectionViewModel BindableCollectionVM => CollectionVM; //because binding to static properties sucks

        private LayoutViewModel _currentLayout;
        public LayoutViewModel CurrentLayout
        {
            get => _currentLayout;
            set => SetProperty(ref _currentLayout, value);
        }

        public LeftDockViewModel LeftDockVM { get; init; }

        public CodexInfoViewModel CodexInfoVM { get; init; }

        #endregion

        #region Commands and Methods

        //Open settings
        // TODO Phase 3: re-wire once SettingsWindow/SettingsViewModel are ported to Avalonia
        private RelayCommand<string>? _openSettingsCommand;
        public RelayCommand<string> OpenSettingsCommand => _openSettingsCommand ??= new(OpenSettings);
        public void OpenSettings(string? tab = "")
        {
        }

        //check updates
        // TODO Phase 3: re-wire once SettingsViewModel is ported to Avalonia
        private RelayCommand? _checkForUpdatesCommand;
        public RelayCommand CheckForUpdatesCommand => _checkForUpdatesCommand ??= new(() => { });

        private RelayCommand? _navigateToLinkTree;
        public RelayCommand NavigateToLinkTree => _navigateToLinkTree ??= new(()
            => Process.Start(new ProcessStartInfo(@"https://linktr.ee/compassapp") { UseShellExecute = true }));

        //Change Layout
        private RelayCommand<LayoutViewModel.Layout>? _changeLayoutCommand;
        public RelayCommand<LayoutViewModel.Layout> ChangeLayoutCommand => _changeLayoutCommand ??= new(ChangeLayout);
        public void ChangeLayout(LayoutViewModel.Layout layout) => CurrentLayout = LayoutViewModel.GetLayout(layout);
        #endregion
    }
}
