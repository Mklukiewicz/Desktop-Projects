using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using ToDoApp.Core.Models;
using ToDoApp.UI.ViewModels;
using ToDoApp.UI.Windows;

namespace ToDoApp.UI.Pages
{
    /// <summary>
    /// Interaction logic for BudgetPage.xaml
    /// </summary>
    public partial class BudgetPage : UserControl
    {
        private readonly BudgetItemViewModel _viewModel;
        private bool _isInitialized = false;
        private DateTime _lastCheckedDate = DateTime.Today;

        private readonly DispatcherTimer _monthTimer = new DispatcherTimer();
        public BudgetPage(BudgetItemViewModel viewModel)
        {
            _viewModel = viewModel;

            InitializeComponent();

            DataContext = _viewModel;

            _isInitialized = true;

            // Sprawdzanie zmiany daty co 30 sekund
            _monthTimer.Interval = TimeSpan.FromSeconds(30);
            _monthTimer.Tick += MonthTimer_Tick;

            Loaded += BudgetPage_Loaded;
            Unloaded += BudgetPage_Unloaded;
        }

        private void AddBudgetItemButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_viewModel.CanModifyBudget)
                return;

            var window = new AddBudgetItemWindow(
                _viewModel.SelectedYear,
                _viewModel.SelectedMonth
            );

            window.Owner = Window.GetWindow(this);

            if (window.ShowDialog() == true &&
                window.NewBudgetItem != null)
            {
                _viewModel.AddBudgetItemCommand.Execute(
                    window.NewBudgetItem);
            }
        }



        private void RemoveBudgetItemButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_viewModel.CanModifyBudget)
                return;

            if (sender is Button button &&
                button.Tag is BudgetItem item)
            {
                var result = MessageBox.Show(
                    $"Czy na pewno chcesz usunąć: {item.Name}?",
                    "Usuwanie pozycji",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (result != MessageBoxResult.Yes)
                    return;

                _viewModel.DeleteBudgetItemCommand.Execute(item);
            }
        }

        private void SelectCurrentMonth()
        {
            _viewModel.SelectCurrentMonth();

            MonthTabControl.SelectedIndex =
                _viewModel.SelectedMonth - 1;

            HighlightCurrentMonth();
        }

        private void MonthTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_isInitialized)
                return;

            if (e.Source != MonthTabControl)
                return;

            if (MonthTabControl.SelectedIndex < 0)
                return;

            _viewModel.SelectedMonth =
                MonthTabControl.SelectedIndex + 1;
        }

        private void PreviousYearButton_Click(
     object sender, RoutedEventArgs e)
        {
            _viewModel.PreviousYearCommand.Execute(null);

            HighlightCurrentMonth();
        }

        private void NextYearButton_Click(
            object sender, RoutedEventArgs e)
        {
            _viewModel.NextYearCommand.Execute(null);

            HighlightCurrentMonth();
        }

        private void HighlightCurrentMonth()
        {
            for (int i = 0; i < MonthTabControl.Items.Count; i++)
            {
                if (MonthTabControl.Items[i] is TabItem tab)
                {
                    bool isCurrent =
                        _viewModel.SelectedYear == DateTime.Today.Year &&
                        i + 1 == DateTime.Today.Month;

                    tab.Foreground = isCurrent
                        ? Brushes.ForestGreen
                        : Brushes.Black;

                    tab.FontWeight = isCurrent
                        ? FontWeights.Bold
                        : FontWeights.Normal;

                    tab.Tag = isCurrent
                        ? "CurrentMonth"
                        : null;
                }
            }
        }

        private void UpdateMonthHeaders()
        {
            var culture = new CultureInfo("pl-PL");

            for (int i = 0; i < MonthTabControl.Items.Count; i++)
            {
                if (MonthTabControl.Items[i] is not TabItem tab)
                    continue;

                int month = i + 1;

                string monthName = culture.DateTimeFormat
                    .GetMonthName(month);

                monthName = culture.TextInfo.ToTitleCase(monthName);

                var headerPanel = new StackPanel
                {
                    Orientation = Orientation.Vertical,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };

                // Nazwa miesiąca
                var monthNameText = new TextBlock
                {
                    Text = monthName,
                    FontSize = 14,
                    HorizontalAlignment = HorizontalAlignment.Center
                };

                headerPanel.Children.Add(monthNameText);

                // Saldo zakończonego miesiąca
                if (_viewModel.DataLoaded &&
                    _viewModel.IsCompletedMonth(
                        _viewModel.SelectedYear, month))
                {
                    float balance = _viewModel.GetMonthlyBalance(
                        _viewModel.SelectedYear, month);

                    var balanceText = new TextBlock
                    {
                        Text = balance.ToString(
                            "+#,##0.00;-#,##0.00;0.00", culture) + " zł",

                        FontSize = 12,
                        FontWeight = FontWeights.SemiBold,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        Margin = new Thickness(0, 3, 0, 0),

                        Foreground = balance > 0
                            ? Brushes.ForestGreen
                            : balance < 0
                                ? Brushes.Red
                                : Brushes.Gray
                    };

                    headerPanel.Children.Add(balanceText);
                }

                tab.Header = headerPanel;
            }
        }

        private void ViewModel_PropertyChanged(object? sender,PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(BudgetItemViewModel.DataLoaded) ||
                e.PropertyName == nameof(BudgetItemViewModel.SelectedYear) ||
                e.PropertyName == nameof(BudgetItemViewModel.CurrentMonth))
            {
                UpdateMonthHeaders();
            }
        }

        private void BudgetPage_Loaded(
    object sender, RoutedEventArgs e)
        {
            _lastCheckedDate = DateTime.Today;

            _viewModel.PropertyChanged -= ViewModel_PropertyChanged;
            _viewModel.PropertyChanged += ViewModel_PropertyChanged;

            SelectCurrentMonth();

            UpdateMonthHeaders();

            if (!_viewModel.DataLoaded && !_viewModel.IsBusy)
            {
                _viewModel.LoadBudgetItemsCommand.Execute(null);
            }

            _monthTimer.Start();
        }

        private void BudgetPage_Unloaded(object sender, RoutedEventArgs e)
        {
            _monthTimer.Stop();

            _viewModel.PropertyChanged -= ViewModel_PropertyChanged;
        }

        private void MonthTimer_Tick(object? sender, EventArgs e)
        {
            DateTime today = DateTime.Today;

            if (today == _lastCheckedDate)
                return;

            bool monthChanged =
                today.Month != _lastCheckedDate.Month ||
                today.Year != _lastCheckedDate.Year;

            _lastCheckedDate = today;

            if (monthChanged)
            {
                SelectCurrentMonth();
            }
            else
            {
                _viewModel.RefreshMonth();

                HighlightCurrentMonth();
            }
        }
    }
}
