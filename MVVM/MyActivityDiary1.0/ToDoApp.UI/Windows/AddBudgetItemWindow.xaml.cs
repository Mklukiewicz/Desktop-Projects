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
using System.Windows.Shapes;
using ToDoApp.Core.Models;

namespace ToDoApp.UI.Windows
{
    /// <summary>
    /// Interaction logic for AddBudgetItemWindow.xaml
    /// </summary>
    public partial class AddBudgetItemWindow : Window
    {
        public BudgetItem? NewBudgetItem { get; private set; }

        public AddBudgetItemWindow(int year, int month)
        {
            InitializeComponent();

            DateTime firstDay = new DateTime(year, month, 1);
            DateTime lastDay = firstDay.AddMonths(1).AddDays(-1);

            BudgetDatePicker.DisplayDateStart = firstDay;
            BudgetDatePicker.DisplayDateEnd = lastDay;

            if (year == DateTime.Today.Year &&
                month == DateTime.Today.Month)
            {
                BudgetDatePicker.SelectedDate = DateTime.Today;
            }
            else
            {
                BudgetDatePicker.SelectedDate = firstDay;
            }
        }

        private void IncomeCheckBox_Checked(
            object sender, RoutedEventArgs e)
        {
            ExpenseCheckBox.IsChecked = false;
        }

        private void ExpenseCheckBox_Checked(
            object sender, RoutedEventArgs e)
        {
            IncomeCheckBox.IsChecked = false;
        }

        private void AddButton_Click(
            object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string description = DescriptionTextBox.Text.Trim();

            // Sprawdzenie nazwy
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Wprowadź nazwę pozycji.");
                return;
            }
            // Sprawdzenie długości nazwy
            if (name.Length > 200)
            {
                MessageBox.Show(
                    "Nazwa nie może przekraczać 200 znaków.");
                return;
            }

            // Sprawdzenie długości opisu
            if (description.Length > 2000)
            {
                MessageBox.Show(
                    "Opis nie może przekraczać 2000 znaków.");
                return;
            }

            // Sprawdzenie kwoty
            if (!float.TryParse(AmountTextBox.Text, out float amount)
                || float.IsNaN(amount)
                || float.IsInfinity(amount)
                || amount <= 0)
            {
                MessageBox.Show("Wprowadź poprawną kwotę.");
                return;
            }

            // Sprawdzenie rodzaju pozycji
            if (IncomeCheckBox.IsChecked != true &&
                ExpenseCheckBox.IsChecked != true)
            {
                MessageBox.Show("Wybierz dochód lub wydatek.");
                return;
            }

            // Sprawdzenie daty
            if (!BudgetDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Wybierz datę.");
                return;
            }

            BudgetItemType type =
                IncomeCheckBox.IsChecked == true
                    ? BudgetItemType.Income
                    : BudgetItemType.Expense;

            DateTime date = BudgetDatePicker.SelectedDate.Value;

            // Tworzenie nowego obiektu
            NewBudgetItem = new BudgetItem(
                description,
                amount,
                type,
                date,
                name
            );

            DialogResult = true;
        }
    }
}
