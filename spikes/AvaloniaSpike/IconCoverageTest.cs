using System;
using System.Linq;
using Material.Icons;

namespace AvaloniaSpike;

// Headless console path for Phase 0 spike validation, not part of the app proper.
static class IconCoverageTest
{
    // Every distinct materialDesign:PackIcon Kind used across the WPF app's XAML.
    private static readonly string[] UsedIcons =
    [
        "AlertDecagram", "ArrowCollapseLeft", "ArrowCollapseRight", "Autorenew", "BackupRestore",
        "Barcode", "BarcodeScan", "BookAdd", "BookImage", "BookInformationVariant",
        "BookOpenBlankVariant", "BookPlus", "BookPlusOutline", "BookRemove", "Bookshelf", "Bug",
        "Calendar", "Check", "CheckboxBlankOutline", "Clear", "Close", "CloseCircleOutline", "Cog",
        "Compass", "DatabaseCog", "Delete", "DeleteForever", "DotsVertical", "Edit", "Favorite",
        "File", "FileCode", "FileDocumentArrowRight", "FileDocumentMultiple", "FileDocumentRemove",
        "FileDocumentRemoveOutline", "FileImport", "FileMoveOutline", "FileMultipleOutline",
        "FileOutline", "FilePlusOutline", "FileRefreshOutline", "Filter", "FilterRemove", "Folder",
        "FolderDownload", "FolderEdit", "FolderEyeOutline", "FolderMove", "FolderMoveOutline",
        "FolderOpen", "FolderPlus", "FolderPlusOutline", "FolderRefresh", "FolderUpload", "FolderZip",
        "FormatListText", "GoogleDrive", "Heart", "History", "Home", "ImageRefreshOutline",
        "ImageSyncOutline", "InfoCircleOutline", "InfoOutline", "InformationCircleOutline", "Library",
        "Link", "LinkPlus", "MenuDown", "MenuLeft", "MenuRight", "MenuUp", "MinusCircleOutline",
        "Pencil", "Plus", "PlusCircleOutline", "RenameBox", "Sack", "Search", "Settings", "Sort",
        "TagAdd", "TagArrowDownOutline", "TagArrowUpOutline", "TagMultiple", "TagMultipleOutline",
        "TagPlusOutline", "TextLong", "Trash", "TuneVariant", "Update", "ViewCompact",
        "ViewDashboardEdit", "ViewGrid", "ViewHeadline", "ViewModule", "Warning", "Web", "WebOff",
        "WindowClose", "WindowMaximize", "WindowMinimize", "WindowRestore"
    ];

    public static void Run()
    {
        var kindNames = Enum.GetNames<MaterialIconKind>().ToHashSet(StringComparer.Ordinal);

        var matched = UsedIcons.Where(kindNames.Contains).ToList();
        var missing = UsedIcons.Except(matched).ToList();

        Console.WriteLine($"Total icons used in COMPASS WPF app: {UsedIcons.Length}");
        Console.WriteLine($"Matched directly in Material.Icons.Avalonia MaterialIconKind: {matched.Count}");
        Console.WriteLine($"Missing / renamed: {missing.Count}");
        if (missing.Count > 0)
        {
            Console.WriteLine("Missing: " + string.Join(", ", missing));
        }
    }
}
