using CommunityToolkit.Mvvm.Input;
using COMPASS.Models;
using COMPASS.Services;
using COMPASS.Tools;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace COMPASS.ViewModels
{
    public class FileNotFoundViewModel
    {
        public FileNotFoundViewModel(Codex codex)
        {
            _codex = codex;
            // TODO Phase 3: WPF played a system exclamation sound here (Windows-only anyway);
            // pick a cross-platform notification cue if desired once the View is ported.
        }

        private Codex _codex;

        private AsyncRelayCommand? _findFileCommand;
        public AsyncRelayCommand FindFileCommand => _findFileCommand ??= new(FindFile);
        public async Task FindFile()
        {
            string? newFilePath = await IOService.PickFileAsync("Locate the file");

            if (newFilePath is not null)
            {
                //find the replaced parh of the path
                string oldPath = _codex.Sources.Path;
                string newPath = newFilePath;
                var (toReplace, replaceWith) = IOService.GetDifferingRoot(oldPath, newPath);

                //fix the path of this codex
                _codex.Sources.Path = newFilePath;
                int fixedRefs = 1;

                //try to fix the path of all codices
                var codicesWithBrokenPaths = MainViewModel.CollectionVM.CurrentCollection.AllCodices
                    .Where(c => c.Sources.HasOfflineSource() && !File.Exists(c.Sources.Path))
                    .ToList();
                foreach (var c in codicesWithBrokenPaths)
                {
                    if (c.Sources.Path.StartsWith(toReplace))
                    {
                        string possiblePath = Path.Combine(replaceWith, c.Sources.Path[toReplace.Length..]);
                        if (File.Exists(possiblePath))
                        {
                            c.Sources.Path = possiblePath;
                            fixedRefs++;
                        }
                    }
                }

                string message = $"Fixed {fixedRefs} broken references based on recent manual fix, {codicesWithBrokenPaths.Count - fixedRefs + 1} remaining.";
                Logger.Info(message);
                Logger.Debug(message);

                MainViewModel.CollectionVM.CurrentCollection.SaveCodices();
                CodexViewModel.OpenCodexLocally(_codex);
                SetDialogResult?.Invoke(true);
                CloseAction?.Invoke();
            }
        }

        private RelayCommand? _removePathCommand;
        public RelayCommand RemovePathCommand => _removePathCommand ??= new(RemovePath);
        private void RemovePath()
        {
            _codex.Sources.Path = "";
            CloseAction?.Invoke();
        }

        private RelayCommand? _deleteCodexCommand;
        public RelayCommand DeleteCodexCommand => _deleteCodexCommand ??= new(DeleteCodex);
        private void DeleteCodex()
        {
            CodexViewModel.DeleteCodex(_codex);
            SetDialogResult?.Invoke(true);
            CloseAction?.Invoke();
        }

        public Action? CloseAction;
        public Action<bool>? SetDialogResult;
    }
}
