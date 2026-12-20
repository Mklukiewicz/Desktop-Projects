using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoApp.Core.Models
{
    public class BudgetItem : INotifyPropertyChanged
    {
        private string _description;
        private float _amount;

        public int Id { get; set; }
        public string Descitpion
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged(nameof(Descitpion));
                }
            }
        }       
        public float Amount
        {
            get => _amount;
            set
            {
                if (value != _amount)
                {
                    _amount = value;
                    OnPropertyChanged(nameof(Amount));
                }
            }
        }

        public BudgetItem(string description, float amount)
        {
            Descitpion = description;
            Amount = amount;
        }

        public BudgetItem()
        {
            //Wymagany przez EF
        }


        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
