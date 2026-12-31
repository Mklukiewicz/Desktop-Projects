using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using ToDoApp.Core.Helpers;
using ToDoApp.Core.Models;
using ToDoApp.DB.Mappers;
using ToDoApp.DB.Repositories.Interfaces;

namespace ToDoApp.UI.ViewModels
{
    public class DailyTaskItemViewModel : INotifyPropertyChanged
    {
        private readonly IDailyTaskItemRepository _repository;

        private bool _isBusy;
        private bool _dataLoaded;
        private string? _errorMessage;

        private DateTime _currentDate = DateTime.Today;

        private readonly List<DailyTaskItem> _allDailyTasks = new();

        public ObservableCollection<DailyTaskItem> DailyTasks { get; }
            = new();

        // Data

        public DateTime CurrentDate
        {
            get => _currentDate;
            private set
            {
                if (_currentDate != value)
                {
                    _currentDate = value;

                    OnPropertyChanged(nameof(CurrentDate));
                    OnPropertyChanged(nameof(CurrentDateText));
                }
            }
        }

        public string CurrentDateText =>
            CurrentDate.ToString(
                "dd MMMM yyyy",
                new System.Globalization.CultureInfo("pl-PL"));

        // Status aplikacji

        public bool IsBusy
        {
            get => _isBusy;
            private set
            {
                if (_isBusy != value)
                {
                    _isBusy = value;

                    OnPropertyChanged(nameof(IsBusy));
                    OnPropertyChanged(nameof(CanModifyTasks));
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
                    OnPropertyChanged(nameof(CanModifyTasks));
                }
            }
        }

        public bool CanModifyTasks =>
            !IsBusy && DataLoaded;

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

        // Dzienny postęp

        public int TotalTasks =>
            _allDailyTasks.Count;

        public int CompletedTasks =>
            _allDailyTasks.Count(x => x.IsCompleted);

        public int RemainingTasks =>
            TotalTasks - CompletedTasks;

        public bool HasCompletedTasks =>
            CompletedTasks > 0;

        public double ProgressPercentage =>
            TotalTasks == 0
                ? 0
                : (double)CompletedTasks / TotalTasks * 100;

        public string ProgressText =>
            $"{CompletedTasks} / {TotalTasks}";

        public string ProgressDescription =>
            $"Wykonano {ProgressPercentage:F0}% dzisiejszych zadań";

        // Commands

        public ICommand LoadDailyTasksCommand { get; }

        public ICommand AddDailyTaskCommand { get; }

        public ICommand DeleteDailyTaskCommand { get; }

        public ICommand ToggleDailyTaskCommand { get; }

        public ICommand CheckDateCommand { get; }

        // Konstruktor

        public DailyTaskItemViewModel(
            IDailyTaskItemRepository repository)
        {
            _repository = repository;

            LoadDailyTasksCommand = new RelayCommand(
                async () => await ExecuteSafelyAsync(
                    LoadDailyTasksAsync));

            AddDailyTaskCommand = new RelayCommandParam(
                async parameter =>
                {
                    if (parameter is DailyTaskItem item)
                    {
                        await ExecuteSafelyAsync(
                            () => AddDailyTaskAsync(item));
                    }
                });

            DeleteDailyTaskCommand = new RelayCommandParam(
                async parameter =>
                {
                    if (parameter is DailyTaskItem item)
                    {
                        await ExecuteSafelyAsync(
                            () => DeleteDailyTaskAsync(item));
                    }
                });

            ToggleDailyTaskCommand = new RelayCommandParam(
                async parameter =>
                {
                    if (parameter is DailyTaskItem item)
                    {
                        await ExecuteSafelyAsync(
                            () => ToggleDailyTaskAsync(item));
                    }
                });

            CheckDateCommand = new RelayCommand(
                async () => await ExecuteSafelyAsync(
                    CheckDateAsync));
        }

        // Pobieranie zadań

