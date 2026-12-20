using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;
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
using ToDoApp.Core.Models;
using ToDoApp.UI.Windows;
using System.Windows.Threading;
using System.Globalization;

namespace ToDoApp.UI.Pages
{
    /// <summary>
    /// Interaction logic for BudgetPage.xaml
    /// </summary>
    public partial class BudgetPage : UserControl
    {
        public ObservableCollection<BudgetItem> Incomes { get; }
                 = new ObservableCollection<BudgetItem>();

        public ObservableCollection<BudgetItem> Expenses { get; }
                 = new ObservableCollection<BudgetItem>();

        private int _selectedYear = DateTime.Today.Year;
        private int _selectedMonth = DateTime.Today.Month;

        private bool _isInitialized = false;
        private bool _isMonthClosed = false;

        private DateTime _lastCheckedDate = DateTime.Today;

        private readonly DispatcherTimer _monthTimer = new DispatcherTimer();

        private readonly ObservableCollection<BudgetItem> _allBudgetItems
            = new ObservableCollection<BudgetItem>();
        public BudgetPage()
        {
            InitializeComponent();

            IncomeListBox.ItemsSource = Incomes;
            ExpenseListBox.ItemsSource = Expenses;

            Incomes.CollectionChanged += (s, e) => UpdateBudget();
            Expenses.CollectionChanged += (s, e) => UpdateBudget();

            _isInitialized = true;

            SelectCurrentMonth();

            // Sprawdzanie zmiany daty co 30 sekund
            _monthTimer.Interval = TimeSpan.FromSeconds(30);
            _monthTimer.Tick += MonthTimer_Tick;

            Loaded += BudgetPage_Loaded;
            Unloaded += BudgetPage_Unloaded;
        }

        private void AddBudgetItemButton_Click(
    object sender, RoutedEventArgs e)
        {
            if (_isMonthClosed)
                return;

            var window = new AddBudgetItemWindow(
                _selectedYear,
                _selectedMonth
            );

            window.Owner = Window.GetWindow(this);

            if (window.ShowDialog() == true &&
                window.NewBudgetItem != null)
            {
                BudgetItem item = window.NewBudgetItem;

                // Ponowne sprawdzenie daty po zamknięciu okna
                DateTime currentMonth = new DateTime(
                    DateTime.Today.Year,
                    DateTime.Today.Month,
                    1
                );

                if (item.Date < currentMonth)
                {
                    MessageBox.Show("Ten miesiąc został zakończony.");
                    RefreshMonth();
                    return;
                }

                _allBudgetItems.Add(item);

                RefreshMonth();
            }
        }

        private void UpdateBudget()
        {
            float totalIncome = Incomes.Sum(x => x.Amount);
            float totalExpenses = Expenses.Sum(x => x.Amount);

            float balance = totalIncome - totalExpenses;

            TotalIncomeText.Text = $"{totalIncome:N2} zł";
            TotalExpensesText.Text = $"{totalExpenses:N2} zł";
            BalanceText.Text = $"{balance:N2} zł";

            if (balance > 0)
            {
                BalanceText.Foreground = Brushes.ForestGreen;
            }
            else if (balance < 0)
            {
                BalanceText.Foreground = Brushes.Red;
            }
            else
            {
                BalanceText.Foreground = Brushes.Gray;
            }
        }

        private void RemoveBudgetItemButton_Click(
    object sender, RoutedEventArgs e)
        {
            if (_isMonthClosed)
            {
                MessageBox.Show(
                    "Nie można usuwać pozycji z zakończonego miesiąca."
                );

                return;
            }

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

                _allBudgetItems.Remove(item);

                RefreshMonth();
            }
        }

        private void SelectCurrentMonth()
        {
            _selectedYear = DateTime.Today.Year;
            _selectedMonth = DateTime.Today.Month;

            SelectedYearText.Text = _selectedYear.ToString();

            MonthTabControl.SelectedIndex = _selectedMonth - 1;

            RefreshMonth();
        }

        private void MonthTabControl_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
        {
            if (!_isInitialized)
                return;

            if (e.Source != MonthTabControl)
                return;

            if (MonthTabControl.SelectedIndex < 0)
                return;

            _selectedMonth = MonthTabControl.SelectedIndex + 1;

            RefreshMonth();
        }

        private void PreviousYearButton_Click(
    object sender, RoutedEventArgs e)
        {
            if (_selectedYear <= 1)
                return;

            _selectedYear--;

            RefreshMonth();
        }

        private void NextYearButton_Click(
    object sender, RoutedEventArgs e)
        {
            if (_selectedYear >= 9998)
                return;

            _selectedYear++;

            RefreshMonth();
        }


        private void RefreshMonth()
        {
            DateTime selectedDate = new DateTime(
                _selectedYear,
                _selectedMonth,
                1
            );

            DateTime currentMonth = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1
            );

            SelectedYearText.Text = _selectedYear.ToString();

            SelectedMonthText.Text = selectedDate.ToString(
                "MMMM yyyy",
                new CultureInfo("pl-PL")
            );

            _isMonthClosed = selectedDate < currentMonth;

            // Status miesiąca
            if (_isMonthClosed)
            {
                MonthStatusText.Text = "Miesiąc zakończony";
                MonthStatusText.Foreground = Brushes.Gray;
            }
            else if (selectedDate == currentMonth)
            {
                MonthStatusText.Text = "Bieżący miesiąc";
                MonthStatusText.Foreground = Brushes.ForestGreen;
            }
            else
            {
                MonthStatusText.Text = "Przyszły miesiąc";
                MonthStatusText.Foreground = Brushes.SteelBlue;
            }

            // Blokowanie dodawania do zakończonego miesiąca
            AddBudgetItemButton.IsEnabled = !_isMonthClosed;

            // Wyróżnienie aktualnego miesiąca
            for (int i = 0; i < MonthTabControl.Items.Count; i++)
            {
                if (MonthTabControl.Items[i] is TabItem tab)
                {
                    bool isCurrent =
                        _selectedYear == DateTime.Today.Year &&
                        i + 1 == DateTime.Today.Month;

                    tab.Foreground = isCurrent
                        ? Brushes.ForestGreen
                        : Brushes.Black;

                    tab.FontWeight = isCurrent
                        ? FontWeights.Bold
                        : FontWeights.Normal;
                }
            }

            // Filtrowanie pozycji
            Incomes.Clear();
            Expenses.Clear();

            var monthlyItems = _allBudgetItems
                .Where(x => x.Date.Year == _selectedYear &&
                            x.Date.Month == _selectedMonth)
                .ToList();

            foreach (var item in monthlyItems)
            {
                if (item.Type == BudgetItemType.Income)
                {
                    Incomes.Add(item);
                }
                else if (item.Type == BudgetItemType.Expense)
                {
                    Expenses.Add(item);
                }
            }

            UpdateBudget();
        }
        private void BudgetPage_Loaded(
    object sender, RoutedEventArgs e)
        {
            _lastCheckedDate = DateTime.Today;

            SelectCurrentMonth();

            _monthTimer.Start();
        }

        private void BudgetPage_Unloaded(
            object sender, RoutedEventArgs e)
        {
            _monthTimer.Stop();
        }

        private void MonthTimer_Tick(
            object? sender, EventArgs e)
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
                RefreshMonth();
            }
        }
    }
}
