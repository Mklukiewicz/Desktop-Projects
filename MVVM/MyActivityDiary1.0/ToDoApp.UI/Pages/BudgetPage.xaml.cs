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
        public BudgetPage()
        {
            InitializeComponent();

            IncomeListBox.ItemsSource = Incomes;
            ExpenseListBox.ItemsSource = Expenses;

            Incomes.CollectionChanged += (s, e) => UpdateBudget();
            Expenses.CollectionChanged += (s, e) => UpdateBudget();

            UpdateBudget();
        }

        private void AddBudgetItemButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddBudgetItemWindow();

            window.Owner = Window.GetWindow(this);

            if (window.ShowDialog() == true &&
                window.NewBudgetItem != null)
            {
                BudgetItem item = window.NewBudgetItem;

                if (item.Type == BudgetItemType.Income)
                {
                    Incomes.Add(item);
                }
                else
                {
                    Expenses.Add(item);
                }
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
            if (sender is Button button &&
                button.Tag is BudgetItem item)
            {
                var result = MessageBox.Show(
                    $"Czy na pewno chcesz usunąć: {item.Name}?",
                    "Usuwanie pozycji",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                {
                    return;
                }

                if (item.Type == BudgetItemType.Income)
                {
                    Incomes.Remove(item);
                }
                else
                {
                    Expenses.Remove(item);
                }
            }
        }
    }
}
