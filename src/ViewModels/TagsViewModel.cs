using Autofac;
using CommunityToolkit.Mvvm.Input;
using COMPASS.Interfaces;
using COMPASS.Models;
using COMPASS.Models.Enums;
using COMPASS.Models.Filters;
using COMPASS.Services;
using COMPASS.Tools;
using COMPASS.ViewModels.Import;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace COMPASS.ViewModels
{
    public class TagsViewModel : ViewModelBase, IDealsWithTabControl
    {
        public TagsViewModel(CodexCollection codexCollection, FilterViewModel filterVM)
        {
            _codexCollection = codexCollection;
            _filterVM = filterVM;
            BuildTagTreeView();
        }

        private readonly CodexCollection _codexCollection;
        private readonly FilterViewModel _filterVM;

        //Tag for Context Menu
        private Tag? _contextTag;
        public Tag? ContextTag
        {
            get => _contextTag;
            set
            {
                SetProperty(ref _contextTag, value);
                SortChildrenCommand.NotifyCanExecuteChanged();
            }
        }

        //Selected tab from tabControl with options to add tags
        private int _selectedTab = 0;
        public int SelectedTab
        {
            get => _selectedTab;
            set
            {
                if (value > 0) Collapsed = false;
                switch (value)
                {
                    case 1:
                        AddTag();
                        break;
                    case 2:
                        AddGroup();
                        break;
                }
                SetProperty(ref _selectedTab, value);
            }
        }

        private bool _collapsed = false;
        public bool Collapsed
        {
            get => _collapsed;
            set
            {
                SetProperty(ref _collapsed, value);
                if (value) SelectedTab = 0;
            }
        }

        //TreeViewSource with hierarchy
        private ObservableCollection<TreeViewNode> _treeViewSource = new();
        public ObservableCollection<TreeViewNode> TreeViewSource
        {
            get => _treeViewSource;
            set => SetProperty(ref _treeViewSource, value);
        }

        public void BuildTagTreeView()
        {
            List<TreeViewNode> newTreeViewSource = _codexCollection.RootTags.Select(tag => new TreeViewNode(tag)).ToList();

            // transfer expanded property
            if (TreeViewSource.Any())
            {
                var oldNodes = TreeViewSource.Flatten().ToList();
                foreach (TreeViewNode newNode in newTreeViewSource.Flatten())
                {
                    newNode.Expanded = oldNodes.Find(n => n.Tag == newNode.Tag)?.Expanded ?? newNode.Expanded;
                }
            }
            TreeViewSource = new(newTreeViewSource);
        }

        //Tag Creation ViewModel
        private IEditViewModel? _addTagViewModel;
        public IEditViewModel? AddTagViewModel
        {
            get => _addTagViewModel;
            set => SetProperty(ref _addTagViewModel, value);
        }

        //Group Creation ViewModel
        private IEditViewModel? _addGroupViewModel;
        public IEditViewModel? AddGroupViewModel
        {
            get => _addGroupViewModel;
            set => SetProperty(ref _addGroupViewModel, value);
        }

        //Add Tag Buttons

        private RelayCommand? _addTagCommand;
        public RelayCommand AddTagCommand => _addTagCommand ??= new(AddTag);
        public void AddTag() => AddTagViewModel = new TagEditViewModel(null, true);


        private RelayCommand? _addGroupCommand;
        public RelayCommand AddGroupCommand => _addGroupCommand ??= new(AddGroup);
        public void AddGroup()
        {
            Tag newTag = new()
            {
                IsGroup = true,
            };
            AddGroupViewModel = new TagEditViewModel(newTag, true);
        }

        private RelayCommand<object[]>? _addTagFilterCommand;
        public RelayCommand<object[]> AddTagFilterCommand => _addTagFilterCommand ??= new(AddTagFilterHelper);
        public void AddTagFilterHelper(object[]? par)
        {
            if (par == null) return;
            //needed because relay command only takes functions with one arg
            Tag tag = (Tag)par[0];
            bool include = (bool)par[1];
            _filterVM.AddFilter(new TagFilter(tag), include);
        }

        // TODO Phase 3: show ImportTagsWindow (WPF) once ported to Avalonia
        private RelayCommand? _importTagsFromOtherCollectionsCommand;
        public RelayCommand ImportTagsFromOtherCollectionsCommand => _importTagsFromOtherCollectionsCommand ??= new(ImportTagsFromOtherCollections);
        public void ImportTagsFromOtherCollections()
        {
        }

        private AsyncRelayCommand? _importTagsFromSatchelCommand;
        public AsyncRelayCommand ImportTagsFromSatchelCommand => _importTagsFromSatchelCommand ??= new(ImportTagsFromSatchel);
        public async Task ImportTagsFromSatchel()
        {
            var collectionToImport = await IOService.OpenSatchel();

            if (collectionToImport == null)
            {
                Logger.Warn("Failed to open file");
                return;
            }

            var importVM = new ImportTagsViewModel(collectionToImport);

            if (!importVM.TagsSelectorVM.HasTags)
            {
                Notification noTagsFound = new("No Tags found", $"{collectionToImport.DirectoryName[2..]} does not contain tags");
                App.Container.ResolveKeyed<INotificationService>(NotificationDisplayType.Windowed).Show(noTagsFound);
                return;
            }
        }

        private RelayCommand? _exportTagsCommand;
        public RelayCommand ExportTagsCommand => _exportTagsCommand ??= new(ExportTags);
        // TODO Phase 3: depends on ExportCollectionViewModel/CollectionContentSelectorViewModel
        // (CollectionViewSource-based, parked) and ExportCollectionWizard (WPF window, not yet
        // ported). Re-wire once both are ported to Avalonia.
        public void ExportTags()
        {
        }

        // TODO Phase 3: tag-tree drag-and-drop reordering was implemented here via
        // GongSolutions.Wpf.DragDrop's IDropTarget. Re-implement using Avalonia's DragDrop API
        // (validated in the Phase 0 spike), converting TreeViewSource back to Tags as before.

        #region Tag Context Menu
        private RelayCommand? _createChildCommand;
        public RelayCommand CreateChildCommand => _createChildCommand ??= new(CreateChildTag);
        private void CreateChildTag()
        {
            if (ContextTag is not null)
            {
                Tag newTag = new(MainViewModel.CollectionVM.CurrentCollection.AllTags)
                {
                    Parent = ContextTag,
                    SerializableBackgroundColor = null,
                };
                // TODO Phase 3: show TagPropWindow (WPF) once ported to Avalonia
            }
        }

        private RelayCommand? _sortChildrenCommand;
        public RelayCommand SortChildrenCommand => _sortChildrenCommand ??= new(SortChildren, CanSortChildren);
        public void SortChildren()
        {
            SortChildren(ContextTag);
            BuildTagTreeView();
        }
        public void SortChildren(Tag? tag)
        {
            if (tag is null) return;
            tag.Children = new(tag.Children.OrderBy(t => t.Content));
            foreach (Tag child in tag.Children)
            {
                SortChildren(child);
            }
        }
        public bool CanSortChildren() => CanSortChildren(ContextTag);
        public bool CanSortChildren(Tag? tag) => tag?.Children.Any() == true;

        private RelayCommand? _sortAllTagsCommand;
        public RelayCommand SortAllTagsCommand => _sortAllTagsCommand ??= new(SortAllTags);
        public void SortAllTags()
        {
            Tag t = new()
            {
                Children = new(MainViewModel.CollectionVM.CurrentCollection.RootTags)
            };
            SortChildren(t);
            MainViewModel.CollectionVM.CurrentCollection.RootTags = t.Children.ToList();
            BuildTagTreeView();
        }

        private RelayCommand? _editTagCommand;
        public RelayCommand EditTagCommand => _editTagCommand ??= new(EditTag);
        public void EditTag()
        {
            if (ContextTag is not null)
            {
                // TODO Phase 3: show TagPropWindow (WPF) once ported to Avalonia
            }
        }

        private RelayCommand? _deleteTagCommand;
        public RelayCommand DeleteTagCommand => _deleteTagCommand ??= new(DeleteTag);
        public void DeleteTag()
        {
            //tag to delete is context, because DeleteTag is called from context menu
            if (ContextTag is null) return;
            MainViewModel.CollectionVM.CurrentCollection.DeleteTag(ContextTag);
            _filterVM.RemoveFilter(new TagFilter(ContextTag));

            //Go over all files and remove the tag from tag list
            foreach (var f in _codexCollection.AllCodices)
            {
                f.Tags.Remove(ContextTag);
            }

            BuildTagTreeView();
        }
        #endregion
    }
}
