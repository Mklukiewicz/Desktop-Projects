using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows.Input;
using ToDoApp.Core.Helpers;
using System.Threading.Tasks;
using System.Globalization;
using ToDoApp.DB.Mappers;
using ToDoApp.Core.Models;
using ToDoApp.DB.Repositories.Interfaces;

namespace ToDoApp.UI.ViewModels
{
    public class BudgetItemViewModel : INotifyPropertyChanged
    {
        // Repository
        private readonly IBudgetItemRepository _repository;

        // Pola prywatne
        private int _selectedYear = DateTime.Today.Year;
        private int _selectedMonth = DateTime.Today.Month;

        private bool _isBusy;
        private bool _dataLoaded;
        private string? _errorMessage;

        // Wszystkie pozycje budżetowe
        private readonly ObservableCollection<BudgetItem>
            _allBudgetItems = new();

        // Kolekcje publiczne
        public ObservableCollection<BudgetItem> Incomes { get; }
            = new();

        public ObservableCollection<BudgetItem> Expenses { get; }
            = new();

        public DateTime SelectedDate =>
                new DateTime(SelectedYear, SelectedMonth, 1);

        public DateTime CurrentMonth =>
    new DateTime(
        DateTime.Today.Year,
        DateTime.Today.Month,
        1);

        public string SelectedMonthText =>
    SelectedDate.ToString(
        "MMMM yyyy",
        new CultureInfo("pl-PL"));

        public bool IsMonthClosed =>
    SelectedDate < CurrentMonth;

        public bool IsBusy
        {
            get => _isBusy;
            private set
            {
                if (_isBusy != value)
                {
                    _isBusy = value;

                    OnPropertyChanged(nameof(IsBusy));
                    OnPropertyChanged(nameof(CanModifyBudget));
                }
            }
        }

        public bool DataLoaded
        {
            get => _dataLoaded;
            private set
            {
                if (_dataLoaded != value)
                {
                    _dataLoaded = value;

                    OnPropertyChanged(nameof(DataLoaded));
                    OnPropertyChanged(nameof(CanModifyBudget));
                }
            }
        }

        public int SelectedYear
        {
            get => _selectedYear;
            set
            {
                if (value < 1 || value > 9998)
                    return;

                if (_selectedYear != value)
                {
                    _selectedYear = value;

                    OnPropertyChanged(nameof(SelectedYear));

                    RefreshMonth();
                }
            }
        }

        public int SelectedMonth
        {
            get => _selectedMonth;
            set
            {
                if (value < 1 || value > 12)
                    return;

                if (_selectedMonth != value)
                {
                    _selectedMonth = value;

                    OnPropertyChanged(nameof(SelectedMonth));

                    RefreshMonth();
                }
            }
        }

        public string MonthStatus
        {
            get
            {
                if (IsMonthClosed)
                    return "Miesiąc zakończony";

                if (SelectedDate == CurrentMonth)
                    return "Bieżący miesiąc";

                return "Przyszły miesiąc";
            }
        }

        public string? ErrorMessage
        {
            get => _errorMessage;
            private set
            {
                if (_errorMessage != value)
                {
                    _errorMessage = value;

                    OnPropertyChanged(nameof(ErrorMessage));
                    OnPropertyChanged(nameof(HasError));
                }
            }
        }

        public bool HasError =>
            !string.IsNullOrWhiteSpace(ErrorMessage);

        public bool CanModifyBudget =>
    !IsMonthClosed && !IsBusy && DataLoaded;

        // Podsumowanie budżetu
        public float TotalIncome => Incomes.Sum(x => x.Amount);

        public float TotalExpenses => Expenses.Sum(x => x.Amount);

        public float Balance => TotalIncome - TotalExpenses;

        // Commands
        public ICommand LoadBudgetItemsCommand { get; }

        public ICommand AddBudgetItemCommand { get; }

        public ICommand DeleteBudgetItemCommand { get; }

        public ICommand PreviousYearCommand { get; }

        public ICommand NextYearCommand { get; }

        public ICommand SelectCurrentMonthCommand { get; }

        // Konstruktor

        public BudgetItemViewModel(
            IBudgetItemRepository repository)
        {
            _repository = repository;

            // Collection events
            Incomes.CollectionChanged +=
                (s, e) => UpdateBudget();

            Expenses.CollectionChanged +=
                (s, e) => UpdateBudget();

            // Database commands
            LoadBudgetItemsCommand = new RelayCommand(
                async () => await ExecuteSafelyAsync(
                    LoadBudgetItemsAsync));

            AddBudgetItemCommand = new RelayCommandParam(
                async parameter =>
                {
                    if (parameter is BudgetItem item)
                    {
                        await ExecuteSafelyAsync(
                            () => AddBudgetItemAsync(item));
                    }
                });

            DeleteBudgetItemCommand = new RelayCommandParam(
                async parameter =>
                {
                    if (parameter is BudgetItem item)
                    {
                        await ExecuteSafelyAsync(
                            () => DeleteBudgetItemAsync(item));
                    }
                });

            // Navigation commands
            PreviousYearCommand = new RelayCommand(
                PreviousYear);

            NextYearCommand = new RelayCommand(
                NextYear);

            SelectCurrentMonthCommand = new RelayCommand(
                SelectCurrentMonth);
        }


