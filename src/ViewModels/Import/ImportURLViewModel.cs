using CommunityToolkit.Mvvm.Input;
using COMPASS.Models;
using COMPASS.Models.Enums;
using COMPASS.Services;
using COMPASS.Tools;
using System;
using System.Threading.Tasks;

namespace COMPASS.ViewModels.Import
{
    public class ImportURLViewModel : ViewModelBase
    {

        public ImportURLViewModel(ImportSource importSource)
        {
            _importSource = importSource;
            switch (importSource)
            {
                case ImportSource.GmBinder:
                    ImportTitle = "GM Binder";
                    ExampleURL = "https://www.gmbinder.com/share/";
                    break;
                case ImportSource.Homebrewery:
                    ImportTitle = "Homebrewery";
                    ExampleURL = "https://homebrewery.naturalcrit.com/share/";
                    ShowValidateDisableCheckbox = true;
                    break;
                case ImportSource.GoogleDrive:
                    ImportTitle = "Google Drive";
                    ExampleURL = "https://drive.google.com/file/";
                    break;
                case ImportSource.GenericURL:
                    ImportTitle = "Any URL";
                    ExampleURL = "https://";
                    break;
                case ImportSource.ISBN:
                    ImportTitle = "ISBN";
                    ExampleURL = "";
                    ShowScannerButton = true;
                    break;
            }
        }

        // TODO Phase 3: was a reference to the WPF ImportURLWindow hosting this ViewModel, used to
        // close itself on submit. Re-wire once that Window is ported to Avalonia.

        private readonly ImportSource _importSource;

        //configuration props
        public string ImportTitle { get; } = "";
        public string ExampleURL { get; init; } = "";
        public bool ShowValidateDisableCheckbox { get; init; } = false;
        public bool ShowScannerButton { get; init; } = false;

        //State props
        public bool ValidateURL { get; set; } = true;
        public bool ShowEditWhenDone { get; set; } = false;

        private string _inputURL = "";
        public string InputURL
        {
            get => _inputURL;
            set => SetProperty(ref _inputURL, value);
        }

        private string _importError = "";
        public string ImportError
        {
            get => _importError;
            set => SetProperty(ref _importError, value);
        }

        private AsyncRelayCommand? _submitUrlCommand;
        public AsyncRelayCommand SubmitURLCommand => _submitUrlCommand ??= new(SubmitURL);
        public async Task SubmitURL()
        {
            if (!InputURL.Contains(ExampleURL) && ValidateURL)
            {
                ImportError = $"'{InputURL}' is not a valid URL for {ImportTitle}";
                return;
            }
            if (!IOService.PingURL())
            {
                ImportError = "You need to be connected to the internet to import an online source.";
                return;
            }
            var progressVM = ProgressViewModel.GetInstance();
            progressVM.Log.Clear();
            progressVM.ResetCounter();
            progressVM.TotalAmount = 1;

            // TODO Phase 3: close the hosting window, show ProgressWindow, and show
            // CodexEditWindow (if ShowEditWhenDone) once those are ported to Avalonia.
            Codex newCodex = await ImportURLAsync();
        }

        private RelayCommand? _openBarcodeScannerCommand;
        public RelayCommand OpenBarcodeScannerCommand => _openBarcodeScannerCommand ??= new(OpenBarcodeScanner);
        private void OpenBarcodeScanner()
        {
            // TODO Phase 3: show BarcodeScanWindow (WPF, backed by the OpenCvSharp4/ZXing pipeline
            // validated in the Phase 0 spike) once ported to Avalonia.
        }

        public async Task<Codex> ImportURLAsync()
        {
            var progressVM = ProgressViewModel.GetInstance();
            progressVM.ResetCounter();

            //Step 1: add codex
            progressVM.Text = "Adding new item to Collection";
            Codex newCodex = new(MainViewModel.CollectionVM.CurrentCollection);
            if (_importSource == ImportSource.ISBN)
            {
                newCodex.Sources.ISBN = InputURL;
            }
            else
            {
                newCodex.Sources.SourceURL = InputURL;
            }
            MainViewModel.CollectionVM.CurrentCollection.AllCodices.Add(newCodex);
            progressVM.IncrementCounter();
            progressVM.ResetCounter();

            // Steps 2: Scrape metadata
            progressVM.Text = "Downloading Metadata";

            try
            {
                await CodexViewModel.StartGetMetaDataProcess(newCodex)
                .ContinueWith(_ =>
                {
                    progressVM.AddLogEntry(new(Severity.Info, "Metadata loaded."));
                    progressVM.ResetCounter();
                });
            }
            catch (OperationCanceledException ex)
            {
                Logger.Warn("Getting Metadata has been cancelled", ex);
                await Task.Run(() => ProgressViewModel.GetInstance().ConfirmCancellation());
                return newCodex;
            }

            // Step 3: Get Cover Art
            progressVM.Text = "Downloading Cover";
            try
            {
                await CoverService.GetCover(newCodex)
                 .ContinueWith(_ => progressVM.AddLogEntry(new(Severity.Info, "Cover loaded.")));
            }
            catch (OperationCanceledException ex)
            {
                Logger.Warn("Getting covers/thumbnails has been cancelled", ex);
                await Task.Run(() => ProgressViewModel.GetInstance().ConfirmCancellation());
                return newCodex;
            }

            //Complete import
            string logMsg = $"Imported {newCodex.Title}";
            Logger.Info(logMsg);
            progressVM.AddLogEntry(new LogEntry(Severity.Info, logMsg));

            return newCodex;
        }
    }
}
