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
using ToDoApp.DB.Repositories.Interfaces;
using ToDoApp.UI.ViewModels;

namespace ToDoApp.UI.Pages
{
    /// <summary>
    /// Interaction logic for MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        private readonly ITaskItemRepository _repository;
        private readonly IPointsHistoryRepository _pointsHistoryRepository;
        private readonly IBudgetItemRepository _budgetItemRepository;
        private readonly IDailyTaskItemRepository _dailyTaskItemRepository;

        public TaskItemViewModel SharedViewModel { get; private set; }
        public PointsViewModel PointsViewModel { get; private set; }
        public BudgetItemViewModel BudgetItemViewModel { get; private set; }
        public DailyTaskItemViewModel DailyTaskItemViewModel { get; private set; }

        public MainPage(ITaskItemRepository repository, IPointsHistoryRepository pointsHistoryRepository, IBudgetItemRepository budgetItemRepository,
            IDailyTaskItemRepository dailyTaskItemRepository)
        {
            InitializeComponent();

            _repository = repository;
            _pointsHistoryRepository = pointsHistoryRepository;
            _budgetItemRepository = budgetItemRepository;
            _dailyTaskItemRepository = dailyTaskItemRepository;
            SharedViewModel = new TaskItemViewModel(_repository, _pointsHistoryRepository);
            PointsViewModel =  new PointsViewModel(SharedViewModel.FinishedTaskItems, pointsHistoryRepository);
            BudgetItemViewModel = new BudgetItemViewModel(_budgetItemRepository);
            DailyTaskItemViewModel = new DailyTaskItemViewModel(_dailyTaskItemRepository);
            DataContext = SharedViewModel;

            var homePage = new HomePage(SharedViewModel);
            var listPage = new ListOfTasksPage(SharedViewModel);
            var finishedTasksListPage = new FinishedTasksPage(SharedViewModel);
            var calendarPage = new CalendarPage { DataContext = new CalendarViewModel(SharedViewModel.TaskItems) };
            var budgetPage = new BudgetPage(BudgetItemViewModel);
            var dailyTaskPage = new DailyTasksPage(DailyTaskItemViewModel);
            var pointsPage = new PointsPage(PointsViewModel)
            {
                DataContext = PointsViewModel
            };
           
            HomeTab.Content = homePage;
            ListTab.Content = listPage;
            FinishedTasksTab.Content = finishedTasksListPage;
            CalendarTab.Content = calendarPage;
            PointsTab.Content = pointsPage;
            BudgetTab.Content = budgetPage;
            DailyTaskTab.Content = dailyTaskPage;

            Loaded += async (_, _) =>
            {
                await PointsViewModel.InitialiseAsync();
            };
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (HomeTab.IsSelected)
            {
                if (DataContext is TaskItemViewModel vm)
                {
                    vm.UpdateMotivationalQuote();
                }
            }
        }
    }
}
