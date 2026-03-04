using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    public class IssuesViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _apiService;
        private readonly DispatcherTimer _timer;
        private DateTime _lastCheck;
        private ObservableCollection<Issue> _issues;
        private bool _hasNewIssues;
        private bool _isOnIssuesTab;
        private bool _isLoading;

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<Issue> Issues
        {
            get => _issues;
            set
            {
                _issues = value;
                OnPropertyChanged();
            }
        }

        public bool HasNewIssues
        {
            get => _hasNewIssues;
            set
            {
                _hasNewIssues = value;
                OnPropertyChanged();
            }
        }

        public bool IsOnIssuesTab
        {
            get => _isOnIssuesTab;
            set
            {
                _isOnIssuesTab = value;
                if (value)
                {
                    HasNewIssues = false;
                }
                OnPropertyChanged();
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

        public IssuesViewModel()
        {
            _apiService = new ApiService();
            _issues = new ObservableCollection<Issue>();
            _lastCheck = DateTime.UtcNow;

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(20);
            _timer.Tick += Timer_Tick;
            _timer.Start();

            LoadAllIssues();
        }

        private async void Timer_Tick(object sender, EventArgs e)
        {
            await CheckForNewIssues();
        }

        private async Task CheckForNewIssues()
        {
            try
            {
                var newIssues = await _apiService.GetNewIssues(_lastCheck);
                if (newIssues != null && newIssues.Any())
                {
                    foreach (var issue in newIssues.OrderByDescending(i => i.CreatedAt))
                    {
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            _issues.Insert(0, issue);
                        });
                    }

                    if (!IsOnIssuesTab)
                    {
                        HasNewIssues = true;
                    }
                }
                _lastCheck = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при проверке новых обращений: {ex.Message}");
            }
        }

        private async void LoadAllIssues()
        {
            try
            {
                IsLoading = true;
                System.Diagnostics.Debug.WriteLine("Начинаем загрузку обращений...");

                var issues = await _apiService.GetAllIssues();

                System.Diagnostics.Debug.WriteLine($"Получено обращений: {issues?.Count ?? 0}");

                Application.Current.Dispatcher.Invoke(() =>
                {
                    Issues.Clear();
                    if (issues != null && issues.Any())
                    {
                        // Сортируем по CreatedAt в обратном порядке (строковое сравнение, так как дата в формате ISO)
                        foreach (var issue in issues.OrderByDescending(i => i.CreatedAt))
                        {
                            Issues.Add(issue);
                            System.Diagnostics.Debug.WriteLine($"Добавлено обращение: {issue.Id} - {issue.Description}");
                        }
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("Нет обращений в базе данных");
                        MessageBox.Show("Нет обращений в базе данных", "Информация",
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    IsLoading = false;
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при загрузке обращений: {ex.Message}");
                Application.Current.Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"Ошибка при загрузке обращений: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    IsLoading = false;
                });
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}