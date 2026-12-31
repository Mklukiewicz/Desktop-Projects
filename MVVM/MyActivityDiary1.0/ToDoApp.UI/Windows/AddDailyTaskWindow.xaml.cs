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
    /// Interaction logic for AddDailyTaskWindow.xaml
    /// </summary>
    public partial class AddDailyTaskWindow : Window
    {
        public DailyTaskItem? NewDailyTaskItem
        {
            get;
            private set;
        }

        public AddDailyTaskWindow()
        {
            InitializeComponent();

            Loaded += (_, _) => NameTextBox.Focus();
        }

        private void AddButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();

            string description =
                DescriptionTextBox.Text.Trim();

            // Walidacja nazwy

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "Wprowadź nazwę zadania.");

                NameTextBox.Focus();

                return;
            }

            if (name.Length > 200)
            {
                MessageBox.Show(
                    "Nazwa nie może przekraczać 200 znaków.");

                return;
            }

            // Walidacja opisu

            if (description.Length > 2000)
            {
                MessageBox.Show(
                    "Opis nie może przekraczać 2000 znaków.");

                return;
            }

            // Utworzenie nowego zadania

            NewDailyTaskItem = new DailyTaskItem(
                name,
                description,
                0);

            DialogResult = true;
        }
    }
}
