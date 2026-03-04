using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new Views.LoginPage());
        }

        public void NavigateTo(Page page)
        {
            MainFrame.Navigate(page);
        }
    }
}