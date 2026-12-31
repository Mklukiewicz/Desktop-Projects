using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using ToDoApp.Core.Models;
using ToDoApp.UI.Windows;
using ToDoApp.UI.ViewModels;

namespace ToDoApp.UI.Pages
{
    /// <summary>
    /// Interaction logic for DailyTasksPage.xaml
    /// </summary>
    public partial class DailyTasksPage : UserControl
    {
        private readonly DailyTaskItemViewModel _viewModel;

        private readonly DispatcherTimer _dailyTimer =
            new DispatcherTimer();

        private Point _dragStartPoint;

        private DailyTaskItem? _draggedTask;

        private bool _isDragging;

        public DailyTasksPage(
            DailyTaskItemViewModel viewModel)
        {
            _viewModel = viewModel;

            InitializeComponent();

            DataContext = _viewModel;

            // Sprawdzanie zmiany dnia

            _dailyTimer.Interval =
                TimeSpan.FromSeconds(30);

            _dailyTimer.Tick += DailyTimer_Tick;

            // Zdarzenia strony

            Loaded += DailyTasksPage_Loaded;

            Unloaded += DailyTasksPage_Unloaded;
        }

        // Wczytywanie strony

        private void DailyTasksPage_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            _viewModel.CheckDateCommand.Execute(null);

            _dailyTimer.Start();
        }

        // Opuszczenie strony

        private void DailyTasksPage_Unloaded(
            object sender,
            RoutedEventArgs e)
        {
            _dailyTimer.Stop();

            _draggedTask = null;
        }

        // Automatyczne sprawdzanie daty

        private void DailyTimer_Tick(
            object? sender,
            EventArgs e)
        {
            _viewModel.CheckDateCommand.Execute(null);
        }

        // Odhaczanie zadania

        private void DailyTaskCheckBox_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not CheckBox checkBox)
                return;

            if (checkBox.DataContext is not DailyTaskItem item)
                return;

            checkBox.GetBindingExpression(
                CheckBox.IsCheckedProperty)?.UpdateTarget();

            if (!_viewModel.CanModifyTasks)
                return;

            _viewModel.ToggleDailyTaskCommand.Execute(item);
        }

        // Dodawanie zadania

        private void AddDailyTaskButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (!_viewModel.CanModifyTasks)
                return;

            var window = new AddDailyTaskWindow();

            window.Owner = Window.GetWindow(this);

            if (window.ShowDialog() == true &&
                window.NewDailyTaskItem != null)
            {
                _viewModel.AddDailyTaskCommand.Execute(
                    window.NewDailyTaskItem);
            }
        }

        // Usuwanie zadania

        private void RemoveDailyTaskButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (!_viewModel.CanModifyTasks)
                return;

            if (sender is Button button &&
                button.Tag is DailyTaskItem item)
            {
                var result = MessageBox.Show(
                    $"Czy na pewno chcesz usunąć zadanie: {item.Name}?",
                    "Usuwanie zadania",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                    return;

                _viewModel.DeleteDailyTaskCommand.Execute(item);
            }
        }

        // Drag & Drop – rozpoczęcie

        private void DragHandle_PreviewMouseLeftButtonDown(
            object sender,
            MouseButtonEventArgs e)
        {
            if (!_viewModel.CanModifyTasks)
                return;

            if (sender is FrameworkElement element &&
                element.DataContext is DailyTaskItem item)
            {
                _dragStartPoint =
                    e.GetPosition(DailyTasksListBox);

                _draggedTask = item;
            }
        }

        // Drag & Drop – ruch myszy

        private void DragHandle_PreviewMouseMove(
            object sender,
            MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed)
            {
                _draggedTask = null;
                return;
            }

            if (!_viewModel.CanModifyTasks ||
                _draggedTask == null ||
                _isDragging)
            {
                return;
            }

            Point currentPosition =
                e.GetPosition(DailyTasksListBox);

            Vector difference =
                _dragStartPoint - currentPosition;

            if (Math.Abs(difference.X) <
                    SystemParameters.MinimumHorizontalDragDistance &&
                Math.Abs(difference.Y) <
                    SystemParameters.MinimumVerticalDragDistance)
            {
                return;
            }

            _isDragging = true;

            try
            {
                DragDrop.DoDragDrop(
                    DailyTasksListBox,
                    _draggedTask,
                    DragDropEffects.Move);
            }
            finally
            {
                _draggedTask = null;
                _isDragging = false;
            }
        }

        // Drag & Drop – zwolnienie przycisku

        private void DragHandle_PreviewMouseLeftButtonUp(
            object sender,
            MouseButtonEventArgs e)
        {
            _draggedTask = null;
        }

        // Drag & Drop – sprawdzanie miejsca docelowego

        private void DailyTasksListBox_DragOver(
            object sender,
            DragEventArgs e)
        {
            e.Effects = DragDropEffects.None;

            if (_viewModel.CanModifyTasks &&
                e.Data.GetData(typeof(DailyTaskItem))
                    is DailyTaskItem source)
            {
                var target = GetTargetTask(e);

                if (target != null &&
                    source.Id != target.Id &&
                    source.IsCompleted == target.IsCompleted)
                {
                    e.Effects = DragDropEffects.Move;
                }
            }

            e.Handled = true;
        }

        // Drag & Drop – upuszczenie zadania

        private async void DailyTasksListBox_Drop(
            object sender,
            DragEventArgs e)
        {
            e.Handled = true;
            e.Effects = DragDropEffects.None;

            if (!_viewModel.CanModifyTasks)
                return;

            if (e.Data.GetData(typeof(DailyTaskItem))
                is not DailyTaskItem source)
            {
                return;
            }

            var target = GetTargetTask(e);

            if (target == null ||
                source.Id == target.Id ||
                source.IsCompleted != target.IsCompleted)
            {
                return;
            }

            e.Effects = DragDropEffects.Move;

            await _viewModel.MoveDailyTaskAsync(
                source,
                target);
        }

        // Pobranie zadania docelowego

        private DailyTaskItem? GetTargetTask(
            DragEventArgs e)
        {
            if (e.OriginalSource is not DependencyObject element)
                return null;

            var container = ItemsControl.ContainerFromElement(
                DailyTasksListBox,
                element) as ListBoxItem;

            return container?.DataContext as DailyTaskItem;
        }
    }
}
