using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    public class DailyNormsViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _apiService;
        private ObservableCollection<DailyNorm> _norms;
        private DateTime _selectedDate;
        private bool _isLoading;

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<DailyNorm> Norms
        {
            get => _norms;
            set
            {
                _norms = value;
                OnPropertyChanged();
            }
        }

        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                _selectedDate = value;
                OnPropertyChanged();
                LoadNorms();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public ICommand RefreshCommand { get; }

        public DailyNormsViewModel()
        {
            _apiService = new ApiService();
            _norms = new ObservableCollection<DailyNorm>();
            _selectedDate = DateTime.Today;
            RefreshCommand = new RelayCommand(LoadNorms);
            LoadNorms();
        }

        private async void LoadNorms()
        {
            IsLoading = true;
            var norms = await _apiService.GetDailyNorms(SelectedDate);
            Application.Current.Dispatcher.Invoke(() =>
            {
                Norms.Clear();
                foreach (var norm in norms.OrderBy(n => n.WorkerName))
                {
                    Norms.Add(norm);
                }
                IsLoading = false;
            });
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter) => _canExecute?.Invoke() ?? true;

        public void Execute(object parameter) => _execute();
    }
}