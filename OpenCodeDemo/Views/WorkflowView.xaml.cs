namespace OpenCodeDemo.Views;

using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using OpenCodeDemo.ViewModels;

public partial class WorkflowView : UserControl
{
    private Point _startPoint;
    private int _dragIndex = -1;

    public WorkflowView()
    {
        InitializeComponent();
        Loaded += WorkflowView_Loaded;
    }

    private void WorkflowView_Loaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is WorkflowViewModel vm && vm.LogService?.LogEntries is INotifyCollectionChanged collection)
        {
            collection.CollectionChanged += (s, args) =>
            {
                if (LogListBox.Items.Count > 0)
                {
                    LogListBox.ScrollIntoView(LogListBox.Items[LogListBox.Items.Count - 1]);
                }
            };
        }
    }

    private void LogTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (sender is TextBox textBox)
        {
            textBox.ScrollToEnd();
        }
    }

    private void ListBox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _startPoint = e.GetPosition(null);
    }

    private void ListBox_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed) return;

        var diff = _startPoint - e.GetPosition(null);
        if (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance ||
            Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance)
        {
            var listBox = sender as ListBox;
            var listBoxItem = FindAncestor<ListBoxItem>((DependencyObject)e.OriginalSource);
            if (listBoxItem != null && listBox != null)
            {
                _dragIndex = listBox.ItemContainerGenerator.IndexFromContainer(listBoxItem);
                var data = new DataObject(typeof(int), _dragIndex);
                DragDrop.DoDragDrop(listBoxItem, data, DragDropEffects.Move);
            }
        }
    }

    private void ListBox_Drop(object sender, DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(typeof(int))) return;

        var listBox = sender as ListBox;
        if (listBox == null) return;

        var dropPosition = e.GetPosition(listBox);
        var targetIndex = GetClosestIndex(listBox, dropPosition);

        var dragIndex = (int)e.Data.GetData(typeof(int));
        if (dragIndex >= 0 && targetIndex >= 0 && dragIndex != targetIndex)
        {
            if (listBox.DataContext is WorkflowViewModel vm)
            {
                vm.Steps.Move(dragIndex, targetIndex);
                vm.UpdateStepIndices();
                vm.SelectedStep = vm.Steps[targetIndex];
            }
        }
    }

    private static T? FindAncestor<T>(DependencyObject current) where T : DependencyObject
    {
        while (current != null)
        {
            if (current is T t) return t;
            current = VisualTreeHelper.GetParent(current);
        }
        return null;
    }

    private static int GetClosestIndex(ListBox listBox, Point point)
    {
        int index = 0;
        double minDistance = double.MaxValue;
        for (int i = 0; i < listBox.Items.Count; i++)
        {
            var container = listBox.ItemContainerGenerator.ContainerFromIndex(i) as ListBoxItem;
            if (container != null)
            {
                var bounds = VisualTreeHelper.GetDescendantBounds(container);
                var transform = container.TransformToAncestor(listBox);
                var transformedBounds = transform.TransformBounds(bounds);
                var centerY = transformedBounds.Top + transformedBounds.Height / 2;
                var distance = Math.Abs(point.Y - centerY);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    index = i;
                }
            }
        }
        return index;
    }
}