        // Aktualizacja podsumowania
        private void UpdateBudget()
        {
            OnPropertyChanged(nameof(TotalIncome));
            OnPropertyChanged(nameof(TotalExpenses));
            OnPropertyChanged(nameof(Balance));
        }


        public async Task LoadBudgetItemsAsync()
        {
            if (IsBusy)
                return;

            IsBusy = true;
            DataLoaded = false;

            try
            {
                var dbItems = await _repository.GetAllAsync();

                var domainItems = dbItems
                    .Select(item => item.ToDomain())
                    .ToList();

                _allBudgetItems.Clear();

                foreach (var item in domainItems)
                {
                    _allBudgetItems.Add(item);
                }

                // Wyświetlenie danych wybranego miesiąca
                RefreshMonth();

                DataLoaded = true;
            }
            finally
            {
                IsBusy = false;
            }
        }


        public void RefreshMonth()
        {
            Incomes.Clear();
            Expenses.Clear();

            var monthlyItems = _allBudgetItems
                .Where(x => x.Date.Year == SelectedYear &&
                            x.Date.Month == SelectedMonth)
                .OrderBy(x => x.Date)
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

            OnPropertyChanged(nameof(SelectedDate));
            OnPropertyChanged(nameof(CurrentMonth));
            OnPropertyChanged(nameof(SelectedMonthText));
            OnPropertyChanged(nameof(IsMonthClosed));
            OnPropertyChanged(nameof(MonthStatus));
            OnPropertyChanged(nameof(CanModifyBudget));

            UpdateBudget();
        }

        private void PreviousYear()
        {
            if (SelectedYear > 1)
            {
                SelectedYear--;
            }
        }

        private void NextYear()
        {
            if (SelectedYear < 9998)
            {
                SelectedYear++;
            }
        }

        public void SelectCurrentMonth()
        {
            DateTime today = DateTime.Today;

            _selectedYear = today.Year;
            _selectedMonth = today.Month;

            OnPropertyChanged(nameof(SelectedYear));
            OnPropertyChanged(nameof(SelectedMonth));

            RefreshMonth();
        }

        public async Task AddBudgetItemAsync(BudgetItem item)
        {
            if (!CanModifyBudget)
                throw new InvalidOperationException(
                    "Nie można teraz modyfikować budżetu.");

            if (item.Id != 0)
                throw new InvalidOperationException(
                    "Pozycja posiada już ID.");

            if (item.Date.Date < CurrentMonth)
                throw new InvalidOperationException(
                    "Nie można dodawać pozycji do zakończonego miesiąca.");

            if (item.Date.Year != SelectedYear ||
                item.Date.Month != SelectedMonth)
            {
                throw new InvalidOperationException(
                    "Data pozycji nie należy do wybranego miesiąca.");
            }

            IsBusy = true;

            try
            {
                var dbModel = item.ToDb();

                var savedItem = await _repository.AddAsync(dbModel);

                item.Id = savedItem.Id;

                _allBudgetItems.Add(item);

                RefreshMonth();
            }
            finally
            {
                IsBusy = false;
            }
        }


        public async Task DeleteBudgetItemAsync(BudgetItem item)
        {
            if (!CanModifyBudget)
                throw new InvalidOperationException(
                    "Nie można teraz modyfikować budżetu.");

            if (item.Id <= 0)
                throw new InvalidOperationException(
                    "Pozycja nie posiada poprawnego ID.");

            if (item.Date.Date < CurrentMonth)
                throw new InvalidOperationException(
                    "Nie można usuwać pozycji z zakończonego miesiąca.");

            if (item.Date.Year != SelectedYear ||
                item.Date.Month != SelectedMonth)
            {
                throw new InvalidOperationException(
                    "Pozycja nie należy do wybranego miesiąca.");
            }

            var existingItem = _allBudgetItems
                .FirstOrDefault(x => x.Id == item.Id);

            if (existingItem == null)
                throw new InvalidOperationException(
                    "Nie znaleziono pozycji w kolekcji.");

            IsBusy = true;

            try
            {
                bool deleted = await _repository.DeleteAsync(item.Id);

                if (!deleted)
                    throw new InvalidOperationException(
                        "Nie znaleziono pozycji w bazie danych.");

                _allBudgetItems.Remove(existingItem);

                RefreshMonth();
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ExecuteSafelyAsync(
    Func<Task> operation)
        {
            if (IsBusy)
                return;

            ErrorMessage = null;

            try
            {
                await operation();
            }
            catch (InvalidOperationException ex)
            {
                ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                ErrorMessage =
                    "Wystąpił błąd podczas wykonywania operacji.";

                System.Diagnostics.Debug.WriteLine(ex);
            }
        }

        public float GetMonthlyBalance(int year, int month)
        {
            var monthlyItems = _allBudgetItems
                .Where(x => x.Date.Year == year &&
                            x.Date.Month == month);

            float income = monthlyItems
                .Where(x => x.Type == BudgetItemType.Income)
                .Sum(x => x.Amount);

            float expenses = monthlyItems
                .Where(x => x.Type == BudgetItemType.Expense)
                .Sum(x => x.Amount);

            return income - expenses;
        }

        public bool IsCompletedMonth(int year, int month)
        {
            DateTime monthDate = new DateTime(year, month, 1);

            return monthDate < CurrentMonth;
        }

        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
