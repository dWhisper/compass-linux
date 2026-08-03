using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using AvaloniaSpike.ViewModels;

namespace AvaloniaSpike.Views;

public partial class MainWindow : Window
{
    private static readonly DataFormat<string> TagIndexFormat = DataFormat.CreateInProcessFormat<string>("compass-tag-index");

    public MainWindow()
    {
        InitializeComponent();

        TagList.AddHandler(DragDrop.DropEvent, TagList_Drop);
        TagList.AddHandler(DragDrop.DragOverEvent, TagList_DragOver);
    }

    private async void TagListItem_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is not Control { DataContext: string tag })
        {
            Console.WriteLine($"[dragdrop] PointerPressed ignored, sender={sender}");
            return;
        }

        var tags = ((MainViewModel)DataContext!).Tags;
        var data = new DataTransfer();
        data.Add(DataTransferItem.Create(TagIndexFormat, tags.IndexOf(tag).ToString()));

        Console.WriteLine($"[dragdrop] starting DoDragDropAsync for '{tag}'");
        try
        {
            var result = await DragDrop.DoDragDropAsync(e, data, DragDropEffects.Move);
            Console.WriteLine($"[dragdrop] DoDragDropAsync completed with result={result}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[dragdrop] DoDragDropAsync threw: {ex}");
        }
    }

    private void TagList_DragOver(object? sender, DragEventArgs e)
    {
        e.DragEffects = e.DataTransfer.Contains(TagIndexFormat) ? DragDropEffects.Move : DragDropEffects.None;
        Console.WriteLine($"[dragdrop] DragOver, effects={e.DragEffects}");
    }

    private void TagList_Drop(object? sender, DragEventArgs e)
    {
        Console.WriteLine("[dragdrop] Drop fired");
        if (!e.DataTransfer.Contains(TagIndexFormat))
        {
            Console.WriteLine("[dragdrop] Drop rejected, format not present");
            return;
        }

        var sourceIndexText = e.DataTransfer.TryGetValue(TagIndexFormat);
        var targetItem = (e.Source as Visual)?.FindAncestorOfType<ListBoxItem>(includeSelf: true);

        var tags = ((MainViewModel)DataContext!).Tags;
        if (targetItem?.DataContext is not string targetTag || !int.TryParse(sourceIndexText, out var sourceIndex))
        {
            return;
        }

        var targetIndex = tags.IndexOf(targetTag);
        if (sourceIndex < 0 || targetIndex < 0 || sourceIndex == targetIndex)
        {
            return;
        }

        tags.Move(sourceIndex, targetIndex);
    }
}