        public async Task LoadDailyTasksAsync()
        {
            if (IsBusy)
                return;

            IsBusy = true;
            DataLoaded = false;

            try
            {
                await ReloadTasksCoreAsync();
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ReloadTasksCoreAsync()
        {
            DateTime today = DateTime.Today;

            await _repository.ResetCompletedTasksAsync(today);

            var dbItems = await _repository.GetAllAsync();

            var domainItems = dbItems
                .Select(x => x.ToDomain())
                .ToList();

            _allDailyTasks.Clear();
            _allDailyTasks.AddRange(domainItems);

            CurrentDate = today;

            RefreshDailyTasks();

            DataLoaded = true;
        }

        // Sortowanie i odświeżanie listy

        private void RefreshDailyTasks()
        {
            var sortedTasks = _allDailyTasks
                .OrderBy(x => x.IsCompleted)
                .ThenBy(x => x.SortOrder)
                .ThenBy(x => x.Id)
                .ToList();

            DailyTasks.Clear();

            foreach (var task in sortedTasks)
            {
                DailyTasks.Add(task);
            }

            UpdateProgress();
        }

        // Aktualizacja postępu

        private void UpdateProgress()
        {
            OnPropertyChanged(nameof(TotalTasks));
            OnPropertyChanged(nameof(CompletedTasks));
            OnPropertyChanged(nameof(RemainingTasks));
            OnPropertyChanged(nameof(HasCompletedTasks));
            OnPropertyChanged(nameof(ProgressPercentage));
            OnPropertyChanged(nameof(ProgressText));
            OnPropertyChanged(nameof(ProgressDescription));
        }

        // Dodawanie zadania

        public async Task AddDailyTaskAsync(DailyTaskItem item)
        {
            EnsureCanModifyTasks();

            if (item.Id != 0)
            {
                throw new InvalidOperationException(
                    "Zadanie posiada już ID.");
            }

            if (string.IsNullOrWhiteSpace(item.Name))
            {
                throw new InvalidOperationException(
                    "Wprowadź nazwę zadania.");
            }

            if (item.Name.Length > 200)
            {
                throw new InvalidOperationException(
                    "Nazwa nie może przekraczać 200 znaków.");
            }

            if (item.Description.Length > 2000)
            {
                throw new InvalidOperationException(
                    "Opis nie może przekraczać 2000 znaków.");
            }

            IsBusy = true;

            try
            {
                item.SortOrder = _allDailyTasks.Count == 0
                    ? 0
                    : _allDailyTasks.Max(x => x.SortOrder) + 1;

                item.IsCompleted = false;
                item.LastCompletedDate = null;

                var savedItem = await _repository.AddAsync(
                    item.ToDb());

                item.Id = savedItem.Id;

                _allDailyTasks.Add(item);

                RefreshDailyTasks();
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Usuwanie zadania

        public async Task DeleteDailyTaskAsync(
            DailyTaskItem item)
        {
            EnsureCanModifyTasks();

            var existingItem = FindTask(item.Id);

            IsBusy = true;

            try
            {
                bool deleted = await _repository.DeleteAsync(
                    existingItem.Id);

                if (!deleted)
                {
                    throw new InvalidOperationException(
                        "Nie znaleziono zadania w bazie danych.");
                }

                _allDailyTasks.Remove(existingItem);

                RefreshDailyTasks();
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Oznaczanie zadania jako wykonane

        public async Task ToggleDailyTaskAsync(
            DailyTaskItem item)
        {
            EnsureCanModifyTasks();

            IsBusy = true;

            try
            {
                if (CurrentDate != DateTime.Today)
                {
                    await ReloadTasksCoreAsync();
                }

                var existingItem = FindTask(item.Id);

                bool newStatus = !existingItem.IsCompleted;

                var dbItem = existingItem.ToDb();

                dbItem.IsCompleted = newStatus;

                dbItem.LastCompletedDate = newStatus
                    ? DateTime.Today
                    : null;

                await _repository.UpdateAsync(dbItem);

                existingItem.IsCompleted = newStatus;

                existingItem.LastCompletedDate =
                    dbItem.LastCompletedDate;

                RefreshDailyTasks();
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Zmiana kolejności – Drag & Drop

        public async Task MoveDailyTaskAsync(
            DailyTaskItem sourceItem,
            DailyTaskItem targetItem)
        {
            await ExecuteSafelyAsync(async () =>
            {
                EnsureCanModifyTasks();

                var source = FindTask(sourceItem.Id);
                var target = FindTask(targetItem.Id);

                if (source.Id == target.Id)
                    return;

                if (source.IsCompleted != target.IsCompleted)
                    return;

                var orderedTasks = _allDailyTasks
                    .OrderBy(x => x.SortOrder)
                    .ThenBy(x => x.Id)
                    .ToList();

                var group = orderedTasks
                    .Where(x => x.IsCompleted == source.IsCompleted)
                    .ToList();

                int oldIndex = group.IndexOf(source);
                int newIndex = group.IndexOf(target);

                group.RemoveAt(oldIndex);
                group.Insert(newIndex, source);

                int groupIndex = 0;

                for (int i = 0; i < orderedTasks.Count; i++)
                {
                    if (orderedTasks[i].IsCompleted ==
                        source.IsCompleted)
                    {
                        orderedTasks[i] = group[groupIndex++];
                    }
                }

                var updatedItems = orderedTasks
                    .Select((task, index) =>
                    {
                        var dbItem = task.ToDb();

                        dbItem.SortOrder = index;

                        return dbItem;
                    })
                    .ToList();

                IsBusy = true;

                try
                {
                    await _repository.UpdateSortOrderAsync(
                        updatedItems);

                    for (int i = 0; i < orderedTasks.Count; i++)
                    {
                        orderedTasks[i].SortOrder = i;
                    }

                    RefreshDailyTasks();
                }
                finally
                {
                    IsBusy = false;
                }
            });
        }

        // Sprawdzanie zmiany dnia

        public async Task CheckDateAsync()
        {
            if (IsBusy)
                return;

            if (!DataLoaded || CurrentDate != DateTime.Today)
            {
                await LoadDailyTasksAsync();
            }
        }

        // Metody pomocnicze

        private DailyTaskItem FindTask(int id)
        {
            return _allDailyTasks.FirstOrDefault(x => x.Id == id)
                ?? throw new InvalidOperationException(
                    $"Nie znaleziono zadania o ID {id}.");
        }

        private void EnsureCanModifyTasks()
        {
            if (!CanModifyTasks)
            {
                throw new InvalidOperationException(
                    "Nie można teraz modyfikować zadań.");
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

        // INotifyPropertyChanged

        public event PropertyChangedEventHandler?
            PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
