using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoApp.Core.Models
{
    public class DailyTaskItem : INotifyPropertyChanged
    {
        private string _name = string.Empty;
        private string _description = string.Empty;
        private bool _isCompleted;
        private int _sortOrder;
        private DateTime? _lastCompletedDate;

        public int Id { get; set; }

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged(nameof(Description));
                }
            }
        }

        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                if (_isCompleted != value)
                {
                    _isCompleted = value;
                    OnPropertyChanged(nameof(IsCompleted));
                }
            }
        }

        public int SortOrder
        {
            get => _sortOrder;
            set
            {
                if (_sortOrder != value)
                {
                    _sortOrder = value;
                    OnPropertyChanged(nameof(SortOrder));
                }
            }
        }

        public DateTime? LastCompletedDate
        {
            get => _lastCompletedDate;
            set
            {
                if (_lastCompletedDate != value)
                {
                    _lastCompletedDate = value;

                    OnPropertyChanged(
                        nameof(LastCompletedDate));
                }
            }
        }

        public DailyTaskItem()
        {
        }

        public DailyTaskItem(
            string name,
            string description,
            int sortOrder)
        {
            Name = name;
            Description = description;
            SortOrder = sortOrder;
            IsCompleted = false;
            LastCompletedDate = null;
        }

        public event PropertyChangedEventHandler?
            PropertyChanged;

        protected void OnPropertyChanged(
            string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
