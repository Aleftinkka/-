using System.Windows;
using System.Windows.Controls;
using WpfApp1.ViewModels;

namespace WpfApp1.Views
{
    public partial class OperatorMainPage : Page
    {
        private IssuesViewModel _viewModel;

        public OperatorMainPage()
        {
            InitializeComponent();
            _viewModel = (IssuesViewModel)DataContext;
            ShowIssuesPage();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            _viewModel.IsOnIssuesTab = true;
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            _viewModel.IsOnIssuesTab = false;
        }

        private void IssuesButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.IsOnIssuesTab = true;
            ShowIssuesPage();
        }

        private void NormsButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.IsOnIssuesTab = false;
            ShowNormsPage();
        }

        private void PartsButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.IsOnIssuesTab = false;
            ShowPartsPage();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы действительно хотите выйти?", "Подтверждение",
                                        MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                var mainWindow = (MainWindow)Application.Current.MainWindow;
                mainWindow.NavigateTo(new LoginPage());
            }
        }

        private void ShowIssuesPage()
        {
            ContentFrame.Navigate(new IssuesPage());
        }

        private void ShowNormsPage()
        {
            ContentFrame.Navigate(new DailyNormsPage());
        }

        private void ShowPartsPage()
        {
            ContentFrame.Navigate(new PartsPage());
        }
    }
